using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Model
{
    public enum RequestStatus
    {
        U_PROCESU,
        PRIHVACENA,
        ODBIJENA
    }

    public class ReservationChangeRequest : ISerializable
    {
        public int Id { get; set; }

       
        public AccommodationReservation Reservation { get; set; }

        public DateOnly OldStartDate { get; set; }
        public DateOnly OldEndDate { get; set; }
        public DateOnly NewStartDate { get; set; }
        public DateOnly NewEndDate { get; set; }

        public RequestStatus Status { get; set; }
        public string OwnerComment { get; set; }

        public ReservationChangeRequest() { }

        public ReservationChangeRequest(int id, AccommodationReservation reservation,
                                        DateOnly oldStart, DateOnly oldEnd,
                                        DateOnly newStart, DateOnly newEnd,
                                        RequestStatus status, string ownerComment)
        {
            Id = id;
            Reservation = reservation;
            OldStartDate = oldStart;
            OldEndDate = oldEnd;
            NewStartDate = newStart;
            NewEndDate = newEnd;
            Status = status;
            OwnerComment = ownerComment;
        }

        
        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Reservation.Id.ToString(),
                OldStartDate.ToString("dd-MM-yyyy"),
                OldEndDate.ToString("dd-MM-yyyy"),
                NewStartDate.ToString("dd-MM-yyyy"),
                NewEndDate.ToString("dd-MM-yyyy"),
                Status.ToString(),
                OwnerComment
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Reservation = new AccommodationReservation { Id = int.Parse(values[1]) }; // samo ID
            OldStartDate = DateOnly.ParseExact(values[2], "dd-MM-yyyy");
            OldEndDate = DateOnly.ParseExact(values[3], "dd-MM-yyyy");
            NewStartDate = DateOnly.ParseExact(values[4], "dd-MM-yyyy");
            NewEndDate = DateOnly.ParseExact(values[5], "dd-MM-yyyy");
            Status = values[6] switch
            {
                "U_PROCESU" => RequestStatus.U_PROCESU,
                "PRIHVACENA" => RequestStatus.PRIHVACENA,
                _ => RequestStatus.ODBIJENA
            };
            OwnerComment = values.Length > 7 ? values[7] : string.Empty;
        }

    }
}
