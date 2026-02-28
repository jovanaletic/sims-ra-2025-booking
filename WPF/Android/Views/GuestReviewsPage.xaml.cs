using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class GuestReviewsPage : Page
    {
        public GuestReviewsPage(UserDTO owner)
        {
            InitializeComponent();
            DataContext = new GuestReviewsViewModel(owner);
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
