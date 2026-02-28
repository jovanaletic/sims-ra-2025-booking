// OwnerForumsPage.xaml.cs
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class OwnerForumsPage : Page
    {
        public OwnerForumsPage(UserDTO currentUser)
        {
            InitializeComponent();
            var viewModel = new OwnerForumsViewModel(currentUser);
            DataContext = viewModel;

            viewModel.RequestNavigateToForum += (forum) =>
            {
                NavigationService.Navigate(new ForumDetailsPage(currentUser, forum));
            };
        }
    }
}