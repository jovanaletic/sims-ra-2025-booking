using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class CancelReservationPage : Page
    {
        private readonly CancelReservationViewModel _viewModel;

        public CancelReservationPage(AccommodationReservationDTO reservation)
        {
            InitializeComponent();
            _viewModel = new CancelReservationViewModel(reservation);
            DataContext = _viewModel;

            _viewModel.CancellationCompleted += (cancelled) =>
            {
                if (cancelled && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
            };
        }
    }
}