using System;
using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;

namespace BookingApp.WPF.Tablet.Views
{
    /// <summary>
    /// Interaction logic for AccommodationReservationFormPage.xaml
    /// </summary>
    public partial class AccommodationReservationFormPage : Page
    {
        public AccommodationReservationFormPage(AccommodationDTO accommodationDto, UserDTO guest)
        {
            InitializeComponent();

            // Kreiranje ViewModel-a sa potrebnim parametrima
            var viewModel = new AccommodationReservationFormViewModel(accommodationDto, guest);

            // Povezivanje event-a za zatvaranje stranice
            viewModel.RequestClose += () =>
            {
                // Vraćanje na prethodnu stranicu ako je moguće
                if (NavigationService?.CanGoBack == true)
                {
                    NavigationService.GoBack();
                }
            };

            // Postavljanje DataContext-a
            DataContext = viewModel;
        }

        // Konstruktor za "bilo gde/bilo kada" rezervacije sa predefinisanim datumima
        public AccommodationReservationFormPage(AccommodationDTO accommodation, UserDTO user, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            var viewModel = new AccommodationReservationFormViewModel(accommodation, user);

            // Postavljanje predefinisanih datuma preko ReservationDTO
            viewModel.ReservationDTO.StartDate = startDate;
            viewModel.ReservationDTO.EndDate = endDate;

            // Povezivanje event-a za zatvaranje stranice
            viewModel.RequestClose += () =>
            {
                // Vraćanje na prethodnu stranicu ako je moguće
                if (NavigationService?.CanGoBack == true)
                {
                    NavigationService.GoBack();
                }
            };

            DataContext = viewModel;
        }
    }
}