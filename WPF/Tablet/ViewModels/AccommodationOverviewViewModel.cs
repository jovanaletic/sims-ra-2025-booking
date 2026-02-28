using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.Domain.IRepositories;
using BookingApp.WPF.Utils.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;
using System;
using System.Linq;
using System.Collections.Generic;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class AccommodationOverviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<AccommodationDTO> Accommodations { get; set; }
        public ObservableCollection<AvailableSlotDTO> AvailableSlots { get; set; }

        private readonly AccommodationService _accommodationService;
        private readonly UserDTO _loggedInUser;

        private AccommodationDTO _selectedAccommodation;
        public AccommodationDTO SelectedAccommodation
        {
            get => _selectedAccommodation;
            set { _selectedAccommodation = value; OnPropertyChanged(); }
        }

        private AvailableSlotDTO _selectedAvailableSlot;
        public AvailableSlotDTO SelectedAvailableSlot
        {
            get => _selectedAvailableSlot;
            set { _selectedAvailableSlot = value; OnPropertyChanged(); }
        }

        // Komande za standardnu pretragu
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand ShowMyReservationsCommand { get; }
        public ICommand ShowGuestReviewsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenReservationCommand { get; }

        // Komande za bilo gde/bilo kada
        public ICommand NextImageAnywhereCommand { get; }
        public ICommand PreviousImageAnywhereCommand { get; }
        public ICommand SearchAnywhereCommand { get; }
        public ICommand ResetAnywhereCommand { get; }
        public ICommand OpenReservationFromSlotCommand { get; }

        public ICommand IncrementGuestsCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(GuestsFilter, out int value)) GuestsFilter = (value + 1).ToString();
            else GuestsFilter = "1";
            OnPropertyChanged(nameof(GuestsFilter));
        });

        public ICommand DecrementGuestsCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(GuestsFilter, out int value)) GuestsFilter = Math.Max(1, value - 1).ToString();
            else GuestsFilter = "1";
            OnPropertyChanged(nameof(GuestsFilter));
        });

        public ICommand IncrementDaysCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(DaysFilter, out int value)) DaysFilter = (value + 1).ToString();
            else DaysFilter = "1";
            OnPropertyChanged(nameof(DaysFilter));
        });

        public ICommand DecrementDaysCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(DaysFilter, out int value)) DaysFilter = Math.Max(1, value - 1).ToString();
            else DaysFilter = "1";
            OnPropertyChanged(nameof(DaysFilter));
        });

        public ICommand IncrementAnywhereGuestsCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(AnywhereGuestsFilter, out int value)) AnywhereGuestsFilter = (value + 1).ToString();
            else AnywhereGuestsFilter = "1";
            OnPropertyChanged(nameof(AnywhereGuestsFilter));
        });

        public ICommand DecrementAnywhereGuestsCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(AnywhereGuestsFilter, out int value)) AnywhereGuestsFilter = Math.Max(1, value - 1).ToString();
            else AnywhereGuestsFilter = "1";
            OnPropertyChanged(nameof(AnywhereGuestsFilter));
        });

        public ICommand IncrementAnywhereDaysCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(AnywhereDaysFilter, out int value)) AnywhereDaysFilter = (value + 1).ToString();
            else AnywhereDaysFilter = "1";
            OnPropertyChanged(nameof(AnywhereDaysFilter));
        });

        public ICommand DecrementAnywhereDaysCommand => new RelayCommand<object>(_ =>
        {
            if (int.TryParse(AnywhereDaysFilter, out int value)) AnywhereDaysFilter = Math.Max(1, value - 1).ToString();
            else AnywhereDaysFilter = "1";
            OnPropertyChanged(nameof(AnywhereDaysFilter));
        });

        // Eventi
        public event Action<AccommodationDTO, UserDTO> OpenReservationRequested;
        public event Action<AvailableSlotDTO, UserDTO> OpenReservationFromSlotRequested;
        public event Action<UserDTO> ShowMyReservationsRequested;
        public event Action<UserDTO> ShowGuestReviewsRequested;

        public UserDTO LoggedInUser => _loggedInUser;

        // Filteri za standardnu pretragu
        private string _nameFilter;
        public string NameFilter
        {
            get => _nameFilter;
            set { _nameFilter = value; OnPropertyChanged(); }
        }

        private string _cityFilter;
        public string CityFilter
        {
            get => _cityFilter;
            set { _cityFilter = value; OnPropertyChanged(); }
        }

        private string _countryFilter;
        public string CountryFilter
        {
            get => _countryFilter;
            set { _countryFilter = value; OnPropertyChanged(); }
        }

        private string _typeFilter;
        public string TypeFilter
        {
            get => _typeFilter;
            set { _typeFilter = value; OnPropertyChanged(); }
        }

        private string _guestsFilter;
        public string GuestsFilter
        {
            get => _guestsFilter;
            set { _guestsFilter = value; OnPropertyChanged(); }
        }

        private string _daysFilter;
        public string DaysFilter
        {
            get => _daysFilter;
            set { _daysFilter = value; OnPropertyChanged(); }
        }

        // Filteri za bilo gde/bilo kada
        private string _anywhereGuestsFilter;
        public string AnywhereGuestsFilter
        {
            get => _anywhereGuestsFilter;
            set { _anywhereGuestsFilter = value; OnPropertyChanged(); }
        }

        private string _anywhereDaysFilter;
        public string AnywhereDaysFilter
        {
            get => _anywhereDaysFilter;
            set { _anywhereDaysFilter = value; OnPropertyChanged(); }
        }

        private DateTime? _anywhereFromDate;
        public DateTime? AnywhereFromDate
        {
            get => _anywhereFromDate;
            set { _anywhereFromDate = value; OnPropertyChanged(); }
        }

        private DateTime? _anywhereToDate;
        public DateTime? AnywhereToDate
        {
            get => _anywhereToDate;
            set { _anywhereToDate = value; OnPropertyChanged(); }
        }

        public AccommodationOverviewViewModel(UserDTO user)
        {
            _loggedInUser = user;

            IAccommodationRepository accommodationRepo = new AccommodationRepository();
            ILocationRepository locationRepo = new LocationRepository();
            _accommodationService = new AccommodationService(accommodationRepo, locationRepo);

            NextImageCommand = new RelayCommand<AccommodationDTO>(NextImage);
            PreviousImageCommand = new RelayCommand<AccommodationDTO>(PreviousImage);
            SearchCommand = new RelayCommand<object>(_ => Search());
            ResetCommand = new RelayCommand<object>(_ => Reset());
            ShowMyReservationsCommand = new RelayCommand<object>(_ => ShowMyReservations());
            ShowGuestReviewsCommand = new RelayCommand<object>(_ => ShowGuestReviews());
            LogoutCommand = new RelayCommand<object>(_ => Logout());
            OpenReservationCommand = new RelayCommand<AccommodationDTO>(OpenReservation);

            NextImageAnywhereCommand = new RelayCommand<AccommodationDTO>(NextImage);
            PreviousImageAnywhereCommand = new RelayCommand<AccommodationDTO>(PreviousImage);
            SearchAnywhereCommand = new RelayCommand<object>(_ => SearchAnywhere());
            ResetAnywhereCommand = new RelayCommand<object>(_ => ResetAnywhere());
            OpenReservationFromSlotCommand = new RelayCommand<AvailableSlotDTO>(OpenReservationFromSlot);

            AvailableSlots = new ObservableCollection<AvailableSlotDTO>();

            LoadAccommodations();
        }

        private void LoadAccommodations()
        {
            var allAccommodations = _accommodationService.GetAllAccommodations();

            foreach (var acc in allAccommodations)
                acc.CurrentImageIndex = 0;

            Accommodations = new ObservableCollection<AccommodationDTO>(allAccommodations);
            OnPropertyChanged(nameof(Accommodations));
        }

        private void NextImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
                acc.CurrentImageIndex = (acc.CurrentImageIndex + 1) % acc.Images.Count;
        }

        private void PreviousImage(AccommodationDTO acc)
        {
            if (acc?.Images != null && acc.Images.Count > 0)
                acc.CurrentImageIndex = (acc.CurrentImageIndex - 1 + acc.Images.Count) % acc.Images.Count;
        }

        private void Search()
        {
            var results = _accommodationService.GetAllAccommodations();

            results = _accommodationService.ApplyFilters(
                results,
                NameFilter?.Trim(),
                CityFilter?.Trim(),
                CountryFilter?.Trim(),
                TypeFilter,
                GuestsFilter?.Trim(),
                DaysFilter?.Trim()
            );

            foreach (var acc in results)
                acc.CurrentImageIndex = 0;

            Accommodations = new ObservableCollection<AccommodationDTO>(results);
            OnPropertyChanged(nameof(Accommodations));
        }

        private void Reset()
        {
            NameFilter = CityFilter = CountryFilter = TypeFilter = GuestsFilter = DaysFilter = string.Empty;
            OnPropertyChanged(nameof(NameFilter));
            OnPropertyChanged(nameof(CityFilter));
            OnPropertyChanged(nameof(CountryFilter));
            OnPropertyChanged(nameof(TypeFilter));
            OnPropertyChanged(nameof(GuestsFilter));
            OnPropertyChanged(nameof(DaysFilter));

            LoadAccommodations();
        }

        /// <summary>
        /// "Bilo gde/bilo kada" pretraga - OPTIMIZOVANA verzija
        /// Prikazuje do 3 termina po smeštaju, grupisano
        /// </summary>
        private void SearchAnywhere()
        {
            try
            {
                // Validacija broja ljudi (obavezno)
                if (!int.TryParse(AnywhereGuestsFilter?.Trim(), out int guests) || guests <= 0)
                {
                    MessageBox.Show("Molimo unesite broj ljudi (minimalno 1).",
                        "Neophodno polje", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validacija broja dana (obavezno)
                if (!int.TryParse(AnywhereDaysFilter?.Trim(), out int days) || days <= 0)
                {
                    MessageBox.Show("Molimo unesite broj dana (minimalno 1).",
                        "Neophodno polje", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validacija datuma AKO su uneti (opcioni)
                bool datesProvided = AnywhereFromDate.HasValue || AnywhereToDate.HasValue;

                if (datesProvided)
                {
                    // Ako je unet jedan datum, mora biti unet i drugi
                    if (!AnywhereFromDate.HasValue || !AnywhereToDate.HasValue)
                    {
                        MessageBox.Show("Molimo unesite oba datuma ili ostavite oba prazna za pretragu u narednih 30 dana.",
                            "Nepotpuni datumi", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Validacija logike datuma
                    if (AnywhereFromDate.Value < DateTime.Today)
                    {
                        MessageBox.Show("Početni datum ne može biti u prošlosti.",
                            "Nevažeći datum", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (AnywhereFromDate.Value > AnywhereToDate.Value)
                    {
                        MessageBox.Show("Početni datum mora biti pre završnog datuma.",
                            "Nevažeći opseg", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Opseg mora biti dovoljno širok za traženi broj dana
                    int rangeInDays = (AnywhereToDate.Value - AnywhereFromDate.Value).Days + 1;
                    if (rangeInDays < days)
                    {
                        MessageBox.Show($"Opseg datuma mora biti najmanje {days} dana.",
                            "Suviše uzak opseg", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Poziv servisa - prikazuje do 3 termina po smeštaju
                var availableSlots = _accommodationService.FindAvailableSlots(
                    guests,
                    days,
                    AnywhereFromDate,
                    AnywhereToDate
                );

                // Postavljanje trenutne slike
                foreach (var slot in availableSlots)
                {
                    if (slot.Accommodation != null)
                    {
                        slot.Accommodation.CurrentImageIndex = 0;
                    }
                }

                // Ažuriranje UI - rezultati su već grupisani po smeštaju
                AvailableSlots = new ObservableCollection<AvailableSlotDTO>(availableSlots);
                OnPropertyChanged(nameof(AvailableSlots));

                // Prikazivanje rezultata
                if (!availableSlots.Any())
                {
                    string dateInfo = datesProvided
                        ? $"u periodu od {AnywhereFromDate.Value:dd.MM.yyyy} do {AnywhereToDate.Value:dd.MM.yyyy}"
                        : "u narednih 30 dana";

                    MessageBox.Show(
                        $"Nema dostupnih smeštaja za {guests} {GetGuestWord(guests)} na {days} {GetDayWord(days)} {dateInfo}.",
                        "Nema rezultata",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    string dateInfo = datesProvided
                        ? "u zadatom periodu"
                        : "u narednih 30 dana";

                    int accommodationCount = availableSlots
                        .Select(s => s.Accommodation.Id)
                        .Distinct()
                        .Count();

                    MessageBox.Show(
                        $"Pronađeno {accommodationCount} {GetAccommodationWord(accommodationCount)} sa ukupno {availableSlots.Count} dostupnih termina {dateInfo}.\n\n" +
                        $"Prikazano do 3 termina po smeštaju.",
                        "Rezultati pretrage",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo je do greške pri pretrazi: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetAnywhere()
        {
            AnywhereGuestsFilter = string.Empty;
            AnywhereDaysFilter = string.Empty;
            AnywhereFromDate = null;
            AnywhereToDate = null;

            OnPropertyChanged(nameof(AnywhereGuestsFilter));
            OnPropertyChanged(nameof(AnywhereDaysFilter));
            OnPropertyChanged(nameof(AnywhereFromDate));
            OnPropertyChanged(nameof(AnywhereToDate));

            AvailableSlots = new ObservableCollection<AvailableSlotDTO>();
            OnPropertyChanged(nameof(AvailableSlots));
        }

        private void OpenReservation(AccommodationDTO acc)
        {
            if (acc != null)
            {
                OpenReservationRequested?.Invoke(acc, _loggedInUser);
            }
            else
            {
                MessageBox.Show("Molimo izaberite smeštaj.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenReservationFromSlot(AvailableSlotDTO slot)
        {
            if (slot != null)
            {
                OpenReservationFromSlotRequested?.Invoke(slot, _loggedInUser);
            }
            else
            {
                MessageBox.Show("Molimo izaberite termin.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ShowMyReservations()
        {
            ShowMyReservationsRequested?.Invoke(_loggedInUser);
        }

        private void ShowGuestReviews()
        {
            ShowGuestReviewsRequested?.Invoke(_loggedInUser);
        }

        private void Logout()
        {
            string message = $"Poštovani korisniče {_loggedInUser.Username},\n\nDa li ste sigurni da želite da se odjavite?";
            string caption = "Potvrda odjave";

            MessageBoxResult result = MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var signInWindow = new SignInForm();
                signInWindow.Show();
            }
        }

        // Helper metode za gramatički pravilan prikaz poruka
        private string GetGuestWord(int count)
        {
            if (count == 1) return "osobu";
            if (count <= 4) return "osobe";
            return "osoba";
        }

        private string GetDayWord(int count)
        {
            if (count == 1) return "dan";
            return "dana";
        }

        private string GetAccommodationWord(int count)
        {
            if (count == 1) return "smeštaj";
            if (count <= 4) return "smeštaja";
            return "smeštaja";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}