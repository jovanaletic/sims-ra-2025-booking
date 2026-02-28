using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class GuestSelfReviewsPage : Page
    {
        public GuestSelfReviewsPage(UserDTO guest)
        {
            InitializeComponent();
            DataContext = new GuestSelfReviewsViewModel(guest);
        }
    }
}
