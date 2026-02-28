using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class TourReservationRepository : ITourReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/tourReservations.csv";

        private readonly Serializer<TourReservation> _serializer;
        private List<TourReservation> _reservations;

        public TourReservationRepository()
        {
            _serializer = new Serializer<TourReservation>();
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<TourReservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourReservation GetById(int id)
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.FirstOrDefault(r => r.Id == id);
        }

        public List<TourReservation> GetByTourId(int tourId)
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.Where(r => r.TourId == tourId).ToList();
        }

        public List<TourReservation> GetByTouristId(int touristId)
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.Where(r => r.TouristId == touristId).ToList();
        }

        public TourReservation Save(TourReservation reservation)
        {
            reservation.Id = NextId();
            _reservations = _serializer.FromCSV(FilePath);
            _reservations.Add(reservation);
            _serializer.ToCSV(FilePath, _reservations);
            return reservation;
        }

        public TourReservation Update(TourReservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            var existing = _reservations.FirstOrDefault(r => r.Id == reservation.Id);
            if (existing != null)
            {
                int index = _reservations.IndexOf(existing);
                _reservations[index] = reservation;
                _serializer.ToCSV(FilePath, _reservations);
            }
            return reservation;
        }

        public void Delete(TourReservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            var existing = _reservations.FirstOrDefault(r => r.Id == reservation.Id);
            if (existing != null)
            {
                _reservations.Remove(existing);
                _serializer.ToCSV(FilePath, _reservations);
            }
        }

        public int NextId()
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.Count == 0 ? 1 : _reservations.Max(r => r.Id) + 1;
        }

        public int GetCurrentTourists(int tourId)
        {
            _reservations = GetByTourId(tourId);
            return _reservations.Sum(r => r.NumberOfGuests);
        }

        public int GetAvailableSpots(int tourId, int maxTourists)
        {
            return maxTourists - GetCurrentTourists(tourId);
        }
    }
}

