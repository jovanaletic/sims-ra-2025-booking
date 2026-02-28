using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.Domain.IRepositories;
using BookingApp.Services;
using BookingApp.WPF.Utils.Commands;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;

namespace BookingApp.WPF.Android.ViewModels
{
    public class OwnerAccommodationOverviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<AccommodationDTO> Accommodations { get; set; }

        private readonly AccommodationService _accommodationService;
        private readonly GuestRatingService _guestRatingService;
        private readonly UserDTO _loggedInOwner;

        // Logout Dialog properties
        private bool _isLogoutDialogVisible;
        private string _logoutMessage;

        public bool IsLogoutDialogVisible
        {
            get => _isLogoutDialogVisible;
            set
            {
                _isLogoutDialogVisible = value;
                OnPropertyChanged();
            }
        }

        public string LogoutMessage
        {
            get => _logoutMessage;
            set
            {
                _logoutMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand AddAccommodationCommand { get; }
        public ICommand FinishedReservationsCommand { get; }
        public ICommand ShowGuestReviewsCommand { get; }
        public ICommand ChangeRequestsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ShowAccommodationDetailsCommand { get; }

        // Novi logout komande
        public ICommand ConfirmLogoutCommand { get; }
        public ICommand CancelLogoutCommand { get; }

        // Event-i kojima obaveštavamo View da treba da otvori određene prozore
        public event Action<UserDTO> RequestOpenAccommodationForm;
        public event Action<UserDTO> RequestOpenGuestRatingSelection;
        public event Action<UserDTO> RequestOpenGuestReviews;
        public event Action<UserDTO> RequestOpenOwnerRequests;
        public event Action<AccommodationDTO, UserDTO> RequestShowAccommodationDetails;

        // Novi event za logout
        public event Action RequestLogout;

        public OwnerAccommodationOverviewViewModel(UserDTO owner)
        {
            _loggedInOwner = owner;

            IAccommodationRepository accommodationRepo = new AccommodationRepository();
            _accommodationService = new AccommodationService(accommodationRepo);

            var reservationRepo = new AccommodationReservationRepository();
            var guestRatingRepo = new GuestRatingRepository(reservationRepo);
            _guestRatingService = new GuestRatingService(guestRatingRepo);

            NextImageCommand = new RelayCommand<AccommodationDTO>(NextImage);
            PreviousImageCommand = new RelayCommand<AccommodationDTO>(PreviousImage);
            AddAccommodationCommand = new RelayCommand<object>(_ => AddAccommodation());
            FinishedReservationsCommand = new RelayCommand<object>(_ => FinishedReservations());
            ShowGuestReviewsCommand = new RelayCommand<object>(_ => ShowGuestReviews());
            ChangeRequestsCommand = new RelayCommand<object>(_ => ChangeRequests());
            LogoutCommand = new RelayCommand<object>(_ => ShowLogoutDialog());
            ShowAccommodationDetailsCommand = new RelayCommand<AccommodationDTO>(ShowAccommodationDetails);

            // Novi logout komande
            ConfirmLogoutCommand = new RelayCommand<object>(_ => ConfirmLogout());
            CancelLogoutCommand = new RelayCommand<object>(_ => CancelLogout());

            LoadAccommodations();
        }

        public void LoadAccommodations()
        {
            var allAccommodations = _accommodationService.GetAccommodationsByOwner(_loggedInOwner);

            foreach (var acc in allAccommodations)
            {
                if (acc.Images == null)
                    acc.Images = new List<ImageDTO>();
                acc.CurrentImageIndex = 0;
            }

            Accommodations = new ObservableCollection<AccommodationDTO>(allAccommodations);
            OnPropertyChanged(nameof(Accommodations));
        }

        private void NextImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
                acc.CurrentImageIndex = (acc.CurrentImageIndex + 1) % acc.Images.Count;
        }

        private void PreviousImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
                acc.CurrentImageIndex = (acc.CurrentImageIndex - 1 + acc.Images.Count) % acc.Images.Count;
        }

        private void ShowAccommodationDetails(AccommodationDTO accommodation)
        {
            if (accommodation != null)
            {
                RequestShowAccommodationDetails?.Invoke(accommodation, _loggedInOwner);
            }
        }

        private void AddAccommodation()
        {
            RequestOpenAccommodationForm?.Invoke(_loggedInOwner);
        }

        private void FinishedReservations()
        {
            var pendingDTOs = _guestRatingService.GetPendingRatings(_loggedInOwner);

            if (pendingDTOs.Any())
            {
                string message = RatingHelper.BuildPendingMessage(pendingDTOs);
                System.Windows.MessageBox.Show(message, "Podsetnik za ocenjivanje",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }

            RequestOpenGuestRatingSelection?.Invoke(_loggedInOwner);
        }

        private void ShowGuestReviews()
        {
            RequestOpenGuestReviews?.Invoke(_loggedInOwner);
        }

        private void ChangeRequests()
        {
            RequestOpenOwnerRequests?.Invoke(_loggedInOwner);
        }

        // Nova metoda za prikaz logout dijaloga
        private void ShowLogoutDialog()
        {
            LogoutMessage = $"Poštovani korisniče {_loggedInOwner.Username},\n\nDa li ste sigurni da želite da se odjavite?";
            IsLogoutDialogVisible = true;
        }

        // Nova metoda za potvrdu logout-a
        private void ConfirmLogout()
        {
            IsLogoutDialogVisible = false;
            RequestLogout?.Invoke();
        }

        // Nova metoda za otkazivanje logout-a
        private void CancelLogout()
        {
            IsLogoutDialogVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    internal static class RatingHelper
    {
        public static string BuildPendingMessage(List<AccommodationReservationDTO> pendingReservations)
        {
            var guestNames = pendingReservations
                .Select(r => r.Guest.Username)
                .ToList();

            string joinedNames = string.Join("\n", guestNames);
            return $"Gosti koji su završili rezervaciju i čekaju ocenu:\n{joinedNames}";
        }
    }
}