using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class TourRequestRepository : ITourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/tourRequests.csv";
        private readonly Serializer<TourRequest> _serializer;
        private List<TourRequest> _requests;

        public TourRequestRepository()
        {
            _serializer = new Serializer<TourRequest>();
            try
            {
                _requests = _serializer.FromCSV(FilePath);
            }
            catch (Exception)
            {
                _requests = new List<TourRequest>();
            }
        }

        public List<TourRequest> GetAll()
        {
            try
            {
                return _serializer.FromCSV(FilePath);
            }
            catch (Exception)
            {
                return new List<TourRequest>();
            }
        }

        public TourRequest GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public TourRequest Save(TourRequest tourRequest)
        {
            _requests = _serializer.FromCSV(FilePath);
            tourRequest.Id = NextId();
            _requests.Add(tourRequest);
            _serializer.ToCSV(FilePath, _requests);
            return tourRequest;
        }

        public int NextId()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Count == 0 ? 1 : _requests.Max(r => r.Id) + 1;
        }

        public void Delete(TourRequest tourRequest)
        {
            _requests = _serializer.FromCSV(FilePath);
            var existing = _requests.FirstOrDefault(r => r.Id == tourRequest.Id);
            if (existing != null)
            {
                _requests.Remove(existing);
                _serializer.ToCSV(FilePath, _requests);
            }
        }

        public TourRequest Update(TourRequest tourRequest)
        {
            _requests = _serializer.FromCSV(FilePath);
            var existing = _requests.FirstOrDefault(r => r.Id == tourRequest.Id);
            if (existing != null)
            {
                int index = _requests.IndexOf(existing);
                _requests[index] = tourRequest;
                _serializer.ToCSV(FilePath, _requests);
            }
            return tourRequest;
        }

        public List<TourRequest> GetByTouristId(int touristId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.TouristId == touristId).ToList();
        }

        public List<TourRequest> GetByGuideId(int guideId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.GuideId == guideId).ToList();
        }

        public List<TourRequest> GetByStatus(TourRequest.TourRequestStatus status)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.Status == status).ToList();
        }
    }
}