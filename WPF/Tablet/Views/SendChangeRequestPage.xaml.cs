using System.Windows;
using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class SendChangeRequestPage : Page
    {
        private readonly SendChangeRequestViewModel _viewModel;

        public SendChangeRequestPage(AccommodationReservationDTO reservationDTO,
                                     GuestReservationsViewModel parentVm)
        {
            InitializeComponent();
            _viewModel = new SendChangeRequestViewModel(reservationDTO);
            DataContext = _viewModel;

            _viewModel.RequestSaved += (s, newRequest) =>
            {
                parentVm.AddNewChangeRequest(newRequest);
            };

            // Subscribe to success dialog event
            _viewModel.ShowSuccessDialog += ShowSuccessDialog;
        }

        private void ShowSuccessDialog()
        {
            SuccessDialog.Visibility = Visibility.Visible;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            SuccessDialog.Visibility = Visibility.Collapsed;

            // Navigate back to GuestReservationsPage
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}