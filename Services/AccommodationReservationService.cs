using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationReservationService
    {
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly ReservationAvailabilityChecker _availabilityChecker;
        private readonly ReservationValidator _validator;

        public AccommodationReservationService(IAccommodationReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
            _availabilityChecker = new ReservationAvailabilityChecker(this);
            _validator = new ReservationValidator(this);
        }

        public List<AccommodationReservationDTO> GetAll()
        {
            return _reservationRepository.GetAll()
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public AccommodationReservationDTO GetById(int id)
        {
            var reservation = _reservationRepository.GetById(id);
            return reservation != null ? new AccommodationReservationDTO(reservation) : null;
        }

        public List<AccommodationReservationDTO> GetByAccommodationId(int accommodationId)
        {
            return _reservationRepository.GetByAccommodationId(accommodationId)
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public List<AccommodationReservationDTO> GetByGuestId(int guestId)
        {
            return _reservationRepository.GetAll()
                .Where(r => r.Guest != null && r.Guest.Id == guestId)
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public void Save(AccommodationReservationDTO reservationDTO)
        {
            var domainRes = reservationDTO.ToAccommodationReservation();
            _reservationRepository.Save(domainRes);
        }

        public void Update(AccommodationReservationDTO reservationDTO)
        {
            var domainRes = reservationDTO.ToAccommodationReservation();
            _reservationRepository.Update(domainRes);
        }

        public void Delete(AccommodationReservationDTO reservationDTO)
        {
            var domainRes = reservationDTO.ToAccommodationReservation();
            _reservationRepository.Delete(domainRes);
        }

        public bool IsPeriodAvailable(List<AccommodationReservationDTO> reservations, DateOnly start, DateOnly end)
        {
            return _availabilityChecker.IsPeriodAvailable(reservations, start, end);
        }

        public bool IsAccommodationAvailableForPeriod(int accommodationId, DateTime startDate, DateTime endDate)
        {
            return _availabilityChecker.IsAccommodationAvailableForPeriod(accommodationId, startDate, endDate);
        }

        public List<(DateOnly, DateOnly)> FindAvailableAlternatives(
            List<AccommodationReservationDTO> existingReservations,
            DateOnly startDate,
            DateOnly endDate,
            int requestedDays)
        {
            return _availabilityChecker.FindAvailableAlternatives(existingReservations, startDate, endDate, requestedDays);
        }

        public (DateTime, DateTime)? FindEarliestAvailableSlot(int accommodationId, int duration, DateTime? fromDate = null)
        {
            return _availabilityChecker.FindEarliestAvailableSlot(accommodationId, duration, fromDate);
        }

        public List<DateTime> GetOccupiedDates(int accommodationId, DateTime fromDate, DateTime toDate)
        {
            return _availabilityChecker.GetOccupiedDates(accommodationId, fromDate, toDate);
        }

        public (bool IsValid, string ErrorMessage) ValidateNewReservation(AccommodationReservationDTO newReservation)
        {
            return _validator.ValidateNewReservation(newReservation);
        }
    }
}