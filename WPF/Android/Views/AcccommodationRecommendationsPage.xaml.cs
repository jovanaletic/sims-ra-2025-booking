using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;

namespace BookingApp.WPF.Android.Views
{
    public partial class AccommodationRecommendationsPage : Page
    {
        private readonly AccommodationRecommendationsViewModel _viewModel;

        public AccommodationRecommendationsPage(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new AccommodationRecommendationsViewModel(user);
            DataContext = _viewModel;

            // Podrži navigaciju na registraciju novog smeštaja sa predloženom lokacijom
            _viewModel.RequestNavigateToRegisterAccommodation += NavigateToRegisterAccommodation;
        }

        private void NavigateToRegisterAccommodation(UserDTO user, LocationDTO suggestedLocation)
        {
            // Navigiraj na formu za registraciju smeštaja sa predloženom lokacijom
            NavigationService?.Navigate(new AccommodationFormPage(user, suggestedLocation));
        }
    }
}