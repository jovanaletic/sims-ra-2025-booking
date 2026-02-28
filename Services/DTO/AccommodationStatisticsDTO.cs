using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class AccommodationStatisticsDTO : INotifyPropertyChanged
    {
        public AccommodationStatisticsDTO() { }

        public AccommodationStatisticsDTO(int period, string periodName, int reservations, int cancellations, int changes, double occupancyRate)
        {
            Period = period;
            PeriodName = periodName;
            ReservationsCount = reservations;
            CancellationsCount = cancellations;
            ChangesCount = changes;
            OccupancyRate = occupancyRate;
        }

        private int _period;
        public int Period
        {
            get => _period;
            set { if (_period != value) { _period = value; OnPropertyChanged(); } }
        }

        private string _periodName;
        public string PeriodName
        {
            get => _periodName;
            set { if (_periodName != value) { _periodName = value; OnPropertyChanged(); } }
        }

        private int _reservationsCount;
        public int ReservationsCount
        {
            get => _reservationsCount;
            set { if (_reservationsCount != value) { _reservationsCount = value; OnPropertyChanged(); } }
        }

        private int _cancellationsCount;
        public int CancellationsCount
        {
            get => _cancellationsCount;
            set { if (_cancellationsCount != value) { _cancellationsCount = value; OnPropertyChanged(); } }
        }

        private int _changesCount;
        public int ChangesCount
        {
            get => _changesCount;
            set { if (_changesCount != value) { _changesCount = value; OnPropertyChanged(); } }
        }

        private double _occupancyRate;
        public double OccupancyRate
        {
            get => _occupancyRate;
            set { if (_occupancyRate != value) { _occupancyRate = value; OnPropertyChanged(); } }
        }

        public string OccupancyRateFormatted => $"{OccupancyRate:F1}%";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}