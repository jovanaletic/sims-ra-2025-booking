using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class GuestRatingDTO : INotifyPropertyChanged
    {
        public GuestRatingDTO() { }

        public GuestRatingDTO(GuestRating rating)
        {
            Id = rating.Id;

            
            if (rating.Reservation != null && rating.Reservation.Id != 0)
            {
                var resRepo = new AccommodationReservationRepository();
                var reservation = resRepo.GetById(rating.Reservation.Id);
                Reservation = new AccommodationReservationDTO(reservation);
            }
            else
            {
                Reservation = null;
            }

            Cleanliness = rating.Cleanliness;
            RulesRespect = rating.RulesRespect;
            Comment = rating.Comment;
        }

        public GuestRating ToGuestRating()
        {
            return new GuestRating
            {
                Id = Id,
                Reservation = Reservation?.ToAccommodationReservation(),
                Cleanliness = Cleanliness,
                RulesRespect = RulesRespect,
                Comment = Comment
            };
        }

        public int Id { get; set; }

        private AccommodationReservationDTO _reservation;
        public AccommodationReservationDTO Reservation
        {
            get => _reservation;
            set { if (_reservation != value) { _reservation = value; OnPropertyChanged(); } }
        }

        private int _cleanliness;
        public int Cleanliness
        {
            get => _cleanliness;
            set { if (_cleanliness != value) { _cleanliness = value; OnPropertyChanged(); } }
        }

        private int _rulesRespect;
        public int RulesRespect
        {
            get => _rulesRespect;
            set { if (_rulesRespect != value) { _rulesRespect = value; OnPropertyChanged(); } }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { if (_comment != value) { _comment = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
