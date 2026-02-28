using System.Windows.Controls;
using System.IO;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;

namespace BookingApp.WPF.Android.Views
{
    public partial class WizardPage : Page
    {
        private readonly WizardPageViewModel _viewModel;
        private const string WIZARD_SETTINGS_FILE = "wizard_disabled.txt";

        public WizardPage(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new WizardPageViewModel(user);
            DataContext = _viewModel;

            // Subscribe to events
            _viewModel.RequestCloseWizard += OnRequestCloseWizard;
            _viewModel.RequestNavigateToHome += OnRequestNavigateToHome;
        }

        private void OnRequestCloseWizard(bool dontShowAgain)
        {
            if (dontShowAgain)
            {
                // Save preference to not show wizard again
                SaveWizardPreference(dontShowAgain);
            }

            // Navigate back to home page
            if (NavigationService != null)
            {
                NavigationService.Navigate(new OwnerAccommodationOverviewPage(_viewModel.CurrentUser));
            }
        }

        private void OnRequestNavigateToHome()
        {
            // Navigate to home page
            if (NavigationService != null)
            {
                NavigationService.Navigate(new OwnerAccommodationOverviewPage(_viewModel.CurrentUser));
            }
        }

        private void SaveWizardPreference(bool dontShowAgain)
        {
            try
            {
                if (dontShowAgain)
                {
                    File.WriteAllText(WIZARD_SETTINGS_FILE, "disabled");
                }
                else
                {
                    if (File.Exists(WIZARD_SETTINGS_FILE))
                    {
                        File.Delete(WIZARD_SETTINGS_FILE);
                    }
                }
            }
            catch
            {
                // Handle any errors silently
            }
        }

        public static bool ShouldShowWizard()
        {
            try
            {
                // Ako fajl postoji, wizard je onemogućen
                bool isDisabled = File.Exists(WIZARD_SETTINGS_FILE);

                System.Diagnostics.Debug.WriteLine($"Wizard check: file exists = {isDisabled}, should show = {!isDisabled}");

                return !isDisabled;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error checking wizard file, showing wizard by default");
                return true; // Default to showing wizard if there's any error
            }
        }
    }
}
