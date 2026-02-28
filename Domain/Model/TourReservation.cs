using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class TourReservation : ISerializable
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public int TouristId { get; set; }   
        public int NumberOfGuests { get; set; }  
        public List<int> TourGuestIds { get; set; }

        public TourReservation()
        {
            TourGuestIds = new List<int>();
        }

        public TourReservation(int id, int tourId, int touristId, int numberOfGuests, List<int> guestIds)
        {
            Id = id;
            TourId = tourId;
            TouristId = touristId;
            NumberOfGuests = numberOfGuests;
            TourGuestIds = guestIds;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TourId.ToString(),
                TouristId.ToString(),
                NumberOfGuests.ToString(),
                string.Join(",", TourGuestIds)
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourId = int.Parse(values[1]);
            TouristId = int.Parse(values[2]);
            NumberOfGuests = int.Parse(values[3]);

            TourGuestIds = values[4]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();
        }
    }
}


