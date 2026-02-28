using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class ForumOverviewPage : Page
    {
        private readonly ForumOverviewViewModel _viewModel;

        public ForumOverviewPage(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new ForumOverviewViewModel(user);
            DataContext = _viewModel;

            // Subscribe to navigation events
            _viewModel.RequestNavigateToCreateForum += NavigateToCreateForum;
            _viewModel.RequestNavigateToForumDetails += NavigateToForumDetails;
        }

        public event System.Action<UserDTO> RequestNavigateToCreateForum;
        public event System.Action<ForumDTO, UserDTO> RequestNavigateToForumDetails;

        private void NavigateToCreateForum(UserDTO user)
        {
            RequestNavigateToCreateForum?.Invoke(user);
        }

        private void NavigateToForumDetails(ForumDTO forum, UserDTO user)
        {
            RequestNavigateToForumDetails?.Invoke(forum, user);
        }
    }
}