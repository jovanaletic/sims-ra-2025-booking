using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class GuestRatingRepository : IGuestRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/guestRatings.csv";

        private readonly Serializer<GuestRating> _serializer;
        private readonly AccommodationReservationRepository _reservationRepo;

        public GuestRatingRepository(AccommodationReservationRepository reservationRepo)
        {
            _serializer = new Serializer<GuestRating>();
            _reservationRepo = reservationRepo;
        }

        public List<GuestRating> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public GuestRating Save(GuestRating rating)
        {
            var all = GetAll();
            rating.Id = all.Any() ? all.Max(r => r.Id) + 1 : 1;
            all.Add(rating);
            _serializer.ToCSV(FilePath, all);
            return rating;
        }

        public List<AccommodationReservation> GetPendingRatings(User owner)
        {
            var ratings = GetAll();
            var reservations = _reservationRepo.GetAllWithAccommodationOwners();
            return reservations
                .Where(r =>
                    r.Accommodation != null && // DODAJ OVU PROVERU
                    r.Accommodation.Owner != null && // DODAJ I OVU PROVERU 
                    r.Accommodation.Owner.Id == owner.Id &&
                    r.IsFinished() &&
                    !ratings.Any(gr => gr.Reservation.Id == r.Id) &&
                    (DateOnly.FromDateTime(DateTime.Today).DayNumber - r.EndDate.DayNumber <= 5))
                .ToList();
        }
    }
}

