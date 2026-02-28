using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class CancelledReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/cancelledReservations.csv";
        private readonly Serializer<CancelledReservation> _serializer;
        private List<CancelledReservation> _cancelledReservations;

        public CancelledReservationRepository()
        {
            _serializer = new Serializer<CancelledReservation>();
            _cancelledReservations = _serializer.FromCSV(FilePath);
        }

        public List<CancelledReservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public CancelledReservation GetById(int id)
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            return _cancelledReservations.FirstOrDefault(r => r.Id == id);
        }

        public List<CancelledReservation> GetByGuestId(int guestId)
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            return _cancelledReservations.Where(r => r.Guest != null && r.Guest.Id == guestId).ToList();
        }

        public List<CancelledReservation> GetByAccommodationId(int accommodationId)
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            return _cancelledReservations.Where(r => r.Accommodation != null && r.Accommodation.Id == accommodationId).ToList();
        }

        public CancelledReservation Save(CancelledReservation cancelled)
        {
            cancelled.Id = NextId();
            _cancelledReservations = _serializer.FromCSV(FilePath);
            _cancelledReservations.Add(cancelled);
            _serializer.ToCSV(FilePath, _cancelledReservations);
            return cancelled;
        }

        public void Delete(CancelledReservation cancelled)
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            CancelledReservation found = _cancelledReservations.Find(r => r.Id == cancelled.Id);
            if (found != null)
            {
                _cancelledReservations.Remove(found);
                _serializer.ToCSV(FilePath, _cancelledReservations);
            }
        }

        public int NextId()
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            if (_cancelledReservations.Count < 1)
            {
                return 1;
            }
            return _cancelledReservations.Max(r => r.Id) + 1;
        }

        public List<CancelledReservation> GetCancelledReservationsInDateRange(DateTime fromDate, DateTime toDate)
        {
            _cancelledReservations = _serializer.FromCSV(FilePath);
            return _cancelledReservations.Where(r =>
                r.CancellationDate >= fromDate && r.CancellationDate <= toDate)
                .ToList();
        }
    }
}