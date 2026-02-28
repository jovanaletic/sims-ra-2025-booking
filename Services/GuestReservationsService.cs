using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class GuestReservationsService
    {
        private readonly IAccommodationReservationRepository _reservationRepo;
        private readonly IReservationChangeRequestRepository _requestRepo;

        public GuestReservationsService(
            IAccommodationReservationRepository reservationRepo,
            IReservationChangeRequestRepository requestRepo)
        {
            _reservationRepo = reservationRepo;
            _requestRepo = requestRepo;
        }

        public List<AccommodationReservationDTO> GetActiveReservationsForGuest(int guestId)
        {
            return _reservationRepo.GetAll()
                .Where(r => r.Guest != null && r.Guest.Id == guestId && !r.IsFinished())
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public List<AccommodationReservationDTO> GetFinishedReservationsForGuest(int guestId)
        {
            return _reservationRepo.GetAll()
                .Where(r => r.Guest != null && r.Guest.Id == guestId && r.IsFinished())
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public List<ReservationChangeRequestDTO> GetChangeRequestsForGuest(int guestId)
        {
            var requests = _requestRepo.GetAll()
                .Select(r =>
                {
                    // učitamo punu rezervaciju
                    var fullReservation = _reservationRepo.GetById(r.Reservation.Id);
                    if (fullReservation != null)
                    {
                        r.Reservation = fullReservation;
                    }

                    return r;
                })
                .Where(r => r.Reservation.Guest != null && r.Reservation.Guest.Id == guestId)
                .Select(r => new ReservationChangeRequestDTO(r))
                .ToList();

            return requests;
        }

        public bool CanRateReservation(AccommodationReservationDTO reservation)
        {
            var domainReservation = reservation.ToAccommodationReservation();
            return domainReservation.CanBeRated();
        }
    }
}
