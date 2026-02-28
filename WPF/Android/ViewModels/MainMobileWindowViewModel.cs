using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.Services;
using BookingApp.Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;
using BookingApp.WPF.Utils;
using System;

namespace BookingApp.WPF.Android.ViewModels
{
    public class MainMobileWindowViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly NotificationService _notificationService;
        private bool _isMenuVisible;
        private double _menuTransform = -200;

        // Logout Dialog properties
        private bool _isLogoutDialogVisible;
        private string _logoutMessage;

        // Notification properties
        private int _notificationCount;
        private bool _hasNotifications;

        // Property za pristup trenutnom korisniku iz XAML-a
        public UserDTO CurrentUser => _currentUser;

        public bool IsMenuVisible
        {
            get => _isMenuVisible;
            set
            {
                if (_isMenuVisible != value)
                {
                    _isMenuVisible = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(MenuOverlayVisibility));

                    // Pozovi animaciju
                    RequestMenuAnimation?.Invoke(value);
                }
            }
        }

        public Visibility MenuOverlayVisibility => IsMenuVisible ? Visibility.Visible : Visibility.Collapsed;

        public double MenuTransform
        {
            get => _menuTransform;
            set
            {
                if (Math.Abs(_menuTransform - value) > 0.1)
                {
                    _menuTransform = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public int NotificationCount
        {
            get => _notificationCount;
            set
            {
                _notificationCount = value;
                OnPropertyChanged();
                HasNotifications = value > 0;
            }
        }

        public bool HasNotifications
        {
            get => _hasNotifications;
            set
            {
                _hasNotifications = value;
                OnPropertyChanged();
            }
        }

        public MainMobileWindowViewModel(UserDTO user)
        {
            _currentUser = user;

            // Kreiranje svih potrebnih servisa za NotificationService
            var reservationRepo = new AccommodationReservationRepository();
            var ratingRepo = new GuestRatingRepository(reservationRepo);
            var guestRatingService = new GuestRatingService(ratingRepo);
            var forumService = new ForumService();
            var accommodationService = new AccommodationService(new AccommodationRepository());

            // Kreiranje notification service-a sa svim potrebnim servisima
            _notificationService = new NotificationService(guestRatingService, forumService, accommodationService);

            // postojeće komande
            OpenRegisterAccommodationCommand = new RelayCommand<object>(_ => OpenRegisterAccommodation());
            OpenGuestReviewsCommand = new RelayCommand<object>(_ => OpenGuestReviews());
            OpenOwnerRequestsCommand = new RelayCommand<object>(_ => OpenOwnerRequests());
            OpenGuestRatingSelectionCommand = new RelayCommand<object>(_ => OpenGuestRatingSelection());
            LogoutCommand = new RelayCommand<object>(_ => ShowLogoutDialog());

            // nove komande - sa zatvaranjem menija
            ToggleMenuCommand = new RelayCommand<object>(_ => IsMenuVisible = !IsMenuVisible);
            BackCommand = new RelayCommand<object>(_ => { CloseMenu(); RequestNavigateBack?.Invoke(); });
            HomeCommand = new RelayCommand<object>(_ => { CloseMenu(); RequestNavigateHome?.Invoke(_currentUser); });
            HelpCommand = new RelayCommand<object>(_ => { CloseMenu(); RequestNavigateHelp?.Invoke(); });
            WizardCommand = new RelayCommand<object>(_ => { CloseMenu(); RequestNavigateToWizard?.Invoke(); });
            TooltipCommand = new RelayCommand<object>(_ => { CloseMenu(); ToggleTooltips(); });

            // nova komanda za preporuke smeštaja
            OpenAccommodationRecommendationsCommand = new RelayCommand<object>(_ => OpenAccommodationRecommendations());

            // komanda za forume
            OpenForumsCommand = new RelayCommand<object>(_ => OpenForums());

            // komanda za obaveštenja
            OpenNotificationsCommand = new RelayCommand<object>(_ => OpenNotifications());

            // komanda za zatvaranje menija
            CloseMenuCommand = new RelayCommand<object>(_ => CloseMenu());

            // logout komande
            ConfirmLogoutCommand = new RelayCommand<object>(_ => ConfirmLogout());
            CancelLogoutCommand = new RelayCommand<object>(_ => CancelLogout());

            // NOVA komanda - MenuHomeCommand za dugme u meniju
            MenuHomeCommand = new RelayCommand<object>(_ => NavigateToMenuHome());

            // Učitaj broj obaveštenja
            LoadNotificationCount();
        }

        // postojeće komande
        public ICommand OpenRegisterAccommodationCommand { get; }
        public ICommand OpenGuestReviewsCommand { get; }
        public ICommand OpenOwnerRequestsCommand { get; }
        public ICommand OpenGuestRatingSelectionCommand { get; }
        public ICommand LogoutCommand { get; }

        // nove komande
        public ICommand ToggleMenuCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand HomeCommand { get; }
        public ICommand HelpCommand { get; }
        public ICommand WizardCommand { get; }
        public ICommand TooltipCommand { get; }
        public ICommand CloseMenuCommand { get; }

        // komanda za preporuke smeštaja
        public ICommand OpenAccommodationRecommendationsCommand { get; }

        // komande za forume i obaveštenja
        public ICommand OpenForumsCommand { get; }
        public ICommand OpenNotificationsCommand { get; }

        // logout komande
        public ICommand ConfirmLogoutCommand { get; }
        public ICommand CancelLogoutCommand { get; }

        // NOVA komanda - za početnu u meniju
        public ICommand MenuHomeCommand { get; }

        // postojeći eventi
        public event Action<UserDTO> RequestNavigateToRegisterAccommodation;
        public event Action<UserDTO> RequestNavigateToGuestReviews;
        public event Action<UserDTO> RequestNavigateToOwnerRequests;
        public event Action<UserDTO> RequestNavigateToGuestRatingSelection;
        public event Action RequestLogout;

        // novi eventi
        public event Action RequestNavigateBack;
        public event Action<UserDTO> RequestNavigateHome;
        public event Action RequestNavigateHelp;
        public event Action RequestNavigateToWizard;
        public event Action RequestNavigateToTooltip;
        public event Action<bool> RequestMenuAnimation;

        // event za preporuke smeštaja
        public event Action<UserDTO> RequestNavigateToAccommodationRecommendations;

        // eventi za forume i obaveštenja
        public event Action<UserDTO> RequestNavigateToForums;
        public event Action<UserDTO> RequestNavigateToNotifications;

        private void CloseMenu()
            => IsMenuVisible = false;

        private void LoadNotificationCount()
        {
            NotificationCount = _notificationService.GetUnreadNotificationCount(_currentUser);
        }

        public void RefreshNotificationCount()
        {
            LoadNotificationCount();
        }

        private void ToggleTooltips()
        {
            TooltipManager.ToggleTooltips();

            string message = TooltipManager.TooltipsEnabled ?
                "Tooltip pomoć je uključena. Zadržite miš nad elementima da vidite objašnjenja." :
                "Tooltip pomoć je isključena.";

            System.Windows.MessageBox.Show(message, "Tooltip pomoć",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        // NOVA metoda za navigaciju na početnu iz menija
        private void NavigateToMenuHome()
        {
            CloseMenu();
            RequestNavigateHome?.Invoke(_currentUser);
        }

        private void OpenRegisterAccommodation()
        {
            CloseMenu();
            RequestNavigateToRegisterAccommodation?.Invoke(_currentUser);
        }

        private void OpenGuestReviews()
        {
            CloseMenu();
            RequestNavigateToGuestReviews?.Invoke(_currentUser);
        }

        private void OpenOwnerRequests()
        {
            CloseMenu();
            RequestNavigateToOwnerRequests?.Invoke(_currentUser);
        }

        private void OpenGuestRatingSelection()
        {
            CloseMenu();
            RequestNavigateToGuestRatingSelection?.Invoke(_currentUser);
        }

        private void OpenAccommodationRecommendations()
        {
            CloseMenu();
            RequestNavigateToAccommodationRecommendations?.Invoke(_currentUser);
        }

        private void OpenForums()
        {
            CloseMenu();
            RequestNavigateToForums?.Invoke(_currentUser);
        }

        private void OpenNotifications()
        {
            CloseMenu();
            RequestNavigateToNotifications?.Invoke(_currentUser);
        }

        private void ShowLogoutDialog()
        {
            CloseMenu();
            LogoutMessage = $"Poštovani korisniče {_currentUser.Username},\n\nDa li ste sigurni da želite da se odjavite?";
            IsLogoutDialogVisible = true;
        }

        private void ConfirmLogout()
        {
            IsLogoutDialogVisible = false;
            RequestLogout?.Invoke();
        }

        private void CancelLogout()
        {
            IsLogoutDialogVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}