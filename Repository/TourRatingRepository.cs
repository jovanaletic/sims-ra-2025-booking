using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourRatingRepository : ITourRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/tourratings.csv";
        private readonly Serializer<TourRating> _serializer;
        private List<TourRating> _ratings;

        public TourRatingRepository()
        {
            _serializer = new Serializer<TourRating>();
            _ratings = _serializer.FromCSV(FilePath);
        }

        public List<TourRating> GetAll()
        {
            _ratings = _serializer.FromCSV(FilePath);
            return _ratings;
        }

        public TourRating GetById(int id)
        {
            return GetAll().FirstOrDefault(r => r.Id == id);
        }

        public List<TourRating> GetByTourSessionId(int tourSessionId)
        {
            return GetAll().Where(r => r.TourSessionId == tourSessionId).ToList();
        }

        public List<TourRating> GetByTouristId(int touristId)
        {
            return GetAll().Where(r => r.TouristId == touristId).ToList();
        }

        public void Create(TourRating rating)
        {
            rating.Id = NextId();
            _ratings.Add(rating);
            _serializer.ToCSV(FilePath, _ratings);
        }

        public void Update(TourRating rating)
        {
            int index = _ratings.FindIndex(r => r.Id == rating.Id);
            if (index >= 0)
            {
                _ratings[index] = rating;
                _serializer.ToCSV(FilePath, _ratings);
            }
            else
            {
                throw new Exception("Rating not found");
            }
        }

        public void Delete(int id)
        {
            var rating = GetById(id);
            if (rating != null)
            {
                _ratings.Remove(rating);
                _serializer.ToCSV(FilePath, _ratings);
            }
        }

        private int NextId()
        {
            if (_ratings.Count == 0)
                return 1;
            return _ratings.Max(r => r.Id) + 1;
        }
    }
}
