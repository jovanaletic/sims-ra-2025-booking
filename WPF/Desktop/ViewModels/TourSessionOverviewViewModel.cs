using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Domain.Model;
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
    public class TourSessionOverviewViewModel : INotifyPropertyChanged
    {
        private readonly TourSessionService _tourSessionService;
        private UserDTO _currentGuide;
        private TourSessionDTO _activeSession;
        private TourDTO _selectedTour;
        private TouristDTO _selectedGuest;
        private string _activeTourName = "Nema aktivne ture";
        private string _currentKeyPointText = "";
        public ObservableCollection<TourDTO> TodayTours { get; set; }
        public ObservableCollection<TouristDTO> GuestsToAdd { get; set; }
        public ObservableCollection<PresentTouristInfo> PresentTourists { get; set; }
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(); }
        }
        public TouristDTO SelectedGuest
        {
            get => _selectedGuest;
            set { _selectedGuest = value; OnPropertyChanged(); }
        }
        public string ActiveTourName
        {
            get => _activeTourName;
            set { _activeTourName = value; OnPropertyChanged(); }
        }
        public string CurrentKeyPointText
        {
            get => _currentKeyPointText;
            set { _currentKeyPointText = value; OnPropertyChanged(); }
        }
        public ICommand StartTourCommand { get; }
        public ICommand MarkNextKeyPointCommand { get; }
        public ICommand AddPresentTouristCommand { get; }
        public ICommand EndTourCommand { get; }

        public TourSessionOverviewViewModel(UserDTO currentGuide)
        {
            _currentGuide = currentGuide ?? throw new ArgumentNullException(nameof(currentGuide));

            _tourSessionService = new TourSessionService(
                new Repository.TourRepository(),
                new Repository.TourSessionRepository(),
                new Repository.TouristRepository(),
                new Repository.TourGuestRepository(),
                new Repository.TourReservationRepository()
            );

            TodayTours = new ObservableCollection<TourDTO>();
            GuestsToAdd = new ObservableCollection<TouristDTO>();
            PresentTourists = new ObservableCollection<PresentTouristInfo>();

      
            StartTourCommand = new RelayCommand<object>(_ => StartTour());
            MarkNextKeyPointCommand = new RelayCommand<object>(_ => MarkNextKeyPoint());
            AddPresentTouristCommand = new RelayCommand<object>(_ => AddPresentTourist());
            EndTourCommand = new RelayCommand<object>(_ => EndTour());

            LoadTodayTours();
            LoadActiveSession();
        }

        private void LoadTodayTours()
        {
            TodayTours.Clear();
            var tours = _tourSessionService.GetTodayAvailableTours(_currentGuide.Id);
            foreach (var t in tours) TodayTours.Add(t);
        }

        private void LoadActiveSession()
        {
            var allTours = _tourSessionService.GetToursByGuide(_currentGuide.Id)
                                              .Select(t => new TourDTO(t)).ToList();

            var sessionModel = _tourSessionService.GetActiveSession(_currentGuide.Id,allTours.Select(t => t.ToTour()).ToList());

            if (sessionModel == null)
            {
                ActiveTourName = "Nema aktivne ture";
                CurrentKeyPointText = "";
                PresentTourists.Clear();
                GuestsToAdd.Clear();
                _activeSession = null;
                return;
            }

            _activeSession = new TourSessionDTO(sessionModel);
            var tour = allTours.FirstOrDefault(t => t.Id == _activeSession.TourId);
            ActiveTourName = tour?.Name ?? "Nepoznata tura";

            if (_activeSession.CurrentKeyPointId == 0 && tour.KeyPoints.Any())
            {
                _activeSession.CurrentKeyPointId = tour.KeyPoints.First().Id;
            }

            CurrentKeyPointText = tour?.KeyPoints.FirstOrDefault(kp => kp.Id == _activeSession.CurrentKeyPointId)?.Name  ?? "(nema)";
            PresentTourists.Clear();
            foreach (var id in _activeSession.PresentTouristIds)
            {
                var info = GetPresentTouristInfo(id, tour);
                if (info != null) PresentTourists.Add(info);
            }
            LoadGuestsToAdd(_tourSessionService.GetReservations()
                                               .Where(r => r.TourId == _activeSession.TourId)
                                               .ToList());
        }
        private PresentTouristInfo GetPresentTouristInfo(int id, TourDTO tour)
        {
            return _tourSessionService.GetPresentTouristInfo(id, tour, _activeSession);
        }

        private void LoadGuestsToAdd(System.Collections.Generic.List<TourReservation> reservations)
        {
            GuestsToAdd.Clear();
            var candidates = _tourSessionService.GetGuestsToAdd(reservations, _activeSession);
            if (!candidates.Any()) return;
            candidates.Insert(0, new TouristDTO { Name = "-- Izaberite gosta --", Id = -1 });
            foreach (var c in candidates) GuestsToAdd.Add(c);

            if (GuestsToAdd.Any())
                SelectedGuest = GuestsToAdd.First();
        }

        private void StartTour()
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("Izaberite turu sa liste.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                var tourModel = _tourSessionService.GetToursByGuide(_currentGuide.Id).FirstOrDefault(t => t.Id == SelectedTour.Id);
                _tourSessionService.StartSession(tourModel);
                MessageBox.Show("Tura je započeta.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadTodayTours();
                LoadActiveSession();
                SelectedTour = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkNextKeyPoint()
        {
            if (_activeSession == null)
            {
                MessageBox.Show("Nema aktivne ture.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = _tourSessionService.MarkNextKeyPoint(_currentGuide, _activeSession);
            MessageBox.Show(result.Message, "Informacija", MessageBoxButton.OK, result.Icon);
            if (result.Success)
            {
                LoadActiveSession();
                LoadTodayTours();
            }
        }
        private void AddPresentTourist()
        {
            if (_activeSession == null || SelectedGuest == null || SelectedGuest.Id == -1)
            {
                MessageBox.Show("Izaberite gosta iz liste.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                _tourSessionService.AddTouristToActiveSessionFull(_currentGuide.Id, _activeSession.TourId, SelectedGuest.Id, _activeSession);
                MessageBox.Show("Gost je dodat kao prisutan.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadActiveSession();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void EndTour()
        {
            if (_activeSession == null)
            {
                MessageBox.Show("Nema aktivne ture.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Da li ste sigurni da želite da završite turu?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            try
            {
                var sessionModel = _tourSessionService.GetSessionsByGuide(_currentGuide.Id)
                                                      .FirstOrDefault(s => s.TourId == _activeSession.TourId && s.EndedAt == null)
                                                      ?? throw new Exception("Nema aktivne sesije.");
                _tourSessionService.EndSession(sessionModel);
                _activeSession = null;

                LoadTodayTours();
                LoadActiveSession();
                MessageBox.Show("Tura je završena.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public class PresentTouristInfo
        {
            public string Name { get; set; }
            public string JoinedKeyPointName { get; set; }
        }
    }
}
