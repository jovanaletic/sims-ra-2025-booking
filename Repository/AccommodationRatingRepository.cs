using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class AccommodationRatingRepository : IAccommodationRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodationRatings.csv";

        private readonly Serializer<AccommodationRating> _serializer;
        private readonly AccommodationReservationRepository _reservationRepo;

        public AccommodationRatingRepository(AccommodationReservationRepository reservationRepo)
        {
            _serializer = new Serializer<AccommodationRating>();
            _reservationRepo = reservationRepo;
        }

        public List<AccommodationRating> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public AccommodationRating Save(AccommodationRating rating)
        {
            var all = GetAll();
            rating.Id = all.Any() ? all.Max(r => r.Id) + 1 : 1;
            all.Add(rating);
            _serializer.ToCSV(FilePath, all);
            return rating;
        }

        public bool HasRatingForReservation(int reservationId)
        {
            return GetAll().Any(r => r.Reservation.Id == reservationId);
        }

        public List<AccommodationRating> GetRatingsByGuest(int guestId)
        {
            var all = GetAll();
            return all.Where(r => r.Reservation.Guest.Id == guestId).ToList();
        }
    }
}
