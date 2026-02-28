using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class TourSession : ISerializable
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public int GuideId { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public int CurrentKeyPointId { get; set; }

        public List<int> PresentTouristIds { get; set; }

   
        public List<int> MarkedKeyPointIds { get; set; }

        
        public Dictionary<int, int> TouristJoinedAtKeyPointId { get; set; }

        public TourSession()
        {
            PresentTouristIds = new List<int>();
            MarkedKeyPointIds = new List<int>();
            TouristJoinedAtKeyPointId = new Dictionary<int, int>();
        }

        public TourSession(int id, int tourId, DateTime startedAt, DateTime? endedAt,
                           int currentKeyPointId, List<int> presentTouristIds,
                           List<int> markedKeyPointIds, Dictionary<int, int> touristJoinedAtKeyPointId)
        {
            Id = id;
            TourId = tourId;
            StartedAt = startedAt;
            EndedAt = endedAt;
            CurrentKeyPointId = currentKeyPointId;
            PresentTouristIds = presentTouristIds ?? new List<int>();
            MarkedKeyPointIds = markedKeyPointIds ?? new List<int>();
            TouristJoinedAtKeyPointId = touristJoinedAtKeyPointId ?? new Dictionary<int, int>();

        }

     
        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TourId.ToString(),
                GuideId.ToString(),
                StartedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                EndedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                CurrentKeyPointId.ToString(),
                string.Join(",", PresentTouristIds),
                string.Join(",", MarkedKeyPointIds),
                string.Join(",", TouristJoinedAtKeyPointId.Select(kvp => $"{kvp.Key}:{kvp.Value}"))
            };
        }

    
        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourId = int.Parse(values[1]);
            GuideId = int.Parse(values[2]);

            string format = "yyyy-MM-dd HH:mm:ss";
            StartedAt = DateTime.ParseExact(values[3], format, null);
            EndedAt = string.IsNullOrEmpty(values[4]) ? (DateTime?)null : DateTime.ParseExact(values[4], format, null);
            CurrentKeyPointId = int.Parse(values[5]);

            PresentTouristIds = string.IsNullOrEmpty(values[6])
                ? new List<int>()
                : values[6].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

            MarkedKeyPointIds = string.IsNullOrEmpty(values[7])
                ? new List<int>()
                : values[7].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

            TouristJoinedAtKeyPointId = string.IsNullOrEmpty(values[8])
                ? new Dictionary<int, int>()
                : values[8].Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Split(':'))
                    .ToDictionary(arr => int.Parse(arr[0]), arr => int.Parse(arr[1]));
        }

        
        public int? GetJoinedKeyPointIdForTourist(int touristId)
        {
            if (TouristJoinedAtKeyPointId.TryGetValue(touristId, out int keyPointId))
                return keyPointId;
            return null;
        }

      
        public void LoadPresentTouristsFromReservations(TourReservationRepository repo)
        {
            if (repo == null) return;

            var reservations = repo.GetAll().Where(r => r.TourId == TourId).ToList();

        
            PresentTouristIds = reservations.Select(r => r.TouristId).ToList();

           
        }
    }
}
