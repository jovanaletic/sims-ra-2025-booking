using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.Model
{
    public class Forum : ISerializable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public Location Location { get; set; }
        public User Creator { get; set; }
        public DateTime CreationTime { get; set; }
        public bool IsOpen { get; set; }
        public List<Comment> Comments { get; set; }

        public Forum()
        {
            Comments = new List<Comment>();
        }

        public Forum(string title, Location location, User creator)
        {
            Title = title;
            Location = location;
            Creator = creator;
            CreationTime = DateTime.Now;
            IsOpen = true;
            Comments = new List<Comment>();
        }

        public string[] ToCSV()
        {
            string[] csvValues = {
                Id.ToString(),
                Title,
                Location.Id.ToString(),
                Creator.Id.ToString(),
                CreationTime.ToString(),
                IsOpen.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Title = values[1];
            Location = new Location() { Id = Convert.ToInt32(values[2]) };
            Creator = new User() { Id = Convert.ToInt32(values[3]) };
            CreationTime = Convert.ToDateTime(values[4]);
            IsOpen = Convert.ToBoolean(values[5]);
            Comments = new List<Comment>();
        }
    }
}