using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class AvailableTimeSlotDTO : INotifyPropertyChanged
    {
        public AvailableTimeSlotDTO() { }

        public AvailableTimeSlotDTO(DateTime date, int tourPartId)
        {
            Date = date;
            TourPartId = tourPartId;
        }

        private DateTime _date;
        public DateTime Date
        {
            get => _date;
            set { if (_date != value) { _date = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateDisplay)); } }
        }

        private int _tourPartId;
        public int TourPartId
        {
            get => _tourPartId;
            set { if (_tourPartId != value) { _tourPartId = value; OnPropertyChanged(); } }
        }

        public string DateDisplay => Date.ToString("dddd, dd.MM.yyyy");

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}