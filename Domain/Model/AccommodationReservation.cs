using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class AccommodationReservation : ISerializable
    {
        public int Id { get; set; }
        public Accommodation Accommodation { get; set; }
        public User Guest { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int GuestsNumber { get; set; }

        public AccommodationReservation() { }

        public AccommodationReservation(int id, Accommodation accommodation, User guest, DateOnly startDate, DateOnly endDate, int guestsNumber)
        {
            Id = id;
            Accommodation = accommodation;
            Guest = guest;
            StartDate = startDate;
            EndDate = endDate;
            GuestsNumber = guestsNumber;
        }

        public string[] ToCSV()
        {
            string[] csvValues = {

                Id.ToString(),
                Accommodation.Id.ToString(),
                Guest.Id.ToString(),
                StartDate.ToString("dd-MM-yyyy"),
                EndDate.ToString("dd-MM-yyyy"),
                GuestsNumber.ToString(),
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Accommodation = new Accommodation { Id = int.Parse(values[1]) };
            Guest = new User { Id = int.Parse(values[2]) };
            StartDate = DateOnly.ParseExact(values[3], "dd-MM-yyyy");
            EndDate = DateOnly.ParseExact(values[4], "dd-MM-yyyy");
            GuestsNumber = int.Parse(values[5]);


        }

        public bool IsFinished()
        {
            return EndDate < DateOnly.FromDateTime(DateTime.Today);
        }

        public bool CanBeRated()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            bool within5Days = today.DayNumber - EndDate.DayNumber <= 5;

            var ratingRepo = new AccommodationRatingRepository(new AccommodationReservationRepository());
            bool alreadyRated = ratingRepo.GetAll().Any(r => r.Reservation.Id == Id);

            return within5Days && !alreadyRated;
        }


    }
}
