using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository
{
    public class TouristRepository : ITouristRepository
    {
        private const string FilePath = "../../../Resources/Data/tourists.csv";

        private readonly Serializer<Tourist> _serializer;
        private List<Tourist> _tourists;

        public TouristRepository()
        {
            _serializer = new Serializer<Tourist>();
            _tourists = _serializer.FromCSV(FilePath);
        }

        public List<Tourist> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Tourist GetById(int id)
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.FirstOrDefault(t => t.Id == id);
        }

        public Tourist GetByUserId(int userId)
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.FirstOrDefault(t => t.UserId == userId);
        }

        public Tourist Save(Tourist tourist)
        {
            tourist.Id = NextId();
            _tourists = _serializer.FromCSV(FilePath);
            _tourists.Add(tourist);
            _serializer.ToCSV(FilePath, _tourists);
            return tourist;
        }

        public Tourist Update(Tourist tourist)
        {
            _tourists = _serializer.FromCSV(FilePath);
            Tourist current = _tourists.Find(t => t.Id == tourist.Id);
            if (current != null)
            {
                int index = _tourists.IndexOf(current);
                _tourists[index] = tourist;
                _serializer.ToCSV(FilePath, _tourists);
            }
            return tourist;
        }

        public void Delete(Tourist tourist)
        {
            _tourists = _serializer.FromCSV(FilePath);
            Tourist found = _tourists.Find(t => t.Id == tourist.Id);
            if (found != null)
            {
                _tourists.Remove(found);
                _serializer.ToCSV(FilePath, _tourists);
            }
        }

        public int NextId()
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.Count == 0 ? 1 : _tourists.Max(t => t.Id) + 1;
        }
    }
}
