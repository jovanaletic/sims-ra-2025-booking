using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class TourRating : ISerializable
    {
        public int Id { get; set; }
        public int TourSessionId { get; set; }
        public int TouristId { get; set; }

        public int GuideKnowledge { get; set; }
        public int GuideLanguage { get; set; }
        public int TourInterestingness { get; set; }

        public string Comment { get; set; }
        public List<Image> Images { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsValid { get; set; } = true;


        public TourRating()
        {
            Images = new List<Image>();
            CreatedAt = DateTime.Now;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
        Id.ToString(),
        TourSessionId.ToString(),
        TouristId.ToString(),
        GuideKnowledge.ToString(),
        GuideLanguage.ToString(),
        TourInterestingness.ToString(),
        Comment ?? "",
        string.Join(";", Images.Select(img => img.Id.ToString())), 
        CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
        IsValid.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourSessionId = int.Parse(values[1]);
            TouristId = int.Parse(values[2]);
            GuideKnowledge = int.Parse(values[3]);
            GuideLanguage = int.Parse(values[4]);
            TourInterestingness = int.Parse(values[5]);
            Comment = values[6];

            
            if (!string.IsNullOrWhiteSpace(values[7]))
            {
                var imageRepo = new ImageRepository();
                var imageIds = values[7]
                              .Split(';', StringSplitOptions.RemoveEmptyEntries)
                              .Select(int.Parse)
                              .ToList();

                Images = imageIds.Select(id => imageRepo.GetById(id))
                                .Where(img => img != null)
                                .ToList();
            }
            else
            {
                Images = new List<Image>();
            }
           
            Console.WriteLine($"Rating {Id}: Loaded {Images.Count} images");
            foreach (var img in Images)
            {
                Console.WriteLine($"  Image ID: {img.Id}, Path: '{img.Path}'");
            }
            CreatedAt = DateTime.Parse(values[8]);
            IsValid = values.Length > 9 ? bool.Parse(values[9]) : true;
        }
    }
}
