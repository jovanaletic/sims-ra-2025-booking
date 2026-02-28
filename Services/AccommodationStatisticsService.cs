using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationStatisticsService
    {
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IReservationChangeRequestRepository _changeRequestRepository;
        private readonly OccupancyCalculator _occupancyCalculator;
        private readonly StatisticsDataProvider _dataProvider;

        public AccommodationStatisticsService(
            IAccommodationReservationRepository reservationRepository,
            IReservationChangeRequestRepository changeRequestRepository)
        {
            _reservationRepository = reservationRepository;
            _changeRequestRepository = changeRequestRepository;
            _occupancyCalculator = new OccupancyCalculator();
            _dataProvider = new StatisticsDataProvider(reservationRepository, changeRequestRepository);
        }

        public List<AccommodationStatisticsDTO> GetYearlyStatistics(int accommodationId)
        {
            var data = _dataProvider.GetReservationsAndChanges(accommodationId);
            var years = ExtractUniqueYears(data.Reservations);
            var statistics = new List<AccommodationStatisticsDTO>();

            foreach (var year in years)
            {
                var yearStats = CreateYearlyStatistic(year, data);
                statistics.Add(yearStats);
            }

            return statistics;
        }

        public List<AccommodationStatisticsDTO> GetMonthlyStatistics(int accommodationId, int year)
        {
            var data = _dataProvider.GetReservationsAndChanges(accommodationId);
            var statistics = new List<AccommodationStatisticsDTO>();

            for (int month = 1; month <= 12; month++)
            {
                var monthStats = CreateMonthlyStatistic(month, year, data);
                statistics.Add(monthStats);
            }

            return statistics;
        }

        public AccommodationStatisticsDTO GetMostOccupiedPeriod(List<AccommodationStatisticsDTO> statistics)
        {
            return statistics.OrderByDescending(s => s.OccupancyRate).FirstOrDefault();
        }

        private List<int> ExtractUniqueYears(List<AccommodationReservation> reservations)
        {
            return reservations
                .SelectMany(r => new[] { r.StartDate.Year, r.EndDate.Year })
                .Distinct()
                .OrderBy(y => y)
                .ToList();
        }

        private AccommodationStatisticsDTO CreateYearlyStatistic(int year, ReservationData data)
        {
            var yearReservations = data.Reservations.Where(r =>
                r.StartDate.Year == year || r.EndDate.Year == year).ToList();

            var yearChanges = data.ChangeRequests.Where(cr =>
                yearReservations.Any(r => r.Id == cr.Reservation.Id)).Count();

            var totalDaysInYear = DateTime.IsLeapYear(year) ? 366 : 365;
            var occupiedDays = _occupancyCalculator.CalculateOccupiedDaysInYear(yearReservations, year);
            var occupancyRate = (double)occupiedDays / totalDaysInYear * 100;

            return new AccommodationStatisticsDTO(
                year,
                year.ToString(),
                yearReservations.Count,
                0,
                yearChanges,
                occupancyRate);
        }

        private AccommodationStatisticsDTO CreateMonthlyStatistic(int month, int year, ReservationData data)
        {
            var monthStart = new DateOnly(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            var monthReservations = data.Reservations.Where(r =>
                r.StartDate <= monthEnd && r.EndDate >= monthStart).ToList();

            var monthChanges = CountMonthChanges(data.ChangeRequests, monthReservations, monthStart, monthEnd);

            var daysInMonth = DateTime.DaysInMonth(year, month);
            var occupiedDays = _occupancyCalculator.CalculateOccupiedDaysInMonth(monthReservations, year, month);
            var occupancyRate = daysInMonth > 0 ? (double)occupiedDays / daysInMonth * 100 : 0;

            var monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

            return new AccommodationStatisticsDTO(
                month,
                monthName,
                monthReservations.Count,
                0,
                monthChanges,
                occupancyRate);
        }

        private int CountMonthChanges(List<ReservationChangeRequest> changeRequests,
                                      List<AccommodationReservation> monthReservations,
                                      DateOnly monthStart,
                                      DateOnly monthEnd)
        {
            return changeRequests.Where(cr =>
                monthReservations.Any(r => r.Id == cr.Reservation.Id) &&
                ((cr.NewStartDate >= monthStart && cr.NewStartDate <= monthEnd) ||
                 (cr.NewEndDate >= monthStart && cr.NewEndDate <= monthEnd) ||
                 (cr.NewStartDate <= monthStart && cr.NewEndDate >= monthEnd))
            ).Count();
        }
    }
}