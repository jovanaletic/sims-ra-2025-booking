using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class GuestRatingService
    {
        private readonly IGuestRatingRepository _ratingRepository;

        public GuestRatingService(IGuestRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }

        public void SaveRating(GuestRatingDTO dto)
        {
            _ratingRepository.Save(dto.ToGuestRating());
        }

        public List<AccommodationReservationDTO> GetPendingRatings(UserDTO owner)
        {
            var reservations = _ratingRepository.GetPendingRatings(owner.ToUser());
            return reservations
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();
        }

        public List<GuestRatingDTO> GetAllGuestRatings()
        {
            return _ratingRepository.GetAll()
                .Select(gr => new GuestRatingDTO(gr))
                .ToList();
        }
    }
}
