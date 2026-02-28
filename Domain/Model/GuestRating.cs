using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Model
{
    public class GuestRating : ISerializable
    {
        public int Id { get; set; }
        public AccommodationReservation Reservation { get; set; }
        public int Cleanliness { get; set; }
        public int RulesRespect { get; set; }
        public string Comment { get; set; }

        public GuestRating() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Reservation.Id.ToString(),
                Cleanliness.ToString(),
                RulesRespect.ToString(),
                Comment
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Reservation = new AccommodationReservation { Id = int.Parse(values[1]) };
            Cleanliness = int.Parse(values[2]);
            RulesRespect = int.Parse(values[3]);
            Comment = values[4];
        }
    }
}
