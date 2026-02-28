using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class ForumDetailsPage : Page
    {
        private readonly ForumDetailsViewModel _viewModel;

        public ForumDetailsPage(ForumDTO forum, UserDTO user)
        {
            InitializeComponent();
            _viewModel = new ForumDetailsViewModel(forum, user);
            DataContext = _viewModel;
        }
    }
}