using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows;
using BookingApp.WPF.Utils;

namespace BookingApp.WPF.Android.Views
{
    public partial class OwnerAccommodationOverviewPage : Page
    {
        private readonly OwnerAccommodationOverviewViewModel _viewModel;

        public OwnerAccommodationOverviewPage(UserDTO owner)
        {
            InitializeComponent();
            _viewModel = new OwnerAccommodationOverviewViewModel(owner);
            DataContext = _viewModel;
            _viewModel.RequestShowAccommodationDetails += OnRequestShowAccommodationDetails;
            _viewModel.RequestLogout += OnRequestLogout;

            // Pretplati se na promene tooltip stanja
            TooltipManager.TooltipsEnabledChanged += OnTooltipsEnabledChanged;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Ažuriraj tooltipove kada se stranica učita
            TooltipManager.UpdateAllTooltips(this);
        }

        private void OnTooltipsEnabledChanged(bool enabled)
        {
            // Ažuriraj sve tooltipove kada se stanje promeni
            TooltipManager.UpdateAllTooltips(this);
        }

        private void OnRequestShowAccommodationDetails(AccommodationDTO accommodation, UserDTO owner)
        {
            var detailsPage = new AccommodationDetailsOverviewPage(accommodation, owner);
            NavigationService.Navigate(detailsPage);
        }

        private void OnRequestLogout()
        {
            // Otvori SignInForm i zatvori trenutni prozor/navigiraj
            var signInWindow = new SignInForm();
            signInWindow.Show();
            // Zatvori glavni prozor (ako je potrebno)
            Window.GetWindow(this)?.Close();
        }

        private void Border_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Prazno jer se koristi Command binding
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.RequestShowAccommodationDetails -= OnRequestShowAccommodationDetails;
                _viewModel.RequestLogout -= OnRequestLogout;
            }

            // Otkaži pretplatu na tooltip event-ove
            TooltipManager.TooltipsEnabledChanged -= OnTooltipsEnabledChanged;
        }
    }
}