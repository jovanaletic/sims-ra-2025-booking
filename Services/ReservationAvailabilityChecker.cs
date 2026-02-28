using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class ReservationAvailabilityChecker
    {
        private readonly AccommodationReservationService _reservationService;
        private const int SEARCH_DAYS_LIMIT = 30;
        private const int EARLIEST_SLOT_SEARCH_LIMIT = 365;

        public ReservationAvailabilityChecker(AccommodationReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public bool IsPeriodAvailable(List<AccommodationReservationDTO> reservations, DateOnly start, DateOnly end)
        {
            return !reservations.Any(r =>
                r.StartDate.HasValue && r.EndDate.HasValue &&
                start < DateOnly.FromDateTime(r.EndDate.Value) &&
                end > DateOnly.FromDateTime(r.StartDate.Value));
        }

        public bool IsAccommodationAvailableForPeriod(int accommodationId, DateTime startDate, DateTime endDate)
        {
            var reservations = _reservationService.GetByAccommodationId(accommodationId);
            var startDateOnly = DateOnly.FromDateTime(startDate);
            var endDateOnly = DateOnly.FromDateTime(endDate);

            return IsPeriodAvailable(reservations, startDateOnly, endDateOnly);
        }

        public List<(DateOnly, DateOnly)> FindAvailableAlternatives(
            List<AccommodationReservationDTO> existingReservations,
            DateOnly startDate,
            DateOnly endDate,
            int requestedDays)
        {
            var alternatives = new List<(DateOnly, DateOnly)>();
            var searchPeriod = CalculateSearchPeriod(startDate);

            for (var date = searchPeriod.Start; date <= searchPeriod.End; date = date.AddDays(1))
            {
                var potentialSlot = CreatePotentialSlot(date, requestedDays);

                if (IsSlotValid(potentialSlot, requestedDays) &&
                    IsPeriodAvailable(existingReservations, potentialSlot.Start, potentialSlot.End))
                {
                    alternatives.Add((potentialSlot.Start, potentialSlot.End));
                }
            }

            return alternatives;
        }

        public (DateTime, DateTime)? FindEarliestAvailableSlot(int accommodationId, int duration, DateTime? fromDate = null)
        {
            var reservations = _reservationService.GetByAccommodationId(accommodationId);
            var searchStart = fromDate ?? DateTime.Today;
            var searchLimit = searchStart.AddDays(EARLIEST_SLOT_SEARCH_LIMIT);

            DateTime currentDate = searchStart;

            while (currentDate.AddDays(duration - 1) <= searchLimit)
            {
                var startDateOnly = DateOnly.FromDateTime(currentDate);
                var endDateOnly = DateOnly.FromDateTime(currentDate.AddDays(duration - 1));

                if (IsPeriodAvailable(reservations, startDateOnly, endDateOnly))
                {
                    return (currentDate, currentDate.AddDays(duration - 1));
                }

                currentDate = currentDate.AddDays(1);
            }

            return null;
        }

        public List<DateTime> GetOccupiedDates(int accommodationId, DateTime fromDate, DateTime toDate)
        {
            var reservations = _reservationService.GetByAccommodationId(accommodationId);
            var occupiedDates = new List<DateTime>();

            foreach (var reservation in reservations)
            {
                if (!reservation.StartDate.HasValue || !reservation.EndDate.HasValue)
                    continue;

                var dates = GetDatesInReservationPeriod(reservation, fromDate, toDate);
                occupiedDates.AddRange(dates);
            }

            return occupiedDates.Distinct().OrderBy(d => d).ToList();
        }

        private (DateOnly Start, DateOnly End) CalculateSearchPeriod(DateOnly startDate)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly searchStart = startDate < today ? today : startDate;
            DateOnly searchEnd = searchStart.AddDays(SEARCH_DAYS_LIMIT);

            return (searchStart, searchEnd);
        }

        private (DateOnly Start, DateOnly End) CreatePotentialSlot(DateOnly date, int requestedDays)
        {
            return (date, date.AddDays(requestedDays));
        }

        private bool IsSlotValid((DateOnly Start, DateOnly End) slot, int requestedDays)
        {
            var daysDifference = (slot.End.ToDateTime(TimeOnly.MinValue) - slot.Start.ToDateTime(TimeOnly.MinValue)).Days;
            return daysDifference == requestedDays;
        }

        private List<DateTime> GetDatesInReservationPeriod(
            AccommodationReservationDTO reservation,
            DateTime fromDate,
            DateTime toDate)
        {
            var dates = new List<DateTime>();
            var resStart = reservation.StartDate.Value;
            var resEnd = reservation.EndDate.Value;

            for (var date = resStart; date <= resEnd; date = date.AddDays(1))
            {
                if (date >= fromDate && date <= toDate)
                {
                    dates.Add(date);
                }
            }

            return dates;
        }
    }
}