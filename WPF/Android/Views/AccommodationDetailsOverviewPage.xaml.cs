using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using BookingApp.WPF.Android.Views;
using System.Windows;

namespace BookingApp.WPF.Android.Views
{
    public partial class AccommodationDetailsOverviewPage : Page
    {
        private readonly AccommodationDetailsOverviewViewModel _viewModel;

        public AccommodationDetailsOverviewPage(AccommodationDTO accommodation, UserDTO owner)
        {
            InitializeComponent();

            _viewModel = new AccommodationDetailsOverviewViewModel(accommodation, owner);
            _viewModel.RequestViewStatistics += OnViewStatisticsRequested;

            DataContext = _viewModel;
        }

        private void OnViewStatisticsRequested(AccommodationDTO accommodation)
        {
            // Navigacija na stranicu sa statistikama
            var statisticsPage = new AccommodationStatisticsPage(accommodation);
            NavigationService.Navigate(statisticsPage);
        }
    }
}