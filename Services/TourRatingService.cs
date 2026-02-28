using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourRatingService
    {
        private readonly ITourRatingRepository _ratingRepo;

        public TourRatingService(ITourRatingRepository ratingRepo)
        {
            _ratingRepo = ratingRepo;
        }

        public List<TourRatingDTO> GetByTourSessionId(int tourSessionId)
        {
            return _ratingRepo.GetByTourSessionId(tourSessionId)
                              .Select(r => new TourRatingDTO(r))
                              .ToList();
        }
        public void Update(TourRatingDTO ratingDto)
        {
            _ratingRepo.Update(ratingDto.ToTourRating());
        }
        public void MarkInvalid(TourRatingDTO ratingDto)
        {
            ratingDto.IsValid = false;
            _ratingRepo.Update(ratingDto.ToTourRating());
        }
    }
}
