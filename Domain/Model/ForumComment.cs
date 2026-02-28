using BookingApp.Serializer;
using System;
namespace BookingApp.Domain.Model
{
    public class ForumComment : ISerializable
    {
        public int Id { get; set; }
        public int ForumId { get; set; }
        public DateTime CreationTime { get; set; }
        public string Text { get; set; }
        public User User { get; set; }
        public int ReportCount { get; set; } = 0;

        public ForumComment() { }

        public ForumComment(int forumId, DateTime creationTime, string text, User user)
        {
            ForumId = forumId;
            CreationTime = creationTime;
            Text = text;
            User = user;
            ReportCount = 0;
        }

        public string[] ToCSV()
        {
            string[] csvValues = {
                Id.ToString(),
                ForumId.ToString(),
                CreationTime.ToString(),
                Text,
                User.Id.ToString(),
                ReportCount.ToString()  // DODATO
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            ForumId = Convert.ToInt32(values[1]);
            CreationTime = Convert.ToDateTime(values[2]);
            Text = values[3];
            User = new User() { Id = Convert.ToInt32(values[4]) };

            // Kompatibilnost sa starim podacima
            if (values.Length > 5)
            {
                ReportCount = Convert.ToInt32(values[5]);
            }
            else
            {
                ReportCount = 0;
            }
        }
    }
}