using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Runtime.CompilerServices;
using BookingApp.Repository;
using BookingApp.Domain.Model;

namespace BookingApp.WPF
{
    public partial class TourReservationForm : Window, INotifyPropertyChanged
    {
        private Tour _selectedTour;
        private readonly TourRepository _tourRepository = new TourRepository();
        private readonly TourReservationRepository _reservationRepository = new TourReservationRepository();
        private readonly TourGuestRepository _guestRepository = new TourGuestRepository();

        public ObservableCollection<TourGuest> Guests { get; set; } = new ObservableCollection<TourGuest>();

        private readonly User LoggedInUser;

        public int CurrentTourists => _reservationRepository.GetCurrentTourists(_selectedTour.Id);
        public int AvailableSpots => _reservationRepository.GetAvailableSpots(_selectedTour.Id, _selectedTour.MaxTourists);

        public TourReservationForm(Tour selectedTour, User user)
        {
            InitializeComponent();
            _selectedTour = selectedTour;
            LoggedInUser = user;
            DataContext = this;
        }

        private void AddGuests_Click(object sender, RoutedEventArgs e)
        {
            Guests.Clear();

            if (int.TryParse(GuestCountTextBox.Text, out int guestCount))
            {
                for (int i = 0; i < guestCount; i++)
                {
                    Guests.Add(new TourGuest
                    {
                        Name = "",
                        Surname = "",
                        Age = 0
                    });
                }
            }
            else
            {
                MessageBox.Show("Unesite ispravan broj gostiju.");
            }
        }

        private void Reserve_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(GuestCountTextBox.Text, out int guestCount) || guestCount <= 0)
            {
                MessageBox.Show("Unesite validan broj gostiju.");
                return;
            }

            if (guestCount > AvailableSpots)
            {
                MessageBox.Show($"Na ovoj turi nema dovoljno mesta (broj slobodnih mesta: {AvailableSpots}).");

                // pronalazak alternativnih tura
                var alternativeTours = _tourRepository.GetAllWithDetails()
                    .Where(t => t.Id != _selectedTour.Id)
                    .Where(t => t.Location.City == _selectedTour.Location.City
                             && t.Location.Country == _selectedTour.Location.Country)
                    .ToList();

                var availableAlternatives = new List<Tour>();
                foreach (var tour in alternativeTours)
                {
                    int freeSpots = _reservationRepository.GetAvailableSpots(tour.Id, tour.MaxTourists);
                    if (freeSpots >= guestCount)
                    {
                        availableAlternatives.Add(tour);
                    }
                }

                if (availableAlternatives.Count > 0)
                {
                    var alternativesWindow = new AlternativeTours(availableAlternatives, LoggedInUser);
                    alternativesWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Nema alternativnih tura sa dovoljnim kapacitetom.");
                }
                return;
            }

            // čuvanje gostiju
            var guestIds = new List<int>();
            foreach (var guest in Guests)
            {
                _guestRepository.Save(guest);
                guestIds.Add(guest.Id);
            }

            // kreiranje rezervacije
            var reservation = new TourReservation
            {
                TourId = _selectedTour.Id,
                TouristId = LoggedInUser.Id,
                NumberOfGuests = guestCount,
                TourGuestIds = guestIds
            };

            _reservationRepository.Save(reservation);

            MessageBox.Show("Rezervacija uspešno kreirana!");
            OnPropertyChanged(nameof(AvailableSpots));
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
