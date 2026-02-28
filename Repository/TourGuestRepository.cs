using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class TourGuestRepository : ITourGuestRepository
    {
        private const string FilePath = "../../../Resources/Data/tourGuests.csv";
        private readonly Serializer<TourGuest> _serializer;
        private List<TourGuest> _guests;

        public TourGuestRepository()
        {
            _serializer = new Serializer<TourGuest>();
            _guests = _serializer.FromCSV(FilePath);
        }

        public List<TourGuest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourGuest GetById(int id)
        {
            _guests = _serializer.FromCSV(FilePath);
            return _guests.FirstOrDefault(g => g.Id == id);
        }

        public TourGuest Save(TourGuest guest)
        {
            guest.Id = NextId();
            _guests = _serializer.FromCSV(FilePath);
            _guests.Add(guest);
            _serializer.ToCSV(FilePath, _guests);
            return guest;
        }

        public TourGuest Update(TourGuest guest)
        {
            _guests = _serializer.FromCSV(FilePath);
            TourGuest current = _guests.Find(g => g.Id == guest.Id);
            int index = _guests.IndexOf(current);
            _guests.Remove(current);
            _guests.Insert(index, guest);
            _serializer.ToCSV(FilePath, _guests);
            return guest;
        }

        public void Delete(TourGuest guest)
        {
            _guests = _serializer.FromCSV(FilePath);
            TourGuest found = _guests.Find(g => g.Id == guest.Id);
            _guests.Remove(found);
            _serializer.ToCSV(FilePath, _guests);
        }

        public int NextId()
        {
            _guests = _serializer.FromCSV(FilePath);
            return _guests.Count < 1 ? 1 : _guests.Max(g => g.Id) + 1;
        }
    }
}
