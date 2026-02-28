using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using BookingApp.Serializer;
using System.Globalization;

namespace BookingApp.Domain.Model
{

    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public DateTime CreatedAt { get; set; }
        public ComplexTourRequestStatus Status { get; set; }
        public List<int> TourPartIds { get; set; } // Lista ID-jeva delova ture

        // Navigation properties
        public User Tourist { get; set; }
        public List<ComplexTourPart> TourParts { get; set; }

        public ComplexTourRequest()
        {
            TourPartIds = new List<int>();
            TourParts = new List<ComplexTourPart>();
            CreatedAt = DateTime.Now;
            Status = ComplexTourRequestStatus.Pending;
        }

        public ComplexTourRequest(int touristId, List<ComplexTourPart> tourParts)
        {
            TouristId = touristId;
            TourParts = tourParts ?? new List<ComplexTourPart>();
            TourPartIds = new List<int>();
            CreatedAt = DateTime.Now;
            Status = ComplexTourRequestStatus.Pending;
        }

        public enum ComplexTourRequestStatus
        {
            Pending,    // Na čekanju
            Accepted,   // Prihvaćen (svi delovi prihvaćeni)
            Invalid,    // Nevažeći (istekao rok)
            Cancelled   // Otkazan
        }

        // ISerializable implementation
        public string[] ToCSV()
        {
            var tourPartIdsString = string.Join(";", TourPartIds);
            return new string[]
            {
                Id.ToString(),
                TouristId.ToString(),
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ((int)Status).ToString(),
                tourPartIdsString
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TouristId = int.Parse(values[1]);
            CreatedAt = DateTime.Parse(values[2], System.Globalization.CultureInfo.InvariantCulture);
            Status = (ComplexTourRequestStatus)int.Parse(values[3]);

            if (!string.IsNullOrEmpty(values[4]))
            {
                TourPartIds = values[4].Split(';')
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Select(int.Parse)
                    .ToList();
            }
            else
            {
                TourPartIds = new List<int>();
            }
        }

        public bool AreAllPartsAccepted()
        {
            return TourParts != null && TourParts.All(part => part.Status == ComplexTourPart.TourPartStatus.Accepted);
        }

        public bool HasExpiredPart()
        {
            return TourParts != null && TourParts.Any(part =>
                part.Status == ComplexTourPart.TourPartStatus.Pending &&
                part.StartDate.AddHours(-48) <= DateTime.Now);
        }
    }

}