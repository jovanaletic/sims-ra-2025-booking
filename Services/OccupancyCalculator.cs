using System;
using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Services
{
    public class OccupancyCalculator
    {
        public int CalculateOccupiedDaysInYear(List<AccommodationReservation> reservations, int year)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = new DateOnly(year, 12, 31);
            return CalculateOccupiedDays(reservations, yearStart, yearEnd);
        }

        public int CalculateOccupiedDaysInMonth(List<AccommodationReservation> reservations, int year, int month)
        {
            var monthStart = new DateOnly(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            return CalculateOccupiedDays(reservations, monthStart, monthEnd);
        }

        private int CalculateOccupiedDays(List<AccommodationReservation> reservations,
                                          DateOnly periodStart,
                                          DateOnly periodEnd)
        {
            var occupiedDays = new HashSet<DateOnly>();

            foreach (var reservation in reservations)
            {
                var effectiveStart = MaxDate(reservation.StartDate, periodStart);
                var effectiveEnd = MinDate(reservation.EndDate, periodEnd);

                if (effectiveStart > effectiveEnd) continue;

                for (var date = effectiveStart; date <= effectiveEnd; date = date.AddDays(1))
                {
                    occupiedDays.Add(date);
                }
            }

            return occupiedDays.Count;
        }

        private DateOnly MaxDate(DateOnly date1, DateOnly date2)
        {
            return date1 > date2 ? date1 : date2;
        }

        private DateOnly MinDate(DateOnly date1, DateOnly date2)
        {
            return date1 < date2 ? date1 : date2;
        }
    }
}