using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using System.Globalization;

namespace BookingApp.Domain.Model
{
    public class ComplexTourPart : ISerializable
    {
        public int Id { get; set; }
        public int ComplexTourRequestId { get; set; }
        public int LocationId { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public TourPartStatus Status { get; set; }
        public int? GuideId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public List<int> ParticipantIds { get; set; } // ID-jevi učesnika

        // Navigation properties
        public ComplexTourRequest ComplexTourRequest { get; set; }
        public Location Location { get; set; }
        public User Guide { get; set; }
        public List<ParticipantInfo> Participants { get; set; } // Lista učesnika

        public ComplexTourPart()
        {
            CreatedAt = DateTime.Now;
            Status = TourPartStatus.Pending;
            ParticipantIds = new List<int>();
            Participants = new List<ParticipantInfo>();
        }

        public ComplexTourPart(int complexTourRequestId, int locationId, string description,
            string language, int numberOfPeople, DateTime startDate, DateTime endDate,
            List<ParticipantInfo> participants)
        {
            ComplexTourRequestId = complexTourRequestId;
            LocationId = locationId;
            Description = description;
            Language = language;
            NumberOfPeople = numberOfPeople;
            StartDate = startDate;
            EndDate = endDate;
            Participants = participants ?? new List<ParticipantInfo>();
            ParticipantIds = new List<int>();
            CreatedAt = DateTime.Now;
            Status = TourPartStatus.Pending;
        }

        public enum TourPartStatus
        {
            Pending,   // Na čekanju
            Accepted,  // Prihvaćen od strane vodiča
            Invalid    // Nevažeći (istekao rok)
        }

        // ISerializable implementation
        public string[] ToCSV()
        {
            var participantIdsString = string.Join(";", ParticipantIds);
            return new string[]
            {
                Id.ToString(),
                ComplexTourRequestId.ToString(),
                LocationId.ToString(),
                Description ?? "",
                Language ?? "",
                NumberOfPeople.ToString(),
                StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ((int)Status).ToString(),
                GuideId?.ToString() ?? "",
                ScheduledDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                participantIdsString
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ComplexTourRequestId = int.Parse(values[1]);
            LocationId = int.Parse(values[2]);
            Description = values[3];
            Language = values[4];
            NumberOfPeople = int.Parse(values[5]);
            StartDate = DateTime.Parse(values[6]);
            EndDate = DateTime.Parse(values[7]);
            CreatedAt = DateTime.Parse(values[8]);
            Status = (TourPartStatus)int.Parse(values[9]);

            // ✅ ISPRAVKA: Kreiraj User objekat kao u Tour klasi
            if (!string.IsNullOrWhiteSpace(values[10]) && int.TryParse(values[10], out int guideId))
            {
                GuideId = guideId;
                Guide = new User { Id = guideId };
            }
            else
            {
                GuideId = null;
                Guide = null;
            }

          
            if (values.Length > 11 && !string.IsNullOrWhiteSpace(values[11]) && DateTime.TryParse(values[11], out DateTime scheduledDate))
            {
                ScheduledDate = scheduledDate;
            }
            else
            {
                ScheduledDate = null;
            }

       
            if (values.Length > 12 && !string.IsNullOrWhiteSpace(values[12]))
            {
                ParticipantIds = values[12].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => int.Parse(x.Trim()))
                    .ToList();
            }
            else
            {
                ParticipantIds = new List<int>();
            }
        }
        public bool IsWithinDateRange(DateTime date)
        {
            return date >= StartDate && date <= EndDate;
        }
    }

}
