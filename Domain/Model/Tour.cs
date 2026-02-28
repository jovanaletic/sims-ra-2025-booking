using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Repository;
using System.Security.Cryptography;

namespace BookingApp.Domain.Model
{
    public class Tour : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int MaxTourists { get; set; }
        public List<KeyPoint> KeyPoints { get; set; }
        public List<TourStartTime> StartTimes { get; set; }
        public double DurationHours { get; set; }
        public List<Image> Images { get; set; }
        public User Guide { get; set; }

        public Tour() { }

        public Tour(int id, string name, Location location, string description, string language, int maxTourists,
                    List<KeyPoint> keyPoints, List<TourStartTime> startTimes, double durationHours,
                    List<Image> images, User guide)
        {
            if (keyPoints.Count < 2)
                throw new ArgumentException("Tura mora imati najmanje dve ključne tačke.");

            Id = id;
            Name = name;
            Location = location;
            Description = description;
            Language = language;
            MaxTourists = maxTourists;
            KeyPoints = keyPoints;
            StartTimes = startTimes;
            DurationHours = durationHours;
            Images = images;
            Guide = guide;
        }



        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                Location.Id.ToString(),
                Description,
                Language,
                MaxTourists.ToString(),

                string.Join(",", KeyPoints.Select(kp => kp.Id)),

                string.Join(",", StartTimes.Select(st => st.Id)),
                DurationHours.ToString(),
                string.Join(",", Images.Select(img => img.Id)),
                Guide.Id.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            Location = new Location { Id = int.Parse(values[2]) };
            Description = values[3];
            Language = values[4];
            MaxTourists = int.Parse(values[5]);

            var keyPointRepository = new KeyPointRepository();
            KeyPoints = values[6].Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(idStr => keyPointRepository.GetById(int.Parse(idStr)))
                                .Where(kp => kp != null)
                                .ToList();

            var startTimeRepository = new TourStartTimeRepository();
            StartTimes = values[7].Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(idStr => startTimeRepository.GetById(int.Parse(idStr)))
                                 .Where(st => st != null)
                                 .ToList();

            DurationHours = double.Parse(values[8]);

            var imageRepository = new ImageRepository();
            Images = values[9].Split(',', StringSplitOptions.RemoveEmptyEntries)
                              .Select(idStr => imageRepository.GetById(int.Parse(idStr)))
                              .Where(img => img != null)
                              .ToList();

            Guide = new User { Id = int.Parse(values[10]) };
        }
        public static List<KeyPoint> ParseAndSaveKeyPoints(string keyPointsInput, KeyPointRepository keyPointRepo)
        {
            var names = keyPointsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(n => n.Trim()).ToList();

            var keyPoints = new List<KeyPoint>();
            int order = 1;
            foreach (var name in names)
            {
                var kp = keyPointRepo.Save(new KeyPoint { Name = name, Order = order++ });
                keyPoints.Add(kp);
            }

            if (keyPoints.Count < 2)
                throw new ArgumentException("Tura mora imati najmanje dve ključne tačke.");

            return keyPoints;
        }

        public static List<TourStartTime> ParseAndSaveStartTimes(string startTimesInput, TourStartTimeRepository startTimeRepo)
        {
            var startTimeStrings = startTimesInput.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var startTimes = new List<TourStartTime>();

            foreach (var timeStr in startTimeStrings)
            {
                if (DateTime.TryParse(timeStr.Trim(), out DateTime dt))
                {
                    var st = startTimeRepo.Save(new TourStartTime { StartTime = dt });
                    startTimes.Add(st);
                }
                else
                {
                    throw new FormatException($"Neispravan datum: {timeStr}");
                }
            }

            return startTimes;
        }

    }
}
