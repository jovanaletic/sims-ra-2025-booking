using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class AccommodationOverviewPage : Page
    {
        public AccommodationOverviewPage(UserDTO user)
        {
            InitializeComponent();
            var viewModel = new AccommodationOverviewViewModel(user);
            DataContext = viewModel;

            // Event za standardnu rezervaciju
            viewModel.OpenReservationRequested += (accommodation, guest) =>
            {
                NavigationService?.Navigate(new AccommodationReservationFormPage(accommodation, guest));
            };

            // Event za rezervaciju iz dostupnog termina
            viewModel.OpenReservationFromSlotRequested += (slot, guest) =>
            {
                // Kreiranje rezervacione forme sa predefinisanim datumima
                NavigationService?.Navigate(new AccommodationReservationFormPage(slot.Accommodation, guest, slot.StartDate, slot.EndDate));
            };
        }
    }
}