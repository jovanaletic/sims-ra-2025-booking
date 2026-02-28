using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class GuestRatingSelectionViewModel : INotifyPropertyChanged
    {
        private readonly GuestRatingService _guestRatingService;
        private readonly UserDTO _owner;

        public ObservableCollection<AccommodationReservationDTO> Reservations { get; }

        private AccommodationReservationDTO _selectedReservation;
        public AccommodationReservationDTO SelectedReservation
        {
            get => _selectedReservation;
            set
            {
                if (_selectedReservation != value)
                {
                    _selectedReservation = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand OpenReservationCommand { get; }

        // Event za otvaranje forme
        public event Action<AccommodationReservationDTO> ReservationOpened;

        public GuestRatingSelectionViewModel(UserDTO owner)
        {
            _owner = owner;
            var reservationRepo = new AccommodationReservationRepository();
            var ratingRepo = new GuestRatingRepository(reservationRepo);
            _guestRatingService = new GuestRatingService(ratingRepo);

            var relevantReservations = _guestRatingService.GetPendingRatings(_owner);
            Reservations = new ObservableCollection<AccommodationReservationDTO>(relevantReservations);

            OpenReservationCommand = new RelayCommand<AccommodationReservationDTO>(OpenReservation);
        }

        private void OpenReservation(AccommodationReservationDTO reservation)
        {
            if (reservation != null)
            {
                ReservationOpened?.Invoke(reservation);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}