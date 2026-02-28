using BookingApp.Domain.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class ReservationChangeRequestRepository : IReservationChangeRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/reservationChangeRequests.csv";
        private readonly Serializer<ReservationChangeRequest> _serializer;
        private List<ReservationChangeRequest> _requests;

        public ReservationChangeRequestRepository()
        {
            _serializer = new Serializer<ReservationChangeRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<ReservationChangeRequest> GetAll()
        {
            return _requests;
        }

        public ReservationChangeRequest GetById(int id)
        {
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public ReservationChangeRequest Save(ReservationChangeRequest request)
        {
            request.Id = NextId();
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public void Update(ReservationChangeRequest request)
        {
            int index = _requests.FindIndex(r => r.Id == request.Id);
            if (index != -1)
            {
                _requests[index] = request;
                _serializer.ToCSV(FilePath, _requests);
            }
        }

        private int NextId()
        {
            return _requests.Count == 0 ? 1 : _requests.Max(r => r.Id) + 1;
        }
    }
}
