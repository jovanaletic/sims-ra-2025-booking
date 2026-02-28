using BookingApp.Services.DTO;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class StatisticsPopupViewModel : INotifyPropertyChanged
    {
        private string _tourName;
        private int _totalTourists;
        private int _under18Count;
        private int _between18And50Count;
        private int _over50Count;

        public string TourName
        {
            get => _tourName;
            set
            {
                _tourName = value;
                OnPropertyChanged();
            }
        }

        public int TotalTourists
        {
            get => _totalTourists;
            set
            {
                _totalTourists = value;
                OnPropertyChanged();
                UpdateBarHeights();
            }
        }

        public int Under18Count
        {
            get => _under18Count;
            set
            {
                _under18Count = value;
                OnPropertyChanged();
                UpdateBarHeights();
            }
        }

        public int Between18And50Count
        {
            get => _between18And50Count;
            set
            {
                _between18And50Count = value;
                OnPropertyChanged();
                UpdateBarHeights();
            }
        }

        public int Over50Count
        {
            get => _over50Count;
            set
            {
                _over50Count = value;
                OnPropertyChanged();
                UpdateBarHeights();
            }
        }

        public double Under18BarHeight { get; private set; }
        public double Between18And50BarHeight { get; private set; }
        public double Over50BarHeight { get; private set; }

        private void UpdateBarHeights()
        {
            if (TotalTourists == 0)
            {
                Under18BarHeight = 0;
                Between18And50BarHeight = 0;
                Over50BarHeight = 0;
            }
            else
            {
                const double maxHeight = 80; 
                int maxCount = System.Math.Max(Under18Count, System.Math.Max(Between18And50Count, Over50Count));

                if (maxCount > 0)
                {
                    Under18BarHeight = (double)Under18Count / maxCount * maxHeight;
                    Between18And50BarHeight = (double)Between18And50Count / maxCount * maxHeight;
                    Over50BarHeight = (double)Over50Count / maxCount * maxHeight;
                }
                else
                {
                    Under18BarHeight = 0;
                    Between18And50BarHeight = 0;
                    Over50BarHeight = 0;
                }
            }

            OnPropertyChanged(nameof(Under18BarHeight));
            OnPropertyChanged(nameof(Between18And50BarHeight));
            OnPropertyChanged(nameof(Over50BarHeight));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}