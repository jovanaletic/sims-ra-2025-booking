using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRatingRepository
    {
        List<TourRating> GetAll();
        TourRating GetById(int id);
        List<TourRating> GetByTourSessionId(int tourSessionId);
        List<TourRating> GetByTouristId(int touristId);
        void Create(TourRating rating);
        void Update(TourRating rating);
        void Delete(int id);
    }
}
