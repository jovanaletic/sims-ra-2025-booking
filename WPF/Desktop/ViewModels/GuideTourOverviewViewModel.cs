using BookingApp.Domain.Model;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class GuideTourOverviewViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _loggedInGuide;
        private readonly GuideTourService _tourService;
        public ObservableCollection<TourDTO> Tours { get; set; }
        public ObservableCollection<string> TourFilters { get; set; }

        private string _selectedTourFilter;
        public string SelectedTourFilter
        {
            get => _selectedTourFilter;
            set
            {
                _selectedTourFilter = value;
                OnPropertyChanged();
                ApplyTourFilter();
            }
        }

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(); }
        }

        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand AddTourCommand { get; }
        public ICommand OpenTourSessionOverviewCommand { get; }
        public ICommand OpenTourHistoryCommand { get; }
        public ICommand OpenTourStatisticsCommand { get; }
        public ICommand CancelTourCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenTourRequestsCommand { get; }
        public ICommand OpenTourDetailsCommand { get; }

        public event Action RequestAddTour;
        public event Action<string> RequestNavigation;
        public event Action RequestLogout;
        public event Action<TourDTO> RequestTourDetails;

        public GuideTourOverviewViewModel(UserDTO guide)
        {
            _loggedInGuide = guide ?? throw new ArgumentNullException(nameof(guide));
            _tourService = new GuideTourService(
                new Repository.TourRepository(),
                new Repository.TourSessionRepository()
            );

            PreviousImageCommand = new RelayCommand<TourDTO>(t => t.PreviousImage());
            NextImageCommand = new RelayCommand<TourDTO>(t => t.NextImage());

            AddTourCommand = new RelayCommand<object>(_ => RequestAddTour?.Invoke());
            OpenTourSessionOverviewCommand = new RelayCommand<object>(_ => RequestNavigation?.Invoke("Session"));
            OpenTourHistoryCommand = new RelayCommand<object>(_ => RequestNavigation?.Invoke("History"));
            OpenTourStatisticsCommand = new RelayCommand<object>(_ => RequestNavigation?.Invoke("Statistics"));
            CancelTourCommand = new RelayCommand<object>(_ => CancelTour());
            LogoutCommand = new RelayCommand<object>(_ => RequestLogout?.Invoke());
            OpenTourRequestsCommand = new RelayCommand<object>(_ => RequestNavigation?.Invoke("TourRequests"));

            OpenTourDetailsCommand = new RelayCommand<TourDTO>(tour =>
            {
                if (tour == null) return;
                RequestNavigation?.Invoke("TourDetails:" + tour.Id);
            });

            // Initialize filter options
            TourFilters = new ObservableCollection<string>
            {
                "Sve ture",
                "Današnje ture",
                "Završene ture"
            };
            _selectedTourFilter = "Sve ture";

            LoadTours();
        }

        public void LoadTours()
        {
            Tours = new ObservableCollection<TourDTO>(_tourService.GetToursByGuide(_loggedInGuide));
            OnPropertyChanged(nameof(Tours));
        }

        private void ApplyTourFilter()
        {
            switch (SelectedTourFilter)
            {
                case "Današnje ture":
                    LoadTodaysTours();
                    break;
                case "Završene ture":
                    LoadFinishedTours();
                    break;
                case "Sve ture":
                default:
                    LoadAllTours();
                    break;
            }
        }

        private void LoadTodaysTours()
        {
            try
            {
                var todaysTours = _tourService.GetToursByGuide(_loggedInGuide)
                    .Where(t => t.StartTimes.Any(st => st.StartTime.Date == DateTime.Today))
                    .ToList();

                Tours.Clear();
                foreach (var tour in todaysTours)
                {
                    Tours.Add(tour);
                }
                OnPropertyChanged(nameof(Tours));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju današnjih tura: {ex.Message}");
            }
        }

        private void LoadFinishedTours()
        {
            try
            {
                
                var allTours = _tourService.GetToursByGuide(_loggedInGuide);
                var finishedTours = allTours.Where(t =>
                    t.StartTimes.Any(st => st.StartTime < DateTime.Now)
                ).ToList();

                Tours.Clear();
                foreach (var tour in finishedTours)
                {
                    Tours.Add(tour);
                }
                OnPropertyChanged(nameof(Tours));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju završenih tura: {ex.Message}");
            }
        }

        private void LoadAllTours()
        {
            try
            {
                LoadTours(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju svih tura: {ex.Message}");
            }
        }

        private void CancelTour()
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("Molimo izaberite turu za otkazivanje.");
                return;
            }
            if (!_tourService.CanCancelTour(SelectedTour))
            {
                MessageBox.Show("Tura se ne može otkazati. Razlozi:\n" +
                               "- Mora biti najmanje 48 sati pre početka\n" +
                               "- Ne sme imati završene sesije");
                return;
            }

            _tourService.DeleteTour(SelectedTour);
            MessageBox.Show("Tura je otkazana.");
            LoadTours();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}