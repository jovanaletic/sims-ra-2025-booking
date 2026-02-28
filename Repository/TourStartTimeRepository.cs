using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourStartTimeRepository : ITourStartTimeRepository
    {
        private const string FilePath = "../../../Resources/Data/tourStartTimes.csv";

        private readonly Serializer<TourStartTime> _serializer;
        private List<TourStartTime> _startTimes;

        public TourStartTimeRepository()
        {
            _serializer = new Serializer<TourStartTime>();
            _startTimes = _serializer.FromCSV(FilePath);
        }

        public List<TourStartTime> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourStartTime GetById(int id)
        {
            _startTimes = _serializer.FromCSV(FilePath);
            return _startTimes.FirstOrDefault(t => t.Id == id);
        }

        public TourStartTime Save(TourStartTime startTime)
        {
            startTime.Id = NextId();
            _startTimes = _serializer.FromCSV(FilePath);
            _startTimes.Add(startTime);
            _serializer.ToCSV(FilePath, _startTimes);
            return startTime;
        }

        public TourStartTime Update(TourStartTime startTime)
        {
            _startTimes = _serializer.FromCSV(FilePath);
            TourStartTime current = _startTimes.Find(t => t.Id == startTime.Id);
            int index = _startTimes.IndexOf(current);
            _startTimes.Remove(current);
            _startTimes.Insert(index, startTime);
            _serializer.ToCSV(FilePath, _startTimes);
            return startTime;
        }

        public void Delete(TourStartTime startTime)
        {
            _startTimes = _serializer.FromCSV(FilePath);
            TourStartTime found = _startTimes.Find(t => t.Id == startTime.Id);
            _startTimes.Remove(found);
            _serializer.ToCSV(FilePath, _startTimes);
        }

        public int NextId()
        {
            _startTimes = _serializer.FromCSV(FilePath);
            if (_startTimes.Count < 1)
            {
                return 1;
            }
            return _startTimes.Max(t => t.Id) + 1;
        }
    }
}
