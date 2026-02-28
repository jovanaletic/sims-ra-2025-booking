using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourRequestStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestService _tourRequestService;

        public TourRequestStatisticsViewModel(TourRequestService tourRequestService)
        {
            _tourRequestService = tourRequestService;

            Statistics = new ObservableCollection<StatisticItemDTO>();
            Years = new ObservableCollection<int>();
            Months = new ObservableCollection<MonthDTO>();

            // Komande
            LoadStatisticsCommand = new RelayCommand<object>(_ => LoadStatistics());
            BackCommand = new RelayCommand<object>(_ => RequestBack?.Invoke());
            CreateTourFromStatisticsCommand = new RelayCommand<object>(_ => CreateTourFromStatistics());

            InitializeYears();
            LoadStatistics();
        }

        public ObservableCollection<StatisticItemDTO> Statistics { get; set; }
        public ObservableCollection<int> Years { get; set; }
        public ObservableCollection<MonthDTO> Months { get; set; }

        private string _selectedLocation;
        public string SelectedLocation
        {
            get => _selectedLocation;
            set { _selectedLocation = value; LoadStatistics(); OnPropertyChanged(); }
        }

        private string _selectedLanguage;
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set { _selectedLanguage = value; LoadStatistics(); OnPropertyChanged(); }
        }

        private int? _selectedYear;
        public int? SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged();
                LoadStatistics();
                OnPropertyChanged(nameof(ShowMonthView));
                LoadMonths();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
        public bool ShowMonthView => SelectedYear.HasValue;
        public event Action RequestBack;
        public event Action<TourSuggestionDTO> RequestCreateTour;
        public ICommand LoadStatisticsCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand CreateTourFromStatisticsCommand { get; }

        private void InitializeYears()
        {
            var currentYear = DateTime.Now.Year;
            for (int year = currentYear; year >= 2020; year--)
            {
                Years.Add(year);
            }
        }
        private void LoadMonths()
        {
            Months.Clear();
            if (SelectedYear.HasValue)
            {
                for (int month = 1; month <= 12; month++)
                {
                    Months.Add(new MonthDTO
                    {
                        Number = month,
                        Name = new DateTime(2024, month, 1).ToString("MMMM")
                    });
                }
            }
        }
        public ICommand ClearFiltersCommand => new RelayCommand<object>(_ => ClearFilters());

        private void ClearFilters()
        {
            SelectedLocation = string.Empty;
            SelectedLanguage = string.Empty;
            SelectedYear = null; 

            
            LoadStatistics();
        }
        private void LoadStatistics()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;
                Statistics.Clear();

                var filter = new TourRequestFilterDTO
                {
                    Location = SelectedLocation,
                    Language = SelectedLanguage
                };

                if (SelectedYear.HasValue)
                {
                    LoadMonthlyStatistics(filter, SelectedYear.Value);
                }
                else
                {
                    LoadYearlyStatistics(filter);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri učitavanju statistike: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
        private void LoadYearlyStatistics(TourRequestFilterDTO filter)
        {
            var allRequests = GetAllTourRequests();
            var yearlyData = allRequests
                .Where(r => FilterByLocationAndLanguage(r, filter))
                .GroupBy(r => r.CreatedAt.Year)
                .OrderByDescending(g => g.Key)
                .Select(g => new StatisticItemDTO
                {
                    Label = g.Key.ToString(),
                    Value = g.Count(),
                    Details = $"Ukupno zahteva u {g.Key}. godini"
                })
                .ToList();

            foreach (var item in yearlyData)
            {
                Statistics.Add(item);
            }
        }
        private void LoadMonthlyStatistics(TourRequestFilterDTO filter, int year)
        {
            var allRequests = GetAllTourRequests();
            var monthlyData = allRequests
                .Where(r => r.CreatedAt.Year == year && FilterByLocationAndLanguage(r, filter))
                .GroupBy(r => r.CreatedAt.Month)
                .OrderBy(g => g.Key)
                .Select(g => new StatisticItemDTO
                {
                    Label = new DateTime(year, g.Key, 1).ToString("MMMM"),
                    Value = g.Count(),
                    Details = $"Zahteva u {new DateTime(year, g.Key, 1).ToString("MMMM")} {year}"
                })
                .ToList();
            for (int month = 1; month <= 12; month++)
            {
                if (!monthlyData.Any(m => m.Label == new DateTime(year, month, 1).ToString("MMMM")))
                {
                    Statistics.Add(new StatisticItemDTO
                    {
                        Label = new DateTime(year, month, 1).ToString("MMMM"),
                        Value = 0,
                        Details = $"Nema zahteva u {new DateTime(year, month, 1).ToString("MMMM")} {year}"
                    });
                }
            }

            foreach (var item in monthlyData)
            {
                Statistics.Add(item);
            }
        }

        private bool FilterByLocationAndLanguage(TourRequestDTO request, TourRequestFilterDTO filter)
        {
            bool locationMatch = string.IsNullOrEmpty(filter.Location) ||
                                request.City?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) == true ||
                                request.Country?.Contains(filter.Location, StringComparison.OrdinalIgnoreCase) == true;

            bool languageMatch = string.IsNullOrEmpty(filter.Language) ||
                                request.Language?.Contains(filter.Language, StringComparison.OrdinalIgnoreCase) == true;

            return locationMatch && languageMatch;
        }

        private List<TourRequestDTO> GetAllTourRequests()
        {
            return _tourRequestService.GetAllTourRequests();
        }

        private void CreateTourFromStatistics()
        {
            try
            {
                var suggestion = GetTourSuggestion();
                if (suggestion != null)
                {
                    RequestCreateTour?.Invoke(suggestion);
                }
                else
                {
                    ErrorMessage = "Nema dovoljno podataka za kreiranje predloga ture.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri kreiranju predloga: {ex.Message}";
            }
        }


        // Dodaj enum za opcije
        // Radio button properties za izbor predloga
        private bool _suggestLocation;
        public bool SuggestLocation
        {
            get => _suggestLocation;
            set
            {
                _suggestLocation = value;
                OnPropertyChanged();
            }
        }

        private bool _suggestLanguage;
        public bool SuggestLanguage
        {
            get => _suggestLanguage;
            set
            {
                _suggestLanguage = value;
                OnPropertyChanged();
            }
        }

        private bool _suggestBoth = true; // Default je "Oba"
        public bool SuggestBoth
        {
            get => _suggestBoth;
            set
            {
                _suggestBoth = value;
                OnPropertyChanged();
            }
        }
        private TourSuggestionDTO GetTourSuggestion()
        {
            var allRequests = GetAllTourRequests();
            var lastYearRequests = allRequests
                .Where(r => r.CreatedAt >= DateTime.Now.AddYears(-1))
                .ToList();

            if (!lastYearRequests.Any()) return null;

            var suggestion = new TourSuggestionDTO
            {
                BasedOnRequestsFrom = DateTime.Now.AddYears(-1),
                BasedOnRequestsTo = DateTime.Now
            };

            // ✅ Koristi bool property-je umesto enum-a
            if (SuggestLocation || SuggestBoth)
            {
                var topLocation = lastYearRequests
                    .Where(r => !string.IsNullOrEmpty(r.City) && !string.IsNullOrEmpty(r.Country))
                    .GroupBy(r => $"{r.City}, {r.Country}")
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                suggestion.SuggestedLocation = topLocation?.Key;
                suggestion.LocationRequestCount = topLocation?.Count() ?? 0;
            }

            if (SuggestLanguage || SuggestBoth)
            {
                var topLanguage = lastYearRequests
                    .Where(r => !string.IsNullOrEmpty(r.Language))
                    .GroupBy(r => r.Language)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                suggestion.SuggestedLanguage = topLanguage?.Key;
                suggestion.LanguageRequestCount = topLanguage?.Count() ?? 0;
            }

            return suggestion;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    public class StatisticItemDTO
    {
        public string Label { get; set; }
        public int Value { get; set; }
        public string Details { get; set; }
    }

    public class MonthDTO
    {
        public int Number { get; set; }
        public string Name { get; set; }
    }
}