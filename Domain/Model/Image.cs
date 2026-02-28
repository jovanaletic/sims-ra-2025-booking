using System;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class Image : ISerializable
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public int AccommodationId { get; set; }

        public string PackUri
        {
            get
            {
                if (string.IsNullOrEmpty(Path))
                    return null;

                return $"pack://application:,,,/{Path}";
            }
        }

        public Image() { }

        public Image(int id, string path, int accommodationId)
        {
            Id = id;
            Path = path;
            AccommodationId = accommodationId;
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Path, AccommodationId.ToString() };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Path = values[1];
            AccommodationId = int.Parse(values[2]);
        }
    }
}
