using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class NotificationsPage : Page
    {
        private readonly NotificationsViewModel _viewModel;
        private readonly UserDTO _owner;

        public NotificationsPage(UserDTO owner)
        {
            InitializeComponent();
            _owner = owner;
            _viewModel = new NotificationsViewModel(owner);
            DataContext = _viewModel;

            // Pretplati se na eventove
            _viewModel.OpenRatingForm += OnOpenRatingForm;
            _viewModel.OpenForumDetails += OnOpenForumDetails;
        }

        private void OnOpenRatingForm(AccommodationReservationDTO reservation)
        {
            var formPage = new GuestRatingFormPage(reservation);
            if (formPage.ViewModel is GuestRatingFormViewModel vm)
            {
                vm.RatingSaved += OnRatingSaved;
            }

            NavigateToPage(formPage);
        }

        private void OnOpenForumDetails(ForumDTO forum)
        {
            var forumPage = new ForumDetailsPage(_owner, forum);
            NavigateToPage(forumPage);
        }

        private void NavigateToPage(Page page)
        {
            var parentWindow = System.Windows.Window.GetWindow(this) as MainMobileWindow;
            if (parentWindow != null)
            {
                parentWindow.MainFrame.Navigate(page);
            }
            else
            {
                var currentWindow = System.Windows.Application.Current.MainWindow as MainMobileWindow;
                currentWindow?.MainFrame.Navigate(page);
            }
        }

        private void OnRatingSaved(AccommodationReservationDTO reservation)
        {
            // Refresh obaveštenja kada je ocena sačuvana
            _viewModel.RefreshNotifications();
        }
    }
}