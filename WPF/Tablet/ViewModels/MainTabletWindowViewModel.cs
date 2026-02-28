using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class MainTabletWindowViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private bool _isSidebarExpanded;
        private double _sidebarTransform = -220;
        private bool _isLogoutDialogVisible;

        public MainTabletWindowViewModel(UserDTO user)
        {
            _currentUser = user;
            OpenAccommodationOverviewCommand = new RelayCommand<object>(_ => OpenAccommodationOverview());
            OpenMyReservationsCommand = new RelayCommand<object>(_ => OpenMyReservations());
            OpenGuestReviewsCommand = new RelayCommand<object>(_ => OpenGuestReviews());
            OpenForumsCommand = new RelayCommand<object>(_ => OpenForums());
            OpenNotificationsCommand = new RelayCommand<object>(_ => OpenNotifications());
            LogoutCommand = new RelayCommand<object>(_ => ShowLogoutDialog());
            ToggleSidebarCommand = new RelayCommand<object>(_ => ToggleSidebar());
            NavigateBackCommand = new RelayCommand<object>(_ => { CloseSidebar(); RequestGoBack?.Invoke(); });
            NavigateHomeCommand = new RelayCommand<object>(_ => { CloseSidebar(); OpenAccommodationOverview(); });
            CloseSidebarCommand = new RelayCommand<object>(_ => CloseSidebar());
            ConfirmLogoutCommand = new RelayCommand<object>(_ => ConfirmLogout());
            CancelLogoutCommand = new RelayCommand<object>(_ => CancelLogout());
        }

        public ICommand OpenAccommodationOverviewCommand { get; }
        public ICommand OpenMyReservationsCommand { get; }
        public ICommand OpenGuestReviewsCommand { get; }
        public ICommand OpenForumsCommand { get; }
        public ICommand OpenNotificationsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ToggleSidebarCommand { get; }
        public ICommand NavigateBackCommand { get; }
        public ICommand NavigateHomeCommand { get; }
        public ICommand CloseSidebarCommand { get; }
        public ICommand ConfirmLogoutCommand { get; }
        public ICommand CancelLogoutCommand { get; }

        public event Action<UserDTO> RequestNavigateToAccommodationOverview;
        public event Action<UserDTO> RequestNavigateToMyReservations;
        public event Action<UserDTO> RequestNavigateToGuestReviews;
        public event Action<UserDTO> RequestNavigateToForums;
        public event Action<UserDTO> RequestNavigateToNotifications;
        public event Action RequestLogout;
        public event Action RequestGoBack;
        public event Action<bool> RequestSidebarAnimation;

        public bool IsSidebarExpanded
        {
            get => _isSidebarExpanded;
            set
            {
                if (_isSidebarExpanded != value)
                {
                    _isSidebarExpanded = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SidebarOverlayVisibility));

                    RequestSidebarAnimation?.Invoke(value);
                }
            }
        }

        public bool IsLogoutDialogVisible
        {
            get => _isLogoutDialogVisible;
            set
            {
                if (_isLogoutDialogVisible != value)
                {
                    _isLogoutDialogVisible = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(LogoutDialogVisibility));
                }
            }
        }

        public Visibility SidebarOverlayVisibility => IsSidebarExpanded ? Visibility.Visible : Visibility.Collapsed;

        public Visibility LogoutDialogVisibility => IsLogoutDialogVisible ? Visibility.Visible : Visibility.Collapsed;

        public string LogoutMessage => $"Poštovani {_currentUser.Username}, da li ste sigurni da želite odjavu?";

        public double SidebarTransform
        {
            get => _sidebarTransform;
            set
            {
                if (Math.Abs(_sidebarTransform - value) > 0.1)
                {
                    _sidebarTransform = value;
                    OnPropertyChanged();
                }
            }
        }

        public Thickness SidebarMargin => new Thickness(0, 0, 0, 0);

        private void ToggleSidebar()
            => IsSidebarExpanded = !IsSidebarExpanded;

        private void CloseSidebar()
            => IsSidebarExpanded = false;

        private void OpenAccommodationOverview()
        {
            CloseSidebar();
            RequestNavigateToAccommodationOverview?.Invoke(_currentUser);
        }

        private void OpenMyReservations()
        {
            CloseSidebar();
            RequestNavigateToMyReservations?.Invoke(_currentUser);
        }

        private void OpenGuestReviews()
        {
            CloseSidebar();
            RequestNavigateToGuestReviews?.Invoke(_currentUser);
        }

        private void OpenForums()
        {
            CloseSidebar();
            RequestNavigateToForums?.Invoke(_currentUser);
        }

        private void OpenNotifications()
        {
            CloseSidebar();
            RequestNavigateToNotifications?.Invoke(_currentUser);
        }

        private void ShowLogoutDialog()
        {
            CloseSidebar();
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
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}