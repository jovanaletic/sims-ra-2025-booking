using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class TourStartTime : ISerializable
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }

        public TourStartTime() { }

        public TourStartTime(int id, DateTime startTime)
        {
            Id = id;
            StartTime = startTime;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                StartTime.ToString("o")
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            StartTime = DateTime.Parse(values[1], null, System.Globalization.DateTimeStyles.RoundtripKind);
        }
    }
}
