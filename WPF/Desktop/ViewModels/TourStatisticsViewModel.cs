using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _guide;
        private readonly TourStatisticsService _statisticsService;

        private int? _selectedYear;
        private string _mostVisitedStats = "";
        private string _yearStats = "";
        private string _allToursStats = "";

       
        private TourDTO _mostVisitedTourInfo;
        private TourSessionDTO _mostVisitedSession;
        private int _mostVisitedTouristCount;

        private TourDTO _mostPopularByYearInfo;
        private TourSessionDTO _mostPopularByYearSession;
        public ObservableCollection<int> Years { get; set; }
        public ObservableCollection<AllTourDisplay> AllToursDisplay { get; set; }
        public TourDTO MostVisitedTourInfo
        {
            get => _mostVisitedTourInfo;
            set
            {
                _mostVisitedTourInfo = value;
                OnPropertyChanged();
            }
        }

        public TourSessionDTO MostVisitedSession
        {
            get => _mostVisitedSession;
            set
            {
                _mostVisitedSession = value;
                OnPropertyChanged();
            }
        }

        public int MostVisitedTouristCount
        {
            get => _mostVisitedTouristCount;
            set
            {
                _mostVisitedTouristCount = value;
                OnPropertyChanged();
            }
        }

        public TourDTO MostPopularByYearInfo
        {
            get => _mostPopularByYearInfo;
            set
            {
                _mostPopularByYearInfo = value;
                OnPropertyChanged();
            }
        }

        public TourSessionDTO MostPopularByYearSession
        {
            get => _mostPopularByYearSession;
            set
            {
                _mostPopularByYearSession = value;
                OnPropertyChanged();
            }
        }

        public int? SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged();
                LoadMostPopularByYear();
            }
        }

        public string MostVisitedStats
        {
            get => _mostVisitedStats;
            set
            {
                _mostVisitedStats = value;
                OnPropertyChanged();
            }
        }

        public string YearStats
        {
            get => _yearStats;
            set
            {
                _yearStats = value;
                OnPropertyChanged();
            }
        }

        public string AllToursStats
        {
            get => _allToursStats;
            set
            {
                _allToursStats = value;
                OnPropertyChanged();
            }
        }

        public ICommand ShowMostVisitedStatsCommand { get; }
        public ICommand ShowYearStatsCommand { get; }
        public ICommand ShowAllToursStatsCommand { get; }

        public TourStatisticsViewModel(UserDTO guide)
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));

            _statisticsService = new TourStatisticsService(
                new Repository.TourSessionRepository(),
                new Repository.TouristRepository(),
                new Repository.TourGuestRepository(),
                new Repository.TourRepository(),
                new Repository.TourReservationRepository()
            );

            Years = new ObservableCollection<int>();
            AllToursDisplay = new ObservableCollection<AllTourDisplay>();

            ShowMostVisitedStatsCommand = new RelayCommand<object>(_ => ShowMostVisitedStatistics());
            ShowYearStatsCommand = new RelayCommand<object>(_ => ShowYearStatistics());
            ShowAllToursStatsCommand = new RelayCommand<AllTourDisplay>(ShowSpecificTourStatistics);

            LoadData();
        }

        private void LoadData()
        {
            LoadMostVisitedTour();
            LoadYears();
            LoadAllTours();
        }

        private void LoadMostVisitedTour()
        {
            var sessions = _statisticsService.GetSessionsByGuide(_guide.Id);
            if (!sessions.Any()) return;
            var mostVisitedSession = sessions
                .OrderByDescending(s => _statisticsService.GetVisitors(s).Count)
                .FirstOrDefault();

            if (mostVisitedSession != null)
            {
                MostVisitedSession = mostVisitedSession;
                MostVisitedTourInfo = GetTourInfo(mostVisitedSession.TourId);
                MostVisitedTouristCount = _statisticsService.GetVisitors(mostVisitedSession).Count;
            }
        }

        private void LoadYears()
        {
            var years = _statisticsService.GetYearsByGuide(_guide.Id);
            Years.Clear();
            foreach (var year in years)
                Years.Add(year);
            if (years.Any())
                SelectedYear = years.Max();
        }

        private void LoadMostPopularByYear()
        {
            if (!SelectedYear.HasValue) return;

            var sessionsByYear = _statisticsService.GetSessionsByGuide(_guide.Id)
                .Where(s => s.EndedAt.HasValue && s.EndedAt.Value.Year == SelectedYear.Value)
                .ToList();

            if (!sessionsByYear.Any())
            {
                MostPopularByYearInfo = null;
                MostPopularByYearSession = null;
                return;
            }
            var mostPopularSession = sessionsByYear
                .OrderByDescending(s => _statisticsService.GetVisitors(s).Count)
                .FirstOrDefault();

            if (mostPopularSession != null)
            {
                MostPopularByYearInfo = GetTourInfo(mostPopularSession.TourId);
                MostPopularByYearSession = mostPopularSession;
            }
        }

        private void LoadAllTours()
        {
            var sessions = _statisticsService.GetSessionsByGuide(_guide.Id);
            AllToursDisplay.Clear();

            foreach (var session in sessions.OrderByDescending(s => s.StartedAt))
            {
                var tourInfo = GetTourInfo(session.TourId);
                if (tourInfo != null)
                {
                    AllToursDisplay.Add(new AllTourDisplay
                    {
                        Session = session,
                        TourInfo = tourInfo
                    });
                }
            }
        }

        private TourDTO GetTourInfo(int tourId)
        {
            var tourRepository = new Repository.TourRepository();
            var tour = tourRepository.GetById(tourId);
            return tour != null ? new TourDTO(tour) : null;
        }

        private void ShowMostVisitedStatistics()
        {
            if (MostVisitedSession != null)
            {
                ShowStatisticsPopup(MostVisitedSession, MostVisitedTourInfo?.Name ?? "Unknown Tour");
            }
        }

        private void ShowYearStatistics()
        {
            if (MostPopularByYearSession != null)
            {
                ShowStatisticsPopup(MostPopularByYearSession, MostPopularByYearInfo?.Name ?? "Unknown Tour");
            }
        }

        private void ShowSpecificTourStatistics(AllTourDisplay tourDisplay)
        {
            if (tourDisplay?.Session != null)
            {
                ShowStatisticsPopup(tourDisplay.Session, tourDisplay.TourInfo?.Name ?? "Unknown Tour");
            }
        }

        private void ShowStatisticsPopup(TourSessionDTO sessionDto, string tourName)
        {
            try
            {
                var allVisitors = _statisticsService.GetVisitors(sessionDto);
                var presentVisitors = allVisitors
                    .Where(v => sessionDto.PresentTouristIds.Contains(v.Id))
                    .ToList();

                var popupViewModel = new StatisticsPopupViewModel
                {
                    TourName = tourName,
                    TotalTourists = presentVisitors.Count,
                    Under18Count = presentVisitors.Count(v => v.Age < 18),
                    Between18And50Count = presentVisitors.Count(v => v.Age >= 18 && v.Age <= 50),
                    Over50Count = presentVisitors.Count(v => v.Age > 50)
                };

                var popup = new Views.StatisticsPopup(popupViewModel);
                popup.ShowDialog();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error creating popup: {ex.Message}\n\nStack: {ex.StackTrace}", "Error");
            }
        }

        private string GenerateStatisticsText(TourSessionDTO sessionDto)
        {
            var allVisitors = _statisticsService.GetVisitors(sessionDto);
            var presentVisitors = allVisitors
                .Where(v => sessionDto.PresentTouristIds.Contains(v.Id))
                .ToList();
            var totalText = $"Total tourists: {presentVisitors.Count}";
            var under18Text = $"Under 18 years: {presentVisitors.Count(v => v.Age < 18)}";
            var between18And50Text = $"18 to 50 years: {presentVisitors.Count(v => v.Age >= 18 && v.Age <= 50)}";
            var over50Text = $"Over 50 years: {presentVisitors.Count(v => v.Age > 50)}";

            return $"{totalText}\n{under18Text}\n{between18And50Text}\n{over50Text}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class AllTourDisplay
    {
        public TourSessionDTO Session { get; set; }
        public TourDTO TourInfo { get; set; }
    }
}