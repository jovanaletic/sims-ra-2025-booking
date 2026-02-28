using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class AccommodationReservationDTO : INotifyPropertyChanged
    {
        public AccommodationReservationDTO() { }

        public AccommodationReservationDTO(AccommodationReservation res)
        {
            Id = res.Id;

            if (res.Accommodation != null && res.Accommodation.Id != 0)
            {
                var accRepo = new AccommodationRepository();
                var accFull = accRepo.GetById(res.Accommodation.Id);
                Accommodation = new AccommodationDTO(accFull ?? res.Accommodation);
            }
            else
            {
                Accommodation = null;
            }

            if (res.Guest != null && res.Guest.Id != 0)
            {
                var userRepo = new UserRepository();
                Guest = new UserDTO(userRepo.GetById(res.Guest.Id));
            }
            else
            {
                Guest = null;
            }

            StartDate = res.StartDate.ToDateTime(TimeOnly.MinValue);
            EndDate = res.EndDate.ToDateTime(TimeOnly.MinValue);
            GuestsNumber = res.GuestsNumber;
        }


        public AccommodationReservation ToAccommodationReservation()
        {
            return new AccommodationReservation
            {
                Id = Id,
                Accommodation = Accommodation?.ToAccommodation(),
                Guest = Guest?.ToUser(),
                StartDate = StartDate.HasValue ? DateOnly.FromDateTime(StartDate.Value) : default,
                EndDate = EndDate.HasValue ? DateOnly.FromDateTime(EndDate.Value) : default,
                GuestsNumber = GuestsNumber
            };
        }

        public int Id { get; set; }

        private AccommodationDTO _accommodation;
        public AccommodationDTO Accommodation
        {
            get => _accommodation;
            set { if (_accommodation != value) { _accommodation = value; OnPropertyChanged(); } }
        }

        private UserDTO _guest;
        public UserDTO Guest
        {
            get => _guest;
            set { if (_guest != value) { _guest = value; OnPropertyChanged(); } }
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set { if (_startDate != value) { _startDate = value; OnPropertyChanged(); } }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set { if (_endDate != value) { _endDate = value; OnPropertyChanged(); } }
        }

        private int _guestsNumber;
        public int GuestsNumber
        {
            get => _guestsNumber;
            set { if (_guestsNumber != value) { _guestsNumber = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
