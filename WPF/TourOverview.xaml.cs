using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace BookingApp.WPF
{
    public partial class TourOverview : Window, INotifyPropertyChanged
    {
        public ObservableCollection<Tour> Tours { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly LocationRepository _locationRepository;
        private readonly ImageRepository _imageRepository;

        private readonly User LoggedInUser;

        public TourOverview(User user)
        {
            InitializeComponent();
            DataContext = this;

            LoggedInUser = user;
            _tourRepository = new TourRepository();
            _locationRepository = new LocationRepository();
            _imageRepository = new ImageRepository();

            LoadTours();
        }

        private void LoadTours()
        {
            var allTours = _tourRepository.GetAll();
            var allLocations = _locationRepository.GetAll();
            var allImages = _imageRepository.GetAll();

            foreach (var tour in allTours)
            {
                tour.Location = allLocations.FirstOrDefault(l => l.Id == tour.Location.Id);

                tour.Images = tour.Images.Select(img =>
                    allImages.FirstOrDefault(x => x.Id == img.Id)).Where(i => i != null).ToList();
            }

            Tours = new ObservableCollection<Tour>(allTours);
            TourListView.ItemsSource = Tours;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var filteredTours = _tourRepository.GetAll();
            var allLocations = _locationRepository.GetAll();

            string city = CityBox.Text.Trim().ToLower();
            string country = CountryBox.Text.Trim().ToLower();
            string language = LanguageBox.Text.Trim().ToLower();
            string numberOfPeople = NumberOfPeopleBox.Text.Trim();
            string durationHours = DurationBox.Text.Trim();

            // Učitavanje povezane lokacije
            foreach (var tour in filteredTours)
            {
                tour.Location = allLocations.FirstOrDefault(l => l.Id == tour.Location.Id);
            }

            if (!string.IsNullOrEmpty(city))
                filteredTours = filteredTours.Where(t => t.Location.City.ToLower().Contains(city)).ToList();

            if (!string.IsNullOrEmpty(country))
                filteredTours = filteredTours.Where(t => t.Location.Country.ToLower().Contains(country)).ToList();

            if (!string.IsNullOrEmpty(language))
                filteredTours = filteredTours.Where(t => t.Language.ToLower().Contains(language)).ToList();

            if (int.TryParse(numberOfPeople, out int maxPeople))
                filteredTours = filteredTours.Where(t => maxPeople <= t.MaxTourists).ToList();

            if (double.TryParse(durationHours, out double duration))
                filteredTours = filteredTours.Where(t => Math.Abs(t.DurationHours - duration) < 0.01).ToList();

            var allImages = _imageRepository.GetAll();

            // Ponovno povezivanje sa povezanim podacima
            foreach (var tour in filteredTours)
            {
                tour.Images = tour.Images.Select(img => allImages.FirstOrDefault(i => i.Id == img.Id)).Where(i => i != null).ToList();
            }

            Tours = new ObservableCollection<Tour>(filteredTours);
            TourListView.ItemsSource = Tours;
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            CityBox.Text = "";
            CountryBox.Text = "";
            LanguageBox.Text = "";
            NumberOfPeopleBox.Text = "";
            DurationBox.Text = "";

            LoadTours();
        }

        private void TourListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TourListView.SelectedItem is Tour selectedTour)
            {
                var tourInfoWindow = new TourInfo(selectedTour, LoggedInUser);
                tourInfoWindow.ShowDialog();
                this.Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

