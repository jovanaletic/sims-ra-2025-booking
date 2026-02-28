using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class ReservationChangeRequestDTO : INotifyPropertyChanged
    {
        public ReservationChangeRequestDTO() { }

        public ReservationChangeRequestDTO(ReservationChangeRequest req)
        {
            Id = req.Id;

            var fullReservation = req.Reservation;

            // Ako postoji reservation, a nije kompletan -> učitaj ga iz repozitorijuma
            if (fullReservation != null &&
                (fullReservation.Accommodation == null || fullReservation.Guest == null || fullReservation.StartDate == default))
            {
                fullReservation = new AccommodationReservationRepository().GetById(fullReservation.Id) ?? fullReservation;
            }

            Reservation = fullReservation != null ? new AccommodationReservationDTO(fullReservation) : null;

            OldStartDate = req.OldStartDate;
            OldEndDate = req.OldEndDate;
            NewStartDate = req.NewStartDate;
            NewEndDate = req.NewEndDate;
            Status = req.Status;
            OwnerComment = req.OwnerComment;
        }

        public ReservationChangeRequest ToReservationChangeRequest()
        {
            return new ReservationChangeRequest
            {
                Id = Id,
                Reservation = Reservation?.ToAccommodationReservation(),
                OldStartDate = OldStartDate,
                OldEndDate = OldEndDate,
                NewStartDate = NewStartDate,
                NewEndDate = NewEndDate,
                Status = Status,
                OwnerComment = OwnerComment
            };
        }

        public int Id { get; set; }

        private AccommodationReservationDTO _reservation;
        public AccommodationReservationDTO Reservation
        {
            get => _reservation;
            set { if (_reservation != value) { _reservation = value; OnPropertyChanged(); } }
        }

        private DateOnly _oldStartDate;
        public DateOnly OldStartDate
        {
            get => _oldStartDate;
            set { if (_oldStartDate != value) { _oldStartDate = value; OnPropertyChanged(); } }
        }

        private DateOnly _oldEndDate;
        public DateOnly OldEndDate
        {
            get => _oldEndDate;
            set { if (_oldEndDate != value) { _oldEndDate = value; OnPropertyChanged(); } }
        }

        private DateOnly _newStartDate;
        public DateOnly NewStartDate
        {
            get => _newStartDate;
            set { if (_newStartDate != value) { _newStartDate = value; OnPropertyChanged(); } }
        }

        private DateOnly _newEndDate;
        public DateOnly NewEndDate
        {
            get => _newEndDate;
            set { if (_newEndDate != value) { _newEndDate = value; OnPropertyChanged(); } }
        }

        private RequestStatus _status;
        public RequestStatus Status
        {
            get => _status;
            set { if (_status != value) { _status = value; OnPropertyChanged(); } }
        }

        private string _ownerComment;
        public string OwnerComment
        {
            get => _ownerComment;
            set { if (_ownerComment != value) { _ownerComment = value; OnPropertyChanged(); } }
        }

        private string _availabilityInfo;
        public string AvailabilityInfo
        {
            get => _availabilityInfo;
            set { if (_availabilityInfo != value) { _availabilityInfo = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
