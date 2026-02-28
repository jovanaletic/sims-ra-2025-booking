using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class CancelledReservation : ISerializable
    {
        public int Id { get; set; }
        public int OriginalReservationId { get; set; }
        public Accommodation Accommodation { get; set; }
        public User Guest { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int GuestsNumber { get; set; }
        public DateTime CancellationDate { get; set; }
        public string CancellationReason { get; set; }

        public CancelledReservation() { }

        public CancelledReservation(AccommodationReservation reservation, string reason)
        {
            OriginalReservationId = reservation.Id;
            Accommodation = reservation.Accommodation;
            Guest = reservation.Guest;
            StartDate = reservation.StartDate;
            EndDate = reservation.EndDate;
            GuestsNumber = reservation.GuestsNumber;
            CancellationDate = DateTime.Now;
            CancellationReason = reason;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                OriginalReservationId.ToString(),
                Accommodation?.Id.ToString() ?? "0",
                Guest?.Id.ToString() ?? "0",
                StartDate.ToString("yyyy-MM-dd"),
                EndDate.ToString("yyyy-MM-dd"),
                GuestsNumber.ToString(),
                CancellationDate.ToString("yyyy-MM-dd HH:mm:ss"),
                CancellationReason ?? ""
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            OriginalReservationId = int.Parse(values[1]);

            if (int.Parse(values[2]) > 0)
                Accommodation = new Accommodation { Id = int.Parse(values[2]) };

            if (int.Parse(values[3]) > 0)
                Guest = new User { Id = int.Parse(values[3]) };

            StartDate = DateOnly.Parse(values[4]);
            EndDate = DateOnly.Parse(values[5]);
            GuestsNumber = int.Parse(values[6]);
            CancellationDate = DateTime.Parse(values[7]);
            CancellationReason = values[8];
        }
    }
}