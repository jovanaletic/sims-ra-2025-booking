using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.Views;
using BookingApp.WPF.Utils.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class GuestRatingFormViewModel : INotifyPropertyChanged
    {
        private readonly GuestRatingService _guestRatingService;
        private GuestRatingDTO _ratingDTO;

        // Dialog properties
        private bool _isDialogVisible;
        private string _dialogTitle;
        private string _dialogMessage;

        public GuestRatingDTO RatingDTO
        {
            get => _ratingDTO;
            set
            {
                if (_ratingDTO != value)
                {
                    _ratingDTO = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsDialogVisible
        {
            get => _isDialogVisible;
            set
            {
                _isDialogVisible = value;
                OnPropertyChanged();
            }
        }

        public string DialogTitle
        {
            get => _dialogTitle;
            set
            {
                _dialogTitle = value;
                OnPropertyChanged();
            }
        }

        public string DialogMessage
        {
            get => _dialogMessage;
            set
            {
                _dialogMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CloseDialogCommand { get; }

        // Event koji obaveštava da je ocena sačuvana
        public event Action<AccommodationReservationDTO> RatingSaved;

        public GuestRatingFormViewModel(AccommodationReservationDTO reservationDTO)
        {
            var ratingRepo = new GuestRatingRepository(new AccommodationReservationRepository());
            _guestRatingService = new GuestRatingService(ratingRepo);

            RatingDTO = new GuestRatingDTO
            {
                Reservation = reservationDTO,
                Cleanliness = 5,
                RulesRespect = 5
            };

            SaveCommand = new RelayCommand<object>(_ => Save());
            CancelCommand = new RelayCommand<object>(_ => Cancel());
            CloseDialogCommand = new RelayCommand<object>(_ => CloseDialog());
        }

        private void Save()
        {
            if (RatingDTO.Cleanliness < 1 || RatingDTO.Cleanliness > 5 ||
                RatingDTO.RulesRespect < 1 || RatingDTO.RulesRespect > 5)
            {
                ShowDialog("Greška", "Ocene moraju biti brojevi od 1 do 5.");
                return;
            }

            _guestRatingService.SaveRating(RatingDTO);

            ShowDialog("Uspeh", "Ocena uspešno sačuvana.");
        }

        private void ShowDialog(string title, string message)
        {
            DialogTitle = title;
            DialogMessage = message;
            IsDialogVisible = true;
        }

        private void CloseDialog()
        {
            IsDialogVisible = false;

            // Ako je bila uspešna registracija, izvrši dodatne akcije
            if (DialogTitle == "Uspeh")
            {
                RatingSaved?.Invoke(RatingDTO.Reservation);
                GoBack();
            }
        }

        private void Cancel()
        {
            GoBack();
        }

        private void GoBack()
        {
            var currentWindow = System.Windows.Application.Current.MainWindow;
            if (currentWindow is MainMobileWindow mainWin)
            {
                mainWin.MainFrame.GoBack();
                return;
            }

            foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
            {
                if (window is MainMobileWindow mobileWindow && window.IsActive)
                {
                    mobileWindow.MainFrame.GoBack();
                    return;
                }
            }

            foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
            {
                if (window is MainMobileWindow mobileWindow)
                {
                    mobileWindow.MainFrame.GoBack();
                    return;
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}