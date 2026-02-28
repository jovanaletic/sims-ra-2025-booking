using BookingApp.Services;
using BookingApp.Services.DTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class GuestNotificationsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private ObservableCollection<GuestNotificationDTO> _notifications;

        public ObservableCollection<GuestNotificationDTO> Notifications
        {
            get => _notifications;
            set
            {
                _notifications = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoNotificationsVisibility));
                OnPropertyChanged(nameof(NotificationsVisibility));
            }
        }

        public Visibility NoNotificationsVisibility =>
            (Notifications == null || Notifications.Count == 0) ? Visibility.Visible : Visibility.Collapsed;

        public Visibility NotificationsVisibility =>
            (Notifications != null && Notifications.Count > 0) ? Visibility.Visible : Visibility.Collapsed;

        public GuestNotificationsViewModel(UserDTO user)
        {
            _currentUser = user;
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            var notifications = GuestNotificationService.GetNotificationsForGuest(_currentUser.Id);
            Notifications = new ObservableCollection<GuestNotificationDTO>(notifications);

            // Označi kao pročitana ALI ih ne uklanjaj - samo im ukloni "NOVO" oznaku
            foreach (var notification in notifications.Where(n => !n.IsRead))
            {
                GuestNotificationService.MarkAsRead(notification.Id);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}