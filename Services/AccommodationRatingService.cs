using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationRatingService
    {
        private readonly IAccommodationRatingRepository _ratingRepository;

        public AccommodationRatingService(IAccommodationRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }

        public List<AccommodationRatingDTO> GetAllRatings()
        {
            return _ratingRepository.GetAll()
                .Select(r => new AccommodationRatingDTO(r))
                .ToList();
        }

        public AccommodationRatingDTO SaveRating(AccommodationRatingDTO dto)
        {
            var saved = _ratingRepository.Save(dto.ToAccommodationRating());
            return new AccommodationRatingDTO(saved);
        }

        public bool HasRatingForReservation(int reservationId)
        {
            return _ratingRepository.HasRatingForReservation(reservationId);
        }

        public List<AccommodationRatingDTO> GetRatingsByGuest(int guestId)
        {
            return _ratingRepository.GetRatingsByGuest(guestId)
                .Select(r => new AccommodationRatingDTO(r))
                .ToList();
        }
        public List<AccommodationRatingDTO> GetRatingsByAccommodation(int accommodationId)
        {
            return _ratingRepository.GetAll()
                .Where(r => r.Reservation.Accommodation.Id == accommodationId)
                .Select(r => new AccommodationRatingDTO(r))
                .ToList();
        }

    }
}
