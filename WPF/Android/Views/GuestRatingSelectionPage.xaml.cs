using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class GuestRatingSelectionPage : Page
    {
        private readonly GuestRatingSelectionViewModel _viewModel;

        public GuestRatingSelectionPage(UserDTO owner)
        {
            InitializeComponent();
            _viewModel = new GuestRatingSelectionViewModel(owner);
            DataContext = _viewModel;
            _viewModel.ReservationOpened += OnReservationOpened;
        }

        private void OnReservationOpened(AccommodationReservationDTO reservation)
        {
            var formPage = new GuestRatingFormPage(reservation);
            if (formPage.ViewModel is GuestRatingFormViewModel vm)
            {
                vm.RatingSaved += OnRatingSaved;
            }

         
            var parentWindow = System.Windows.Window.GetWindow(this) as MainMobileWindow;
            if (parentWindow != null)
            {
                parentWindow.MainFrame.Navigate(formPage);
            }
            else
            {
            
                var currentWindow = System.Windows.Application.Current.MainWindow as MainMobileWindow;
                currentWindow?.MainFrame.Navigate(formPage);
            }
        }

        private void OnRatingSaved(AccommodationReservationDTO reservation)
        {
            _viewModel.Reservations.Remove(reservation);
        }

     
    }
}