using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;

namespace BookingApp.Services
{
    public class StatisticsDataProvider
    {
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IReservationChangeRequestRepository _changeRequestRepository;

        public StatisticsDataProvider(
            IAccommodationReservationRepository reservationRepository,
            IReservationChangeRequestRepository changeRequestRepository)
        {
            _reservationRepository = reservationRepository;
            _changeRequestRepository = changeRequestRepository;
        }

        public ReservationData GetReservationsAndChanges(int accommodationId)
        {
            var reservations = _reservationRepository.GetByAccommodationId(accommodationId);
            var changeRequests = _changeRequestRepository.GetAll()
                .Where(cr => cr.Reservation != null && reservations.Any(r => r.Id == cr.Reservation.Id))
                .ToList();

            return new ReservationData
            {
                Reservations = reservations,
                ChangeRequests = changeRequests
            };
        }
    }
}