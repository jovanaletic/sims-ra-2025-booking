
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class ForumDetailsPage : Page
    {
        public ForumDetailsPage(UserDTO currentUser, ForumDTO forum)
        {
            InitializeComponent();
            DataContext = new ForumDetailsViewModel(currentUser, forum);
        }
    }
}