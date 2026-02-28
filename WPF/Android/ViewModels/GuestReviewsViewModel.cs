using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class GuestReviewsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _owner;

        private readonly AccommodationService _accommodationService;
        private readonly AccommodationRatingService _accommodationRatingService;
        private readonly GuestRatingService _guestRatingService;

        public ObservableCollection<AccommodationDTO> OwnerAccommodations { get; }

        private ObservableCollection<AccommodationRatingDTO> _displayedRatings;
        public ObservableCollection<AccommodationRatingDTO> DisplayedRatings
        {
            get => _displayedRatings;
            set
            {
                _displayedRatings = value;
                OnPropertyChanged();
            }
        }

        private AccommodationDTO _selectedAccommodation;
        public AccommodationDTO SelectedAccommodation
        {
            get => _selectedAccommodation;
            set
            {
                _selectedAccommodation = value;
                OnPropertyChanged();
                LoadRatingsCommand.Execute(value);
            }
        }

        public ICommand LoadRatingsCommand { get; }

        public GuestReviewsViewModel(UserDTO owner)
        {
            _owner = owner;

            _accommodationService = new AccommodationService(new AccommodationRepository());
            _accommodationRatingService = new AccommodationRatingService(
                new AccommodationRatingRepository(new AccommodationReservationRepository()));
            _guestRatingService = new GuestRatingService(
                new GuestRatingRepository(new AccommodationReservationRepository()));

            var accommodations = _accommodationService.GetAccommodationsByOwner(_owner);
            OwnerAccommodations = new ObservableCollection<AccommodationDTO>(accommodations);

            DisplayedRatings = new ObservableCollection<AccommodationRatingDTO>();

            LoadRatingsCommand = new RelayCommand<AccommodationDTO>(LoadRatings);
        }

        private void LoadRatings(AccommodationDTO selectedAccommodation)
        {
            if (selectedAccommodation == null) return;

            var allRatings = _accommodationRatingService.GetRatingsByAccommodation(selectedAccommodation.Id);
            var allGuestRatings = _guestRatingService.GetAllGuestRatings();

            var visibleRatings = allRatings
                .Where(r => allGuestRatings.Any(gr => gr.Reservation.Id == r.Reservation.Id))
                .ToList();

            DisplayedRatings = new ObservableCollection<AccommodationRatingDTO>(visibleRatings);
        }

       
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
