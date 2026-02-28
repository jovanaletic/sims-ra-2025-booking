using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class GuestRatingFormPage : Page
    {
        private readonly GuestRatingFormViewModel _viewModel;

        public GuestRatingFormPage(AccommodationReservationDTO reservationDTO)
        {
            InitializeComponent();
            _viewModel = new GuestRatingFormViewModel(reservationDTO);
            DataContext = _viewModel;
        }

        public GuestRatingFormViewModel ViewModel => _viewModel;
    }
}
