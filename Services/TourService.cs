using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class TourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly ILocationRepository _locationRepository;
        private readonly IKeyPointRepository _keyPointRepository;
        private readonly ITourStartTimeRepository _startTimeRepository;
        private readonly IImageRepository _imageRepository;

        public TourService(
            ITourRepository tourRepository,
            ILocationRepository locationRepository,
            IKeyPointRepository keyPointRepository,
            ITourStartTimeRepository startTimeRepository,
            IImageRepository imageRepository)
        {
            _tourRepository = tourRepository;
            _locationRepository = locationRepository;
            _keyPointRepository = keyPointRepository;
            _startTimeRepository = startTimeRepository;
            _imageRepository = imageRepository;
        }

        public TourDTO CreateTour(TourDTO tourDto, UserDTO guide)
        {
            int nextTourId = _tourRepository.GetAll().Any()
                ? _tourRepository.GetAll().Max(t => t.Id) + 1
                : 1;

            tourDto.Id = nextTourId;

            
            var location = _locationRepository.GetAll()
                .FirstOrDefault(l => l.City == tourDto.Location.City && l.Country == tourDto.Location.Country)
                ?? _locationRepository.Save(tourDto.Location.ToLocation());

            tourDto.Location.Id = location.Id;

            
            foreach (var st in tourDto.StartTimes)
                st.Id = _startTimeRepository.Save(st.ToTourStartTime()).Id;

            
            foreach (var img in tourDto.Images)
                img.Id = _imageRepository.Save(new List<string> { img.Path }, nextTourId).First().Id;

            
            var newTour = tourDto.ToTour();
            newTour.Guide = guide.ToUser();

            _tourRepository.Create(newTour);

            return tourDto;
        }

        public List<KeyPointDTO> ParseAndSaveKeyPoints(string input)
        {
            var names = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(n => n.Trim())
                             .ToList();

            var keyPoints = new List<KeyPoint>();
            int order = 1;
            foreach (var name in names)
            {
                var kp = _keyPointRepository.Save(new KeyPoint { Name = name, Order = order++ });
                keyPoints.Add(kp);
            }

            if (keyPoints.Count < 2)
                throw new ArgumentException("Tura mora imati najmanje dve ključne tačke.");

            return keyPoints.Select(kp => new KeyPointDTO(kp)).ToList();
        }

        public List<TourStartTimeDTO> ParseAndSaveStartTimes(string input)
        {
            var startTimeStrings = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var startTimes = new List<TourStartTime>();

            foreach (var timeStr in startTimeStrings)
            {
                if (DateTime.TryParse(timeStr.Trim(), out DateTime dt))
                {
                    var st = _startTimeRepository.Save(new TourStartTime { StartTime = dt });
                    startTimes.Add(st);
                }
                else
                {
                    throw new FormatException($"Neispravan datum: {timeStr}");
                }
            }

            return startTimes.Select(st => new TourStartTimeDTO(st)).ToList();
        }
    }
}
