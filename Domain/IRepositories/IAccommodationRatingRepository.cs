using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationRatingRepository
    {
        List<AccommodationRating> GetAll();
        AccommodationRating Save(AccommodationRating rating);
        bool HasRatingForReservation(int reservationId);
        List<AccommodationRating> GetRatingsByGuest(int guestId);
    }
}
