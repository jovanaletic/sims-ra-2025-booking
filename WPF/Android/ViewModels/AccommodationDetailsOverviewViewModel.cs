using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class AccommodationDetailsOverviewViewModel : INotifyPropertyChanged
    {
        private AccommodationDTO _accommodation;
        private readonly UserDTO _loggedInOwner;

        public AccommodationDTO Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged();
            }
        }

        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand ViewStatisticsCommand { get; }

        // Eventi za navigaciju
        public event Action RequestGoBack;
        public event Action<AccommodationDTO> RequestEditAccommodation;
        public event Action<AccommodationDTO> RequestViewReservations;
        public event Action<AccommodationDTO> RequestViewStatistics;

        public AccommodationDetailsOverviewViewModel(AccommodationDTO accommodation, UserDTO owner)
        {
            _accommodation = accommodation ?? throw new ArgumentNullException(nameof(accommodation));
            _loggedInOwner = owner ?? throw new ArgumentNullException(nameof(owner));

            // Inicijalizacija komandi
            NextImageCommand = new RelayCommand<object>(_ => NextImage());
            PreviousImageCommand = new RelayCommand<object>(_ => PreviousImage());
            ViewStatisticsCommand = new RelayCommand<object>(_ => OnViewStatisticsRequested());

            // Osiguravamo da accommodation ima slike
            InitializeImages();
        }

        private void InitializeImages()
        {
            if (_accommodation.Images == null)
            {
                _accommodation.Images = new System.Collections.Generic.List<ImageDTO>();
            }
            _accommodation.CurrentImageIndex = 0;
        }

        private void NextImage()
        {
            if (_accommodation?.Images != null && _accommodation.Images.Count > 0)
            {
                _accommodation.CurrentImageIndex = (_accommodation.CurrentImageIndex + 1) % _accommodation.Images.Count;
                OnPropertyChanged(nameof(Accommodation));
            }
        }

        private void PreviousImage()
        {
            if (_accommodation?.Images != null && _accommodation.Images.Count > 0)
            {
                _accommodation.CurrentImageIndex = (_accommodation.CurrentImageIndex - 1 + _accommodation.Images.Count) % _accommodation.Images.Count;
                OnPropertyChanged(nameof(Accommodation));
            }
        }

        private void OnViewStatisticsRequested()
        {
            RequestViewStatistics?.Invoke(_accommodation);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}