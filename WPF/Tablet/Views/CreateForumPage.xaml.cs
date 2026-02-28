using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class CreateForumPage : Page
    {
        private readonly CreateForumViewModel _viewModel;

        public CreateForumPage(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new CreateForumViewModel(user);
            DataContext = _viewModel;

            // Subscribe to navigation events
            _viewModel.RequestNavigateToForumOverview += NavigateToForumOverview;
            _viewModel.RequestNavigateToForumDetails += NavigateToForumDetails;
        }

        public event System.Action<UserDTO> RequestNavigateToForumOverview;
        public event System.Action<ForumDTO, UserDTO> RequestNavigateToForumDetails;

        private void NavigateToForumOverview(UserDTO user)
        {
            RequestNavigateToForumOverview?.Invoke(user);
        }

        private void NavigateToForumDetails(ForumDTO forum, UserDTO user)
        {
            RequestNavigateToForumDetails?.Invoke(forum, user);
        }
    }
}