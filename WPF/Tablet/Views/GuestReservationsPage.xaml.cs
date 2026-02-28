using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class GuestReservationsPage : Page
    {
        private readonly GuestReservationsViewModel _viewModel;

        public GuestReservationsPage(UserDTO guest)
        {
            InitializeComponent();
            _viewModel = new GuestReservationsViewModel(guest);
            DataContext = _viewModel;
            _viewModel.RequestOpenRatingDialog += OpenRatingDialog;
            _viewModel.RequestOpenMoveDialog += OpenMoveDialog;
            _viewModel.RequestOpenCancelDialog += OpenCancelDialog;
        }

        private void OpenRatingDialog(AccommodationReservationDTO reservation)
        {
            NavigationService?.Navigate(new AccommodationRatingFormPage(reservation));
        }

        private void OpenMoveDialog(AccommodationReservationDTO reservation)
        {
            NavigationService?.Navigate(new SendChangeRequestPage(reservation, _viewModel));
        }

        private void OpenCancelDialog(AccommodationReservationDTO reservation)
        {
            var cancelPage = new CancelReservationPage(reservation);
            var cancelViewModel = (CancelReservationViewModel)cancelPage.DataContext;
            cancelViewModel.CancellationCompleted += (cancelled) =>
            {
                if (cancelled)
                {
                    _viewModel.RefreshReservations();
                }
            };
            NavigationService?.Navigate(cancelPage);
        }

        private void DialogOverlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Zatvaranje dialoga kada se klikne na overlay
            if (e.Source == sender)
            {
                _viewModel.IsRatingDialogVisible = false;
            }
        }

        private void ReportDialogOverlay_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Zatvaranje PDF dialog-a kada se klikne na overlay
            if (e.Source == sender)
            {
                _viewModel.IsReportDialogVisible = false;
            }
        }
    }
}