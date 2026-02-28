using System;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class ReservationValidator
    {
        private readonly AccommodationReservationService _reservationService;

        public ReservationValidator(AccommodationReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public (bool IsValid, string ErrorMessage) ValidateNewReservation(AccommodationReservationDTO newReservation)
        {
            var basicValidation = ValidateBasicInfo(newReservation);
            if (!basicValidation.IsValid)
                return basicValidation;

            var dateValidation = ValidateDates(newReservation);
            if (!dateValidation.IsValid)
                return dateValidation;

            var guestsValidation = ValidateGuests(newReservation);
            if (!guestsValidation.IsValid)
                return guestsValidation;

            var durationValidation = ValidateDuration(newReservation);
            if (!durationValidation.IsValid)
                return durationValidation;

            var availabilityValidation = ValidateAvailability(newReservation);
            if (!availabilityValidation.IsValid)
                return availabilityValidation;

            return (true, string.Empty);
        }

        private (bool IsValid, string ErrorMessage) ValidateBasicInfo(AccommodationReservationDTO reservation)
        {
            if (reservation.Accommodation == null)
                return (false, "Smeštaj mora biti specificiran.");

            if (!reservation.StartDate.HasValue || !reservation.EndDate.HasValue)
                return (false, "Početni i završni datum moraju biti specificirani.");

            return (true, string.Empty);
        }

        private (bool IsValid, string ErrorMessage) ValidateDates(AccommodationReservationDTO reservation)
        {
            if (reservation.StartDate.Value < DateTime.Today)
                return (false, "Početni datum ne može biti u prošlosti.");

            if (reservation.StartDate.Value >= reservation.EndDate.Value)
                return (false, "Završni datum mora biti posle početnog datuma.");

            return (true, string.Empty);
        }

        private (bool IsValid, string ErrorMessage) ValidateGuests(AccommodationReservationDTO reservation)
        {
            if (reservation.GuestsNumber <= 0)
                return (false, "Broj gostiju mora biti veći od nule.");

            if (reservation.GuestsNumber > reservation.Accommodation.MaxGuests)
                return (false, $"Broj gostiju ne može biti veći od {reservation.Accommodation.MaxGuests}.");

            return (true, string.Empty);
        }

        private (bool IsValid, string ErrorMessage) ValidateDuration(AccommodationReservationDTO reservation)
        {
            var duration = (reservation.EndDate.Value - reservation.StartDate.Value).Days + 1;

            if (duration < reservation.Accommodation.MinReservationDays)
                return (false, $"Minimum dana za rezervaciju je {reservation.Accommodation.MinReservationDays}.");

            return (true, string.Empty);
        }

        private (bool IsValid, string ErrorMessage) ValidateAvailability(AccommodationReservationDTO reservation)
        {
            if (!_reservationService.IsAccommodationAvailableForPeriod(
                reservation.Accommodation.Id,
                reservation.StartDate.Value,
                reservation.EndDate.Value))
            {
                return (false, "Smeštaj nije dostupan u željenom periodu.");
            }

            return (true, string.Empty);
        }
    }
}