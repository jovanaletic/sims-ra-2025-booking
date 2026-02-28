using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;

namespace BookingApp.WPF.Android.Views
{
    public partial class MainMobileWindow : Window
    {
        private readonly MainMobileWindowViewModel _viewModel;
        private readonly UserDTO _currentUser;

        public MainMobileWindow(UserDTO user)
        {
            InitializeComponent();
            _currentUser = user;
            _viewModel = new MainMobileWindowViewModel(user);
            DataContext = _viewModel;

            // Postojeći event handleri
            _viewModel.RequestNavigateToRegisterAccommodation += NavigateToRegisterAccommodation;
            _viewModel.RequestNavigateToGuestReviews += NavigateToGuestReviews;
            _viewModel.RequestNavigateToOwnerRequests += NavigateToOwnerRequests;
            _viewModel.RequestNavigateToGuestRatingSelection += NavigateToGuestRatingSelection;
            _viewModel.RequestLogout += Logout;
            _viewModel.RequestNavigateToAccommodationRecommendations += NavigateToAccommodationRecommendations;

            // NOVI event handler za forume
            _viewModel.RequestNavigateToForums += NavigateToForums;

            // NOVI event handler za obaveštenja
            _viewModel.RequestNavigateToNotifications += NavigateToNotifications;

            // Event handler za animaciju menija
            _viewModel.RequestMenuAnimation += AnimateMenu;

            // Footer komande su već vezane na ViewModel preko Binding-a
            _viewModel.RequestNavigateBack += () =>
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
            };

            _viewModel.RequestNavigateHome += userDTO =>
            {
                MainFrame.Navigate(new OwnerAccommodationOverviewPage(userDTO));
                _viewModel.RefreshNotificationCount(); // Refresh kada se vrati na home
            };

            // AŽURIRAN event handler za Help
            _viewModel.RequestNavigateHelp += () =>
            {
                MainFrame.Navigate(new HelpPage(_currentUser));
            };

            // NOVI event handler za Wizard - navigacija na WizardPage
            _viewModel.RequestNavigateToWizard += () =>
            {
                MainFrame.Navigate(new WizardPage(_currentUser));
            };

            _viewModel.RequestNavigateToTooltip += () =>
            {
                // Navigacija ili logika za Tooltip
                //MainFrame.Navigate(new TooltipPage(_currentUser));
            };

            // AUTOMATSKI pokreni wizard svaki put kada se korisnik prijavi (osim ako nije onemogućio)
            System.Diagnostics.Debug.WriteLine("CHECKING WIZARD NOW...");
            bool shouldShow = WizardPage.ShouldShowWizard();
            System.Diagnostics.Debug.WriteLine($"ShouldShowWizard returned: {shouldShow}");

            if (shouldShow)
            {
                System.Diagnostics.Debug.WriteLine("STARTING WIZARD!");
                MainFrame.Navigate(new WizardPage(_currentUser));
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("SKIPPING WIZARD, going to home");
                MainFrame.Navigate(new OwnerAccommodationOverviewPage(_currentUser));
            }
        }

        private void NavigateToRegisterAccommodation(UserDTO user)
        {
            MainFrame.Navigate(new AccommodationFormPage(user));
        }

        private void NavigateToGuestReviews(UserDTO user)
        {
            MainFrame.Navigate(new GuestReviewsPage(user));
        }

        private void NavigateToOwnerRequests(UserDTO user)
        {
            MainFrame.Navigate(new OwnerRequestsPage(user));
        }

        private void NavigateToGuestRatingSelection(UserDTO user)
        {
            MainFrame.Navigate(new GuestRatingSelectionPage(user));
        }

        private void NavigateToAccommodationRecommendations(UserDTO user)
        {
            MainFrame.Navigate(new AccommodationRecommendationsPage(user));
        }

        private void NavigateToForums(UserDTO user)
        {
            MainFrame.Navigate(new OwnerForumsPage(user));
        }

        // NOVA metoda za navigaciju na obaveštenja
        private void NavigateToNotifications(UserDTO user)
        {
            MainFrame.Navigate(new NotificationsPage(user));
        }

        private void Logout()
        {
            new SignInForm().Show();
            Close();
        }

        private void AnimateMenu(bool isExpanded)
        {
            var menuGrid = ((Grid)MenuOverlay.Children[0]);
            var transform = (TranslateTransform)menuGrid.RenderTransform;

            var animation = new DoubleAnimation
            {
                To = isExpanded ? 0 : -200,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            transform.BeginAnimation(TranslateTransform.XProperty, animation);
        }

        private void MenuOverlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Zatvori menu ako je korisnik kliknuo van njega
            if (e.Source == MenuOverlay)
            {
                _viewModel.IsMenuVisible = false;
            }
        }
    }
}