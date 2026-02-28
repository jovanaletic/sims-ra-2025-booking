using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class TourReservationDTO : INotifyPropertyChanged
    {
        public TourReservationDTO()
        {
            TourGuestIds = new List<int>();
        }

        public TourReservationDTO(TourReservation res)
        {
            Id = res.Id;
            TourId = res.TourId;
            TouristId = res.TouristId;
            NumberOfGuests = res.NumberOfGuests;
            TourGuestIds = res.TourGuestIds != null ? new List<int>(res.TourGuestIds) : new List<int>();
        }

        public TourReservation ToTourReservation()
        {
            return new TourReservation
            {
                Id = Id,
                TourId = TourId,
                TouristId = TouristId,
                NumberOfGuests = NumberOfGuests,
                TourGuestIds = TourGuestIds != null ? new List<int>(TourGuestIds) : new List<int>()
            };
        }

        public int Id { get; set; }

        private int _tourId;
        public int TourId
        {
            get => _tourId;
            set { if (_tourId != value) { _tourId = value; OnPropertyChanged(); } }
        }

        private int _touristId;
        public int TouristId
        {
            get => _touristId;
            set { if (_touristId != value) { _touristId = value; OnPropertyChanged(); } }
        }

        private int _numberOfGuests;
        public int NumberOfGuests
        {
            get => _numberOfGuests;
            set { if (_numberOfGuests != value) { _numberOfGuests = value; OnPropertyChanged(); } }
        }

        private List<int> _tourGuestIds;
        public List<int> TourGuestIds
        {
            get => _tourGuestIds;
            set { if (_tourGuestIds != value) { _tourGuestIds = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
