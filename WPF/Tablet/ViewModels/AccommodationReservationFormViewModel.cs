using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class AccommodationReservationFormViewModel : INotifyPropertyChanged
    {
        public AccommodationReservationDTO ReservationDTO { get; }
        public PlotModel RatingChartModel { get; private set; }

        public ObservableCollection<ReservationSuggestionDTO> Suggestions { get; }

        private ReservationSuggestionDTO _selectedSuggestion;
        public ReservationSuggestionDTO SelectedSuggestion
        {
            get => _selectedSuggestion;
            set
            {
                if (_selectedSuggestion != value)
                {
                    _selectedSuggestion = value;
                    OnPropertyChanged(nameof(SelectedSuggestion));
                    if (value != null)
                        ApplySuggestion(value);
                }
            }
        }

        private bool _isSuggestionsVisible;
        public bool IsSuggestionsVisible
        {
            get => _isSuggestionsVisible;
            set
            {
                if (_isSuggestionsVisible != value)
                {
                    _isSuggestionsVisible = value;
                    OnPropertyChanged(nameof(IsSuggestionsVisible));
                }
            }
        }

        #region Dialog Properties
        private bool _isDialogVisible;
        public bool IsDialogVisible
        {
            get => _isDialogVisible;
            set
            {
                if (_isDialogVisible != value)
                {
                    _isDialogVisible = value;
                    OnPropertyChanged(nameof(IsDialogVisible));
                }
            }
        }

        private string _dialogTitle;
        public string DialogTitle
        {
            get => _dialogTitle;
            set
            {
                if (_dialogTitle != value)
                {
                    _dialogTitle = value;
                    OnPropertyChanged(nameof(DialogTitle));
                }
            }
        }

        private string _dialogMessage;
        public string DialogMessage
        {
            get => _dialogMessage;
            set
            {
                if (_dialogMessage != value)
                {
                    _dialogMessage = value;
                    OnPropertyChanged(nameof(DialogMessage));
                }
            }
        }

        public ICommand CloseDialogCommand { get; private set; }
        private bool _shouldNavigateHome;
        #endregion

        public ICommand ReserveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CheckAvailabilityCommand { get; }
        public ICommand IncrementGuestsCommand { get; }
        public ICommand DecrementGuestsCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }

        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationRatingService _ratingService;

        // Event za čisto MVVM zatvaranje
        public event Action RequestClose;

        public AccommodationReservationFormViewModel(AccommodationDTO accommodationDto, UserDTO guest)
        {
            ReservationDTO = new AccommodationReservationDTO
            {
                Accommodation = accommodationDto,
                Guest = guest,
                GuestsNumber = 1 // Postaviti default vrednost
            };

            Suggestions = new ObservableCollection<ReservationSuggestionDTO>();
            _reservationService = new AccommodationReservationService(new AccommodationReservationRepository());
            _ratingService = new AccommodationRatingService(new AccommodationRatingRepository(new AccommodationReservationRepository()));

            ReserveCommand = new RelayCommand<object>(_ => Reserve());
            CancelCommand = new RelayCommand<object>(_ => RequestClose?.Invoke());
            CheckAvailabilityCommand = new RelayCommand<object>(_ => CheckAvailability());

            IncrementGuestsCommand = new RelayCommand<object>(_ => IncrementGuests());
            DecrementGuestsCommand = new RelayCommand<object>(_ => DecrementGuests());
            NextImageCommand = new RelayCommand<AccommodationDTO>(NextImage);
            PreviousImageCommand = new RelayCommand<AccommodationDTO>(PreviousImage);

            CloseDialogCommand = new RelayCommand<object>(_ => HandleCloseDialog());

            CreateRatingChart();
        }

        private void CreateRatingChart()
        {
            RatingChartModel = new PlotModel
            {
                Title = "Prosečne ocene smeštaja",
                TitleFontSize = 14,
                PlotAreaBorderThickness = new OxyThickness(1, 1, 1, 1),
                PlotAreaBorderColor = OxyColors.Gray,
                Background = OxyColors.White
            };

            // Učitaj stvarne ocene iz baze
            var ratings = _ratingService.GetRatingsByAccommodation(ReservationDTO.Accommodation.Id);

            double avgCleanliness = 0;
            double avgOwnerCorrectness = 0;

            if (ratings.Any())
            {
                avgCleanliness = ratings.Average(r => r.Cleanliness);
                avgOwnerCorrectness = ratings.Average(r => r.OwnerCorrectness);
            }
            else
            {
                // Ako nema ocena, prikaži poruku
                avgCleanliness = 0;
                avgOwnerCorrectness = 0;
            }

            var barSeries = new BarSeries
            {
                Title = "Prosečne ocene",
                StrokeColor = OxyColors.Black,
                StrokeThickness = 1,
                FillColor = OxyColors.SteelBlue
            };

            barSeries.Items.Add(new BarItem
            {
                Value = avgCleanliness,
                Color = OxyColors.LightGreen
            });

            barSeries.Items.Add(new BarItem
            {
                Value = avgOwnerCorrectness,
                Color = OxyColors.LightBlue
            });

            RatingChartModel.Series.Add(barSeries);

            // Y osa (kategorije)
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Key = "CategoryAxis",
                ItemsSource = new[]
                {
                    "Čistoća smeštaja",
                    "Korektnost vlasnika"
                },
                FontSize = 11,
                TextColor = OxyColors.Black
            };
            RatingChartModel.Axes.Add(categoryAxis);

            // X osa (ocene)
            var linearAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Ocena (1-5)",
                Minimum = 0,
                Maximum = 5,
                MajorStep = 1,
                FontSize = 11,
                TextColor = OxyColors.Black,
                TitleFontSize = 12
            };
            RatingChartModel.Axes.Add(linearAxis);

            // Ako nema ocena, dodaj anotaciju
            if (!ratings.Any())
            {
                RatingChartModel.Title = "Nema dostupnih ocena";
                RatingChartModel.Subtitle = "Budite prvi koji će oceniti!";
            }
            else
            {
                RatingChartModel.Subtitle = $"Ukupno ocena: {ratings.Count}";
            }
        }

        #region Dialog Methods
        private void ShowDialog(string title, string message, bool shouldNavigateHome = false)
        {
            DialogTitle = title;
            DialogMessage = message;
            _shouldNavigateHome = shouldNavigateHome;
            IsDialogVisible = true;
        }

        private void HandleCloseDialog()
        {
            IsDialogVisible = false;

            if (_shouldNavigateHome)
            {
                RequestClose?.Invoke();
            }
        }
        #endregion

        private void IncrementGuests()
        {
            if (ReservationDTO.GuestsNumber < ReservationDTO.Accommodation.MaxGuests)
            {
                ReservationDTO.GuestsNumber++;
                OnPropertyChanged(nameof(ReservationDTO));
            }
        }

        private void DecrementGuests()
        {
            if (ReservationDTO.GuestsNumber > 1)
            {
                ReservationDTO.GuestsNumber--;
                OnPropertyChanged(nameof(ReservationDTO));
            }
        }

        private void NextImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
            {
                acc.CurrentImageIndex = (acc.CurrentImageIndex + 1) % acc.Images.Count;
                OnPropertyChanged(nameof(ReservationDTO));
            }
        }

        private void PreviousImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
            {
                acc.CurrentImageIndex = (acc.CurrentImageIndex - 1 + acc.Images.Count) % acc.Images.Count;
                OnPropertyChanged(nameof(ReservationDTO));
            }
        }

        private void CheckAvailability()
        {
            if (!ValidateDates(ReservationDTO.StartDate, ReservationDTO.EndDate, out DateOnly startDate, out DateOnly endDate))
                return;

            if (!ValidateGuests(ReservationDTO.GuestsNumber, ReservationDTO.Accommodation.MaxGuests))
                return;

            int requestedDays = (endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).Days;
            if (!ValidateDuration(requestedDays, ReservationDTO.Accommodation.MinReservationDays))
                return;

            CheckAvailabilityInternal(ReservationDTO.Accommodation.Id, startDate, endDate, requestedDays);
        }

        private void Reserve()
        {
            if (!ValidateDates(ReservationDTO.StartDate, ReservationDTO.EndDate, out DateOnly startDate, out DateOnly endDate))
                return;

            if (!ValidateGuests(ReservationDTO.GuestsNumber, ReservationDTO.Accommodation.MaxGuests))
                return;

            int requestedDays = (endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).Days;
            if (!ValidateDuration(requestedDays, ReservationDTO.Accommodation.MinReservationDays))
                return;

            if (!CheckAvailability(ReservationDTO.Accommodation.Id, startDate, endDate, requestedDays))
                return;

            SaveReservation();
        }

        private bool ValidateDates(DateTime? start, DateTime? end, out DateOnly startDate, out DateOnly endDate)
        {
            startDate = default;
            endDate = default;

            if (!start.HasValue || !end.HasValue)
            {
                ShowDialog("Upozorenje", "Molimo izaberite validne datume.");
                return false;
            }

            startDate = DateOnly.FromDateTime(start.Value);
            endDate = DateOnly.FromDateTime(end.Value);

            if (endDate <= startDate)
            {
                ShowDialog("Greška", "Datum završetka mora biti posle datuma početka.");
                return false;
            }

            if (startDate < DateOnly.FromDateTime(DateTime.Now))
            {
                ShowDialog("Greška", "Datum početka mora biti u budućnosti.");
                return false;
            }

            return true;
        }

        private bool ValidateGuests(int guestCount, int maxGuests)
        {
            if (guestCount < 1)
            {
                ShowDialog("Greška", "Unesite validan broj gostiju.");
                return false;
            }

            if (guestCount > maxGuests)
            {
                ShowDialog("Greška", $"Maksimalan broj gostiju je {maxGuests}.");
                return false;
            }

            return true;
        }

        private bool ValidateDuration(int requestedDays, int minDays)
        {
            if (requestedDays < minDays)
            {
                ShowDialog("Greška", $"Minimalni broj dana za rezervaciju je {minDays}.");
                return false;
            }

            return true;
        }

        private void CheckAvailabilityInternal(int accommodationId, DateOnly startDate, DateOnly endDate, int requestedDays)
        {
            var existingReservations = _reservationService.GetByAccommodationId(accommodationId);
            bool isAvailable = _reservationService.IsPeriodAvailable(existingReservations, startDate, endDate);

            if (isAvailable)
            {
                ShowDialog("Dostupnost", "Termin je dostupan! Možete da izvršite rezervaciju.");
                IsSuggestionsVisible = false;
                Suggestions.Clear();
            }
            else
            {
                ShowDialog("Nedostupan termin", "Traženi termin nije dostupan. Molimo pogledajte predložene alternative.");
                ShowAlternatives(existingReservations, startDate, endDate, requestedDays);
            }
        }

        private bool CheckAvailability(int accommodationId, DateOnly startDate, DateOnly endDate, int requestedDays)
        {
            var existingReservations = _reservationService.GetByAccommodationId(accommodationId);
            bool isAvailable = _reservationService.IsPeriodAvailable(existingReservations, startDate, endDate);

            if (isAvailable)
                return true;

            ShowAlternatives(existingReservations, startDate, endDate, requestedDays);
            return false;
        }

        private void ShowAlternatives(List<AccommodationReservationDTO> existingReservations, DateOnly startDate, DateOnly endDate, int requestedDays)
        {
            Suggestions.Clear();
            var suggestions = _reservationService.FindAvailableAlternatives(existingReservations, startDate, endDate, requestedDays);

            if (suggestions.Count == 0)
            {
                ShowDialog("Nema alternativa", "Nažalost, nema slobodnih termina ni van traženog opsega.");
            }
            else
            {
                foreach (var s in suggestions.Take(5)) // Uzmi do 5 predloga
                {
                    Suggestions.Add(new ReservationSuggestionDTO
                    {
                        Display = $"{s.Item1:dd.MM.yyyy} - {s.Item2:dd.MM.yyyy}",
                        Start = s.Item1.ToDateTime(TimeOnly.MinValue),
                        End = s.Item2.ToDateTime(TimeOnly.MinValue)
                    });
                }
                IsSuggestionsVisible = true;
            }
        }

        private void ApplySuggestion(ReservationSuggestionDTO suggestion)
        {
            ReservationDTO.StartDate = suggestion.Start;
            ReservationDTO.EndDate = suggestion.End;
            IsSuggestionsVisible = false;

            // Obavesti UI o promeni
            OnPropertyChanged(nameof(ReservationDTO));

            ShowDialog("Datumi ažurirani", "Datumi su ažurirani prema predlogu.");
        }

        private void SaveReservation()
        {
            try
            {
                _reservationService.Save(ReservationDTO);
                ShowDialog("Uspešna rezervacija", "Rezervacija je uspešno kreirana.", true);
            }
            catch (Exception ex)
            {
                ShowDialog("Greška", $"Greška pri kreiranju rezervacije: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}