using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class CancelledReservationDTO : INotifyPropertyChanged
    {
        public CancelledReservationDTO() { }

        public CancelledReservationDTO(CancelledReservation cancelled)
        {
            Id = cancelled.Id;
            OriginalReservationId = cancelled.OriginalReservationId;

            if (cancelled.Accommodation != null && cancelled.Accommodation.Id != 0)
            {
                var accRepo = new AccommodationRepository();
                var accFull = accRepo.GetById(cancelled.Accommodation.Id);
                Accommodation = new AccommodationDTO(accFull ?? cancelled.Accommodation);
            }

            if (cancelled.Guest != null && cancelled.Guest.Id != 0)
            {
                var userRepo = new UserRepository();
                Guest = new UserDTO(userRepo.GetById(cancelled.Guest.Id));
            }

            StartDate = cancelled.StartDate.ToDateTime(TimeOnly.MinValue);
            EndDate = cancelled.EndDate.ToDateTime(TimeOnly.MinValue);
            GuestsNumber = cancelled.GuestsNumber;
            CancellationDate = cancelled.CancellationDate;
            CancellationReason = cancelled.CancellationReason;
        }

        public CancelledReservation ToCancelledReservation()
        {
            return new CancelledReservation
            {
                Id = Id,
                OriginalReservationId = OriginalReservationId,
                Accommodation = Accommodation?.ToAccommodation(),
                Guest = Guest?.ToUser(),
                StartDate = StartDate.HasValue ? DateOnly.FromDateTime(StartDate.Value) : default,
                EndDate = EndDate.HasValue ? DateOnly.FromDateTime(EndDate.Value) : default,
                GuestsNumber = GuestsNumber,
                CancellationDate = CancellationDate,
                CancellationReason = CancellationReason
            };
        }

        public int Id { get; set; }
        public int OriginalReservationId { get; set; }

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

        private DateTime _cancellationDate;
        public DateTime CancellationDate
        {
            get => _cancellationDate;
            set { if (_cancellationDate != value) { _cancellationDate = value; OnPropertyChanged(); } }
        }

        private string _cancellationReason;
        public string CancellationReason
        {
            get => _cancellationReason;
            set { if (_cancellationReason != value) { _cancellationReason = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}