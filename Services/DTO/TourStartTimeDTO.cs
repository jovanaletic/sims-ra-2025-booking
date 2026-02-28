using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class TourStartTimeDTO : INotifyPropertyChanged
    {
        public TourStartTimeDTO() { }

        public TourStartTimeDTO(TourStartTime startTime)
        {
            Id = startTime.Id;
            StartTime = startTime.StartTime;
        }

        public TourStartTime ToTourStartTime()
        {
            return new TourStartTime
            {
                Id = Id,
                StartTime = StartTime
            };
        }

        public int Id { get; set; }

        private DateTime _startTime;
        public DateTime StartTime
        {
            get => _startTime;
            set
            {
                if (_startTime != value)
                {
                    _startTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
