using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class AccommodationReservationRepository : IAccommodationReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodationReservations.csv";

        private readonly Serializer<AccommodationReservation> _serializer;

        private List<AccommodationReservation> _reservations;

        public AccommodationReservationRepository()
        {
            _serializer = new Serializer<AccommodationReservation>();
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<AccommodationReservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public AccommodationReservation GetById(int id)
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.FirstOrDefault(r => r.Id == id);
        }

        public List<AccommodationReservation> GetByAccommodationId(int accommodationId)
        {
            _reservations = _serializer.FromCSV(FilePath);
            return _reservations.Where(r => r.Accommodation.Id == accommodationId).ToList();
        }

        public AccommodationReservation Save(AccommodationReservation reservation)
        {
            reservation.Id = NextId();
            _reservations = _serializer.FromCSV(FilePath);
            _reservations.Add(reservation);
            _serializer.ToCSV(FilePath, _reservations);
            return reservation;
        }

        public AccommodationReservation Update(AccommodationReservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            AccommodationReservation current = _reservations.Find(r => r.Id == reservation.Id);
            int index = _reservations.IndexOf(current);
            _reservations.Remove(current);
            _reservations.Insert(index, reservation);
            _serializer.ToCSV(FilePath, _reservations);
            return reservation;
        }

        public void Delete(AccommodationReservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            AccommodationReservation found = _reservations.Find(r => r.Id == reservation.Id);
            _reservations.Remove(found);
            _serializer.ToCSV(FilePath, _reservations);
        }

        public int NextId()
        {
            _reservations = _serializer.FromCSV(FilePath);
            if (_reservations.Count < 1)
            {
                return 1;
            }
            return _reservations.Max(r => r.Id) + 1;
        }

        public List<AccommodationReservation> GetAllWithAccommodationOwners()
        {
            var reservations = _serializer.FromCSV(FilePath);
            var accommodationRepo = new AccommodationRepository();

            foreach (var res in reservations)
            {
                res.Accommodation = accommodationRepo.GetById(res.Accommodation.Id);
            }

            return reservations;
        }

        // Metoda za proveru da li su novi datumi zauzeti
        public bool IsPeriodReserved(int accommodationId, DateOnly newStart, DateOnly newEnd, int excludeReservationId = -1)
        {
            var reservations = GetByAccommodationId(accommodationId);

            return reservations.Any(r =>
                r.Id != excludeReservationId && 
                !(newEnd <= r.StartDate || newStart >= r.EndDate) 
            );
        }



    }
}
