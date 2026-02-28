using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class ComplexTourRequestRepository : IComplexTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_tour_requests.csv";
        private readonly Serializer<ComplexTourRequest> _serializer;
        private List<ComplexTourRequest> _complexTourRequests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _complexTourRequests = _serializer.FromCSV(FilePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            return _complexTourRequests;
        }

        public ComplexTourRequest GetById(int id)
        {
            return _complexTourRequests.FirstOrDefault(x => x.Id == id);
        }

        public ComplexTourRequest Save(ComplexTourRequest complexTourRequest)
        {
            complexTourRequest.Id = NextId();
            _complexTourRequests.Add(complexTourRequest);
            _serializer.ToCSV(FilePath, _complexTourRequests);
            return complexTourRequest;
        }

        public ComplexTourRequest Update(ComplexTourRequest complexTourRequest)
        {
            var current = GetById(complexTourRequest.Id);
            if (current == null) return null;

            int index = _complexTourRequests.IndexOf(current);
            _complexTourRequests[index] = complexTourRequest;
            _serializer.ToCSV(FilePath, _complexTourRequests);
            return complexTourRequest;
        }

        public void Delete(ComplexTourRequest complexTourRequest)
        {
            _complexTourRequests.Remove(complexTourRequest);
            _serializer.ToCSV(FilePath, _complexTourRequests);
        }

        public List<ComplexTourRequest> GetByTouristId(int touristId)
        {
            return _complexTourRequests.Where(x => x.TouristId == touristId).ToList();
        }

        public List<ComplexTourRequest> GetByStatus(ComplexTourRequest.ComplexTourRequestStatus status)
        {
            return _complexTourRequests.Where(x => x.Status == status).ToList();
        }

        public List<ComplexTourRequest> GetPendingRequests()
        {
            return GetByStatus(ComplexTourRequest.ComplexTourRequestStatus.Pending);
        }

        public List<ComplexTourRequest> GetExpiredRequests()
        {
            return _complexTourRequests.Where(x => x.HasExpiredPart()).ToList();
        }

        public void UpdateStatus(int id, ComplexTourRequest.ComplexTourRequestStatus status)
        {
            var request = GetById(id);
            if (request != null)
            {
                request.Status = status;
                Update(request);
            }
        }

        private int NextId()
        {
            return _complexTourRequests.Count == 0 ? 1 : _complexTourRequests.Max(x => x.Id) + 1;
        }
    }
}