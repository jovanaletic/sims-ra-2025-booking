using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Services
{
    public class ReservationData
    {
        public List<AccommodationReservation> Reservations { get; set; }
        public List<ReservationChangeRequest> ChangeRequests { get; set; }
    }
}