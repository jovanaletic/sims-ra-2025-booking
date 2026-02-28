using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using BookingApp.Repository;

namespace BookingApp.Domain.Model
{
    public class TourRequest : ISerializable
    {
        public enum TourRequestStatus
        {
            Pending = 0,
            Accepted = 1,
            Invalid = 2
        }

        public int Id { get; set; }
        public int LocationId { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public TourRequestStatus Status { get; set; }
        public int TouristId { get; set; }
        public int? GuideId { get; set; }
        public DateTime? ScheduledDate { get; set; }

    
        public Location Location { get; set; }
        public User Tourist { get; set; }
        public User Guide { get; set; }

        public TourRequest()
        {
            CreatedAt = DateTime.Now;
            Status = TourRequestStatus.Pending;
        }

        public TourRequest(int id, int locationId, string description, string language,
                          int numberOfPeople, DateTime startDate, DateTime endDate, int touristId)
        {
            Id = id;
            LocationId = locationId;
            Description = description;
            Language = language;
            NumberOfPeople = numberOfPeople;
            StartDate = startDate;
            EndDate = endDate;
            TouristId = touristId;
            CreatedAt = DateTime.Now;
            Status = TourRequestStatus.Pending;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                LocationId.ToString(),
                Description,
                Language,
                NumberOfPeople.ToString(),
                StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ((int)Status).ToString(),
                TouristId.ToString(),
                GuideId?.ToString() ?? "",
                ScheduledDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            LocationId = int.Parse(values[1]);
            Description = values[2];
            Language = values[3];
            NumberOfPeople = int.Parse(values[4]);
            StartDate = DateTime.Parse(values[5]);
            EndDate = DateTime.Parse(values[6]);
            CreatedAt = DateTime.Parse(values[7]);
            Status = (TourRequestStatus)int.Parse(values[8]);
            TouristId = int.Parse(values[9]);
            GuideId = string.IsNullOrEmpty(values[10]) ? null : int.Parse(values[10]);
            ScheduledDate = string.IsNullOrEmpty(values[11]) ? null : DateTime.Parse(values[11]);

           
            LoadNavigationProperties();
        }

        private void LoadNavigationProperties()
        {
            try
            {
                var locationRepository = new LocationRepository();
                Location = locationRepository.GetById(LocationId);

                var userRepository = new UserRepository();
                Tourist = userRepository.GetById(TouristId);

                if (GuideId.HasValue)
                    Guide = userRepository.GetById(GuideId.Value);
            }
            catch
            {
               
            }
        }
    }
}