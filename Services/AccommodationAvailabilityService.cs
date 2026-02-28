using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationAvailabilityService
    {
        private readonly AccommodationReservationService _reservationService;
        private const int DEFAULT_SEARCH_DAYS = 30;
        private const int MAX_SLOTS_PER_ACCOMMODATION = 3;

        public AccommodationAvailabilityService(AccommodationReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public List<AvailableSlotDTO> FindAvailableSlots(
            List<AccommodationDTO> eligibleAccommodations,
            int days,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var searchPeriod = CalculateSearchPeriod(fromDate, toDate);
            var availableSlots = new List<AvailableSlotDTO>();

            foreach (var accommodation in eligibleAccommodations)
            {
                var slots = FindSlotsForAccommodation(accommodation, days, searchPeriod.Start, searchPeriod.End);
                availableSlots.AddRange(slots);
            }

            return availableSlots
                .OrderBy(slot => slot.Accommodation.Name)
                .ThenBy(slot => slot.StartDate)
                .ToList();
        }

        public bool IsAccommodationAvailable(int accommodationId, DateTime startDate, DateTime endDate)
        {
            var existingReservations = _reservationService.GetByAccommodationId(accommodationId);
            var startDateOnly = DateOnly.FromDateTime(startDate);
            var endDateOnly = DateOnly.FromDateTime(endDate);
            return _reservationService.IsPeriodAvailable(existingReservations, startDateOnly, endDateOnly);
        }

        public List<AvailableSlotDTO> FindAlternativeSlots(
            AccommodationDTO accommodation,
            DateTime startDate,
            DateTime endDate)
        {
            var existingReservations = _reservationService.GetByAccommodationId(accommodation.Id);
            var duration = (endDate - startDate).Days + 1;

            var alternatives = _reservationService.FindAvailableAlternatives(
                existingReservations,
                DateOnly.FromDateTime(startDate),
                DateOnly.FromDateTime(endDate),
                duration);

            return alternatives.Select(alt => new AvailableSlotDTO(
                accommodation,
                alt.Item1.ToDateTime(TimeOnly.MinValue),
                alt.Item2.ToDateTime(TimeOnly.MinValue))).ToList();
        }

        private (DateTime Start, DateTime End) CalculateSearchPeriod(DateTime? fromDate, DateTime? toDate)
        {
            DateTime start = fromDate ?? DateTime.Today;
            DateTime end = toDate ?? start.AddDays(DEFAULT_SEARCH_DAYS);
            return (start, end);
        }

        private List<AvailableSlotDTO> FindSlotsForAccommodation(
            AccommodationDTO accommodation,
            int days,
            DateTime searchStart,
            DateTime searchEnd)
        {
            var reservations = GetSortedReservations(accommodation.Id);
            var slots = new List<AvailableSlotDTO>();
            DateTime currentDate = searchStart;

            while (ShouldContinueSearch(currentDate, days, searchEnd, slots.Count))
            {
                DateTime slotEnd = currentDate.AddDays(days - 1);

                if (IsSlotAvailable(currentDate, slotEnd, reservations))
                {
                    slots.Add(new AvailableSlotDTO(accommodation, currentDate, slotEnd));
                }

                currentDate = currentDate.AddDays(1);
            }

            return slots;
        }

        private List<AccommodationReservationDTO> GetSortedReservations(int accommodationId)
        {
            return _reservationService.GetByAccommodationId(accommodationId)
                .Where(r => r.StartDate.HasValue && r.EndDate.HasValue)
                .OrderBy(r => r.StartDate.Value)
                .ToList();
        }

        private bool ShouldContinueSearch(DateTime currentDate, int days, DateTime searchEnd, int slotsFound)
        {
            return currentDate.AddDays(days - 1) <= searchEnd && slotsFound < MAX_SLOTS_PER_ACCOMMODATION;
        }

        private bool IsSlotAvailable(DateTime slotStart, DateTime slotEnd, List<AccommodationReservationDTO> reservations)
        {
            return !reservations.Any(r =>
            {
                DateTime resStart = r.StartDate.Value;
                DateTime resEnd = r.EndDate.Value;
                return slotStart <= resEnd && slotEnd >= resStart;
            });
        }
    }
}