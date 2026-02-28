using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class GuestNotificationsPage : Page
    {
        public GuestNotificationsPage(UserDTO user)
        {
            InitializeComponent();
            DataContext = new GuestNotificationsViewModel(user);
        }
    }
}