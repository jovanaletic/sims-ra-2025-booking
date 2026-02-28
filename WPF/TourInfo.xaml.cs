using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.WPF
{
    public partial class TourInfo : Window, INotifyPropertyChanged
    {
        private readonly LocationRepository _locationRepository;
        private readonly KeyPointRepository _keyPointRepository;
        private readonly ImageRepository _imageRepository;
        private readonly User LoggedInUser;
        private readonly UserRepository _userRepository;


        private Tour _selectedTour;
        public Tour SelectedTour
        {
            get => _selectedTour;
            set
            {
                _selectedTour = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<KeyPoint> KeyPoints { get; set; }
        public ObservableCollection<TourStartTime> StartTimes { get; set; }
        public string MainImageUri { get; set; }

        public TourInfo(Tour tour, User user)
        {
            InitializeComponent();
            DataContext = this;

            LoggedInUser = user;

            _locationRepository = new LocationRepository();
            _keyPointRepository = new KeyPointRepository();
            _imageRepository = new ImageRepository();
            _userRepository = new UserRepository();

            LoadTourData(tour);
        }

        private void LoadTourData(Tour tour)
        {
            // Učitavanje povezanih podataka
            var allLocations = _locationRepository.GetAll();
            var allImages = _imageRepository.GetAll();
            var allKeyPoints = _keyPointRepository.GetAll();
            var allUsers = _userRepository.GetAll();

            // Lokacija
            tour.Location = allLocations.FirstOrDefault(l => l.Id == tour.Location.Id);

            // Slike
            tour.Images = tour.Images
                .Select(i => allImages.FirstOrDefault(x => x.Id == i.Id))
                .Where(i => i != null)
                .ToList();
            MainImageUri = tour.Images.Count > 0 ? tour.Images[0].PackUri : null;

            // Ključne tačke
            var keyPoints = new List<KeyPoint>();
            foreach (var kp in tour.KeyPoints)
            {
                var found = allKeyPoints.FirstOrDefault(x => x.Id == kp.Id);
                if (found != null) keyPoints.Add(found);
            }
            KeyPoints = new ObservableCollection<KeyPoint>(keyPoints);

            // Termini — direktno iz ture
            StartTimes = new ObservableCollection<TourStartTime>(tour.StartTimes);

            // Vodič
            if (tour.Guide != null)
            {
                tour.Guide = allUsers.FirstOrDefault(u => u.Id == tour.Guide.Id);
            }

            SelectedTour = tour;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var overviewWindow = new TourOverview(LoggedInUser);
            overviewWindow.Show();
            this.Close();
        }

        private void ReserveButton_Click(object sender, RoutedEventArgs e)
        {
            var reservationWindow = new TourReservationForm(_selectedTour, LoggedInUser);
            reservationWindow.ShowDialog();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
