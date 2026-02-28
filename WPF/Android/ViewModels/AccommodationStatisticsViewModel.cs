using BookingApp.Domain.IRepositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.WPF.Utils.PdfGeneration;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class AccommodationStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationStatisticsService _statisticsService;
        private readonly AccommodationDTO _accommodation;
        private readonly AccommodationStatisticsPdfGenerator _pdfGenerator;

        private ObservableCollection<AccommodationStatisticsDTO> _statistics;
        private AccommodationStatisticsDTO _mostOccupiedPeriod;
        private bool _isYearView = true;
        private int? _selectedYear;
        private string _pageTitle;
        private bool _isGeneratingPdf;

        public AccommodationStatisticsViewModel(
            AccommodationDTO accommodation,
            IAccommodationReservationRepository reservationRepository,
            IReservationChangeRequestRepository changeRequestRepository)
        {
            _accommodation = accommodation ?? throw new ArgumentNullException(nameof(accommodation));

            // Dependency injection - kreiramo servis u ViewModelu
            _statisticsService = new AccommodationStatisticsService(reservationRepository, changeRequestRepository);
            _pdfGenerator = new AccommodationStatisticsPdfGenerator();

            Statistics = new ObservableCollection<AccommodationStatisticsDTO>();

            // Komande
            GoBackCommand = new RelayCommand<object>(_ => OnGoBackRequested());
            ViewYearCommand = new RelayCommand<AccommodationStatisticsDTO>(ViewYear, CanViewYear);
            BackToYearsCommand = new RelayCommand<object>(_ => BackToYears(), _ => !IsYearView);
            GeneratePdfCommand = new RelayCommand<object>(_ => GeneratePdf(), _ => !IsGeneratingPdf && Statistics.Any());

            // Početno učitavanje
            LoadYearlyStatistics();
        }

        public ObservableCollection<AccommodationStatisticsDTO> Statistics
        {
            get => _statistics;
            set { if (_statistics != value) { _statistics = value; OnPropertyChanged(); } }
        }

        public AccommodationStatisticsDTO MostOccupiedPeriod
        {
            get => _mostOccupiedPeriod;
            set { if (_mostOccupiedPeriod != value) { _mostOccupiedPeriod = value; OnPropertyChanged(); } }
        }

        public bool IsYearView
        {
            get => _isYearView;
            set { if (_isYearView != value) { _isYearView = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsMonthView)); } }
        }

        public bool IsMonthView => !IsYearView;

        public int? SelectedYear
        {
            get => _selectedYear;
            set { if (_selectedYear != value) { _selectedYear = value; OnPropertyChanged(); } }
        }

        public string PageTitle
        {
            get => _pageTitle;
            set { if (_pageTitle != value) { _pageTitle = value; OnPropertyChanged(); } }
        }

        public bool IsGeneratingPdf
        {
            get => _isGeneratingPdf;
            set { if (_isGeneratingPdf != value) { _isGeneratingPdf = value; OnPropertyChanged(); } }
        }

        public string AccommodationName => _accommodation?.Name ?? "Nepoznat smestaj";

        public ICommand GoBackCommand { get; }
        public ICommand ViewYearCommand { get; }
        public ICommand BackToYearsCommand { get; }
        public ICommand GeneratePdfCommand { get; }

        public event Action RequestGoBack;

        private void LoadYearlyStatistics()
        {
            try
            {
                var yearlyStats = _statisticsService.GetYearlyStatistics(_accommodation.Id);

                Statistics.Clear();
                foreach (var stat in yearlyStats)
                {
                    Statistics.Add(stat);
                }

                MostOccupiedPeriod = _statisticsService.GetMostOccupiedPeriod(yearlyStats);
                IsYearView = true;
                SelectedYear = null;
                PageTitle = $"Statistika po godinama - {AccommodationName}";
            }
            catch (Exception ex)
            {
                Statistics.Clear();
                ShowErrorMessage($"Greska pri ucitavanju statistika: {ex.Message}");
            }
        }

        private void LoadMonthlyStatistics(int year)
        {
            try
            {
                var monthlyStats = _statisticsService.GetMonthlyStatistics(_accommodation.Id, year);

                Statistics.Clear();
                foreach (var stat in monthlyStats)
                {
                    Statistics.Add(stat);
                }

                MostOccupiedPeriod = _statisticsService.GetMostOccupiedPeriod(monthlyStats);
                IsYearView = false;
                SelectedYear = year;
                PageTitle = $"Statistika za {year}. godinu - {AccommodationName}";
            }
            catch (Exception ex)
            {
                Statistics.Clear();
                ShowErrorMessage($"Greska pri ucitavanju statistika: {ex.Message}");
            }
        }

        private async void GeneratePdf()
        {
            if (!Statistics.Any())
            {
                ShowErrorMessage("Nema podataka za generisanje PDF izvestaja.");
                return;
            }

            IsGeneratingPdf = true;

            try
            {
                await System.Threading.Tasks.Task.Run(() =>
                {
                    // Koristi novu GeneratePdf metodu koja već ima Save As i automatsko otvaranje
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _pdfGenerator.GeneratePdf(
                            AccommodationName,
                            Statistics,
                            MostOccupiedPeriod,
                            IsYearView);
                    });
                });
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Greska pri generisanju PDF-a: {ex.Message}");
            }
            finally
            {
                IsGeneratingPdf = false;
            }
        }

        private void ViewYear(AccommodationStatisticsDTO yearStat)
        {
            if (yearStat != null)
            {
                LoadMonthlyStatistics(yearStat.Period);
            }
        }

        private bool CanViewYear(AccommodationStatisticsDTO yearStat)
        {
            return IsYearView && yearStat != null;
        }

        private void BackToYears()
        {
            LoadYearlyStatistics();
        }

        private void OnGoBackRequested()
        {
            RequestGoBack?.Invoke();
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}