using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using BookingApp.Repository;
using BookingApp.Domain.IRepositories;

namespace BookingApp.WPF.Android.Views
{
    public partial class AccommodationStatisticsPage : Page
    {
        private readonly AccommodationStatisticsViewModel _viewModel;

        public AccommodationStatisticsPage(AccommodationDTO accommodation)
        {
            InitializeComponent();

            // Dependency injection - kreiramo repozitorijume u View-u i prosleđujemo ViewModelu
            IAccommodationReservationRepository reservationRepo = new AccommodationReservationRepository();
            IReservationChangeRequestRepository changeRequestRepo = new ReservationChangeRequestRepository();

            _viewModel = new AccommodationStatisticsViewModel(accommodation, reservationRepo, changeRequestRepo);
            _viewModel.RequestGoBack += OnGoBackRequested;

            DataContext = _viewModel;
        }

        private void OnGoBackRequested()
        {
            // Navigacija nazad
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}