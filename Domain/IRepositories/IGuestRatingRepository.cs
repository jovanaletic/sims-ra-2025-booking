using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IGuestRatingRepository
    {
        List<GuestRating> GetAll();
        GuestRating Save(GuestRating rating);
        List<AccommodationReservation> GetPendingRatings(User owner);
    }
}
