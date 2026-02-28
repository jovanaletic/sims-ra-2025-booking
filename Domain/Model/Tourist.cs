using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class Tourist : ISerializable
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        public Tourist() { }

        public Tourist(int id, int userId, string name, string surname, int age)
        {
            Id = id;
            UserId = userId;
            Name = name;
            Surname = surname;
            Age = age;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
            Id.ToString(),
            UserId.ToString(),
            Name,
            Surname,
            Age.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            UserId = int.Parse(values[1]);
            Name = values[2];
            Surname = values[3];
            Age = int.Parse(values[4]);
        }
    }
}
