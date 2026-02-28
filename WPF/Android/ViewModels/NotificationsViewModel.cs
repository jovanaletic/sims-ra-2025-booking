using BookingApp.Services.DTO;
using BookingApp.Services;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class NotificationsViewModel : INotifyPropertyChanged
    {
        private readonly NotificationService _notificationService;
        private readonly UserDTO _owner;

        public ObservableCollection<NotificationDTO> Notifications { get; }
        public int NotificationCount => Notifications?.Count ?? 0;

        public ICommand OpenRatingCommand { get; }
        public ICommand OpenForumCommand { get; }
        public ICommand RefreshCommand { get; }

        // Eventovi za otvaranje različitih formi
        public event Action<AccommodationReservationDTO> OpenRatingForm;
        public event Action<ForumDTO> OpenForumDetails;

        public NotificationsViewModel(UserDTO owner)
        {
            _owner = owner;

            // Kreiranje servisa
            var reservationRepo = new AccommodationReservationRepository();
            var ratingRepo = new GuestRatingRepository(reservationRepo);
            var guestRatingService = new GuestRatingService(ratingRepo);
            var forumService = new ForumService();
            var accommodationService = new AccommodationService(new AccommodationRepository());

            _notificationService = new NotificationService(guestRatingService, forumService, accommodationService);

            Notifications = new ObservableCollection<NotificationDTO>();

            OpenRatingCommand = new RelayCommand<AccommodationReservationDTO>(OpenRating);
            OpenForumCommand = new RelayCommand<ForumDTO>(OpenForum);
            RefreshCommand = new RelayCommand<object>(_ => LoadNotifications());

            LoadNotifications();
        }

        private void LoadNotifications()
        {
            Notifications.Clear();
            var notifications = _notificationService.GetNotificationsForOwner(_owner);

            foreach (var notification in notifications)
            {
                Notifications.Add(notification);
            }

            OnPropertyChanged(nameof(NotificationCount));
        }

        private void OpenRating(AccommodationReservationDTO reservation)
        {
            if (reservation != null)
            {
                OpenRatingForm?.Invoke(reservation);
            }
        }

        private void OpenForum(ForumDTO forum)
        {
            if (forum != null)
            {
                OpenForumDetails?.Invoke(forum);
            }
        }

        public void RefreshNotifications()
        {
            LoadNotifications();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}