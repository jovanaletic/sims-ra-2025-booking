using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class ParticipantInfo : ISerializable
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int TourRequestId { get; set; }

        public ParticipantInfo() { }

        public ParticipantInfo(int id, string firstName, string lastName, int age, int tourRequestId)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            TourRequestId = tourRequestId;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                FirstName,
                LastName,
                Age.ToString(),
                TourRequestId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            FirstName = values[1];
            LastName = values[2];
            Age = int.Parse(values[3]);
            TourRequestId = int.Parse(values[4]);
        }
    }
}
