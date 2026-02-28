using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourDetailsViewModel : INotifyPropertyChanged
    {
        public event Action RequestClose;
        public TourDTO Tour { get; }
        public ICommand CloseCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand SelectThumbnailCommand { get; }

        private int _currentIndex = 0;
        private BitmapImage _currentImage;
        public BitmapImage CurrentImage
        {
            get => _currentImage;
            set { _currentImage = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ImageDTO> Images { get; }

        public string Name => Tour.Name;
        public string Description => Tour.Description;
        public LocationDTO Location => Tour.Location;
        public string Language => Tour.Language;
        public int MaxTourists => Tour.MaxTourists;
        public double DurationHours => Tour.DurationHours;
        public UserDTO Guide => Tour.Guide;
        public string KeyPointsText => Tour.KeyPoints != null ? string.Join(", ", Tour.KeyPoints.Select(k => k.Name)) : "";
        public string StartTimesText => Tour.StartTimes != null ? string.Join(", ", Tour.StartTimes.Select(st => st.StartTime.ToString("dd.MM.yyyy HH:mm"))) : "";

        public TourDetailsViewModel(TourDTO tour)
        {
            Tour = tour ?? throw new ArgumentNullException(nameof(tour));
            Images = new ObservableCollection<ImageDTO>(tour.Images ?? new System.Collections.Generic.List<ImageDTO>());

            CloseCommand = new RelayCommand<object>(_ => RequestClose?.Invoke());
            PreviousImageCommand = new RelayCommand<object>(_ => PreviousImage());
            NextImageCommand = new RelayCommand<object>(_ => NextImage());
            SelectThumbnailCommand = new RelayCommand<object>(param =>
            {
                if (param is ImageDTO img)
                {
                    _currentIndex = Images.IndexOf(img);
                    ShowCurrentImage();
                }
            });

            ShowCurrentImage();
        }

        private void ShowCurrentImage()
        {
            if (Images == null || Images.Count == 0)
            {
                CurrentImage = null;
                return;
            }

            if (_currentIndex < 0) _currentIndex = 0;
            if (_currentIndex >= Images.Count) _currentIndex = Images.Count - 1;

            var uri = Images[_currentIndex].PackUri;
            if (!string.IsNullOrEmpty(uri))
                CurrentImage = new BitmapImage(new Uri(uri));
        }

        private void PreviousImage()
        {
            if (Images == null || Images.Count == 0) return;

            _currentIndex--;
            if (_currentIndex < 0) _currentIndex = Images.Count - 1;
            ShowCurrentImage();
        }

        private void NextImage()
        {
            if (Images == null || Images.Count == 0) return;

            _currentIndex++;
            if (_currentIndex >= Images.Count) _currentIndex = 0;
            ShowCurrentImage();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}