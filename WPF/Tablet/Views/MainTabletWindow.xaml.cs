using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using BookingApp.WPF.Tablet.Views;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class MainTabletWindow : Window
    {
        private readonly MainTabletWindowViewModel _viewModel;
        private readonly UserDTO _currentUser;

        public MainTabletWindow(UserDTO user)
        {
            InitializeComponent();
            _currentUser = user;
            _viewModel = new MainTabletWindowViewModel(user);
            DataContext = _viewModel;

            // Registruj event handler-e
            _viewModel.RequestNavigateToAccommodationOverview += NavigateToAccommodationOverview;
            _viewModel.RequestNavigateToMyReservations += NavigateToMyReservations;
            _viewModel.RequestNavigateToGuestReviews += NavigateToGuestReviews;
            _viewModel.RequestNavigateToForums += NavigateToForums;
            _viewModel.RequestNavigateToNotifications += NavigateToNotifications;
            _viewModel.RequestLogout += Logout;
            _viewModel.RequestGoBack += GoBack;
            _viewModel.RequestSidebarAnimation += AnimateSidebar;

            // Startna stranica
            MainFrame.Navigate(new AccommodationOverviewPage(_currentUser));
        }

        private void NavigateToAccommodationOverview(UserDTO user)
            => MainFrame.Navigate(new AccommodationOverviewPage(user));

        private void NavigateToMyReservations(UserDTO user)
            => MainFrame.Navigate(new GuestReservationsPage(user));

        private void NavigateToGuestReviews(UserDTO user)
            => MainFrame.Navigate(new GuestSelfReviewsPage(user));

        private void NavigateToForums(UserDTO user)
        {
            var forumOverviewPage = new ForumOverviewPage(user);
            // Subscribe to navigation events from forum pages
            forumOverviewPage.RequestNavigateToCreateForum += (userDto) =>
            {
                var createForumPage = new CreateForumPage(userDto);
                createForumPage.RequestNavigateToForumOverview += NavigateToForums;
                createForumPage.RequestNavigateToForumDetails += NavigateToForumDetails;
                MainFrame.Navigate(createForumPage);
            };
            forumOverviewPage.RequestNavigateToForumDetails += NavigateToForumDetails;
            MainFrame.Navigate(forumOverviewPage);
        }

        private void NavigateToForumDetails(ForumDTO forum, UserDTO user)
        {
            var forumDetailsPage = new ForumDetailsPage(forum, user);
            MainFrame.Navigate(forumDetailsPage);
        }

        private void NavigateToNotifications(UserDTO user)
            => MainFrame.Navigate(new GuestNotificationsPage(user));

        private void Logout()
        {
            new SignInForm().Show();
            Close();
        }

        private void GoBack()
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void AnimateSidebar(bool isExpanded)
        {
            var sidebar = ((Grid)SidebarOverlay.Children[0]);
            var transform = (TranslateTransform)sidebar.RenderTransform;
            var animation = new DoubleAnimation
            {
                To = isExpanded ? 0 : -220,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            transform.BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void SidebarOverlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Zatvori sidebar ako je korisnik kliknuo van njega
            if (e.Source == SidebarOverlay)
            {
                _viewModel.IsSidebarExpanded = false;
            }
        }
    }
}