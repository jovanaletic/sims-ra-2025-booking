using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Serializer;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repository
{
    public class TourRepository : ITourRepository
    {
        private const string FilePath = "../../../Resources/Data/tours.csv";

        private readonly Serializer<Tour> _serializer;
        private List<Tour> _tours;

        public TourRepository()
        {
            _serializer = new Serializer<Tour>();
            _tours = _serializer.FromCSV(FilePath);
        }

        public List<Tour> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Tour GetById(int id)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.FirstOrDefault(t => t.Id == id);
        }

        public Tour Save(Tour tour)
        {
            tour.Id = NextId();
            _tours = _serializer.FromCSV(FilePath);
            _tours.Add(tour);
            _serializer.ToCSV(FilePath, _tours);
            return tour;
        }

        public Tour Create(Tour tour)
        {
            return Save(tour);
        }

        public Tour Update(Tour tour)
        {
            _tours = _serializer.FromCSV(FilePath);
            Tour current = _tours.Find(t => t.Id == tour.Id);
            int index = _tours.IndexOf(current);
            _tours.Remove(current);
            _tours.Insert(index, tour);
            _serializer.ToCSV(FilePath, _tours);
            return tour;
        }

        public void Delete(Tour tour)
        {
            _tours = _serializer.FromCSV(FilePath);
            Tour found = _tours.Find(t => t.Id == tour.Id);
            _tours.Remove(found);
            _serializer.ToCSV(FilePath, _tours);
        }

        public int NextId()
        {
            _tours = _serializer.FromCSV(FilePath);
            if (_tours.Count < 1)
            {
                return 1;
            }
            return _tours.Max(t => t.Id) + 1;
        }

        public List<Tour> GetByGuideId(int guideId)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.Where(t => t.Guide.Id == guideId).ToList();
        }

        public List<Tour> GetUpcomingTours()
        {
            _tours = _serializer.FromCSV(FilePath);
            DateTime now = DateTime.Now;

            return _tours.Where(t => t.StartTimes.Any(st => st.StartTime > now)).ToList();
        }

        public List<Tour> GetPastTours()
        {
            _tours = _serializer.FromCSV(FilePath);
            DateTime now = DateTime.Now;

            return _tours.Where(t => t.StartTimes.All(st => st.StartTime < now)).ToList();
        }

        public List<Tour> GetAllWithDetails()
        {
            var locations = new LocationRepository().GetAll().ToDictionary(l => l.Id);
            var users = new UserRepository().GetAll().ToDictionary(u => u.Id);
            var keyPoints = new KeyPointRepository().GetAll().ToDictionary(kp => kp.Id);
            var times = new TourStartTimeRepository().GetAll().ToDictionary(ts => ts.Id);
            var images = new ImageRepository().GetAll().ToDictionary(img => img.Id);

            _tours = _serializer.FromCSV(FilePath);

            foreach (var tour in _tours)
            {
                tour.Location = TryGetById(locations, tour.Location.Id);
                tour.Guide = TryGetById(users, tour.Guide.Id);
                tour.KeyPoints = MapItemsById(tour.KeyPoints, keyPoints);
                tour.StartTimes = MapItemsById(tour.StartTimes, times);
                tour.Images = MapItemsById(tour.Images, images);
            }

            return _tours;
        }

        private T TryGetById<T>(Dictionary<int, T> dict, int id) where T : class
        {
            dict.TryGetValue(id, out var result);
            return result;
        }

        private List<T> MapItemsById<T>(List<T> items, Dictionary<int, T> dict) where T : class
        {
            var result = new List<T>();
            foreach (var item in items)
            {
                var idProp = item.GetType().GetProperty("Id");
                if (idProp != null && dict.TryGetValue((int)idProp.GetValue(item), out var found))
                    result.Add(found);
            }
            return result;
        }
        public void Delete(int tourId)
        {
            var allTours = GetAll();
            var tour = allTours.FirstOrDefault(t => t.Id == tourId);
            if (tour != null)
            {
                allTours.Remove(tour);
                _serializer.ToCSV(FilePath, allTours); 
            }
        }
    }
}
