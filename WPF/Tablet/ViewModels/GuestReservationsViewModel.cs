using BookingApp.Repository;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.WPF.Utils.PdfGeneration;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;
using System.Linq;
using System.Collections.Generic;
using OxyPlot;
using OxyPlot.Series;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public enum ReservationViewType
    {
        Active,
        Finished,
        ChangeRequests
    }

    public class GuestReservationsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<AccommodationReservationDTO> _activeReservations;
        private ObservableCollection<AccommodationReservationDTO> _finishedReservations;
        private ObservableCollection<ReservationChangeRequestDTO> _changeRequests;
        private ReservationViewType _currentViewType = ReservationViewType.Active;
        private bool _isRatingDialogVisible = false;
        private bool _isReportDialogVisible = false;
        private PlotModel _pieChartModel;

        public ObservableCollection<AccommodationReservationDTO> ActiveReservations
        {
            get => _activeReservations;
            set { _activeReservations = value; OnPropertyChanged(); UpdatePieChart(); }
        }

        public ObservableCollection<AccommodationReservationDTO> FinishedReservations
        {
            get => _finishedReservations;
            set { _finishedReservations = value; OnPropertyChanged(); UpdatePieChart(); }
        }

        public ObservableCollection<ReservationChangeRequestDTO> ChangeRequests
        {
            get => _changeRequests;
            set { _changeRequests = value; OnPropertyChanged(); }
        }

        public PlotModel PieChartModel
        {
            get => _pieChartModel;
            set { _pieChartModel = value; OnPropertyChanged(); }
        }

        public ReservationViewType CurrentViewType
        {
            get => _currentViewType;
            set
            {
                _currentViewType = value;
                OnPropertyChanged();
                UpdateVisibility();
                UpdateButtonStates();
                UpdateCurrentSectionTitle();
            }
        }

        public bool IsRatingDialogVisible
        {
            get => _isRatingDialogVisible;
            set
            {
                _isRatingDialogVisible = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsRatingDialogVisibleVis));
            }
        }

        public Visibility IsRatingDialogVisibleVis =>
            IsRatingDialogVisible ? Visibility.Visible : Visibility.Collapsed;

        public bool IsReportDialogVisible
        {
            get => _isReportDialogVisible;
            set
            {
                _isReportDialogVisible = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsReportDialogVisibleVis));
            }
        }

        public Visibility IsReportDialogVisibleVis =>
            IsReportDialogVisible ? Visibility.Visible : Visibility.Collapsed;

        // Visibility properties
        public Visibility IsActiveReservationsVisible =>
            CurrentViewType == ReservationViewType.Active ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsFinishedReservationsVisible =>
            CurrentViewType == ReservationViewType.Finished ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsChangeRequestsVisible =>
            CurrentViewType == ReservationViewType.ChangeRequests ? Visibility.Visible : Visibility.Collapsed;

        // Button styling properties
        private const string ActiveButtonColor = "LightBlue";
        private const string InactiveButtonColor = "White";
        private const string ActiveTextColor = "White";
        private const string InactiveTextColor = "Black";

        public string ActiveButtonBackground =>
            CurrentViewType == ReservationViewType.Active ? ActiveButtonColor : InactiveButtonColor;

        public string ActiveButtonForeground =>
            CurrentViewType == ReservationViewType.Active ? ActiveTextColor : InactiveTextColor;

        public string FinishedButtonBackground =>
            CurrentViewType == ReservationViewType.Finished ? ActiveButtonColor : InactiveButtonColor;

        public string FinishedButtonForeground =>
            CurrentViewType == ReservationViewType.Finished ? ActiveTextColor : InactiveTextColor;

        public string ChangeRequestsButtonBackground =>
            CurrentViewType == ReservationViewType.ChangeRequests ? ActiveButtonColor : InactiveButtonColor;

        public string ChangeRequestsButtonForeground =>
            CurrentViewType == ReservationViewType.ChangeRequests ? ActiveTextColor : InactiveTextColor;

        // Current section title
        private string _currentSectionTitle = "Aktivne rezervacije";
        public string CurrentSectionTitle
        {
            get => _currentSectionTitle;
            set { _currentSectionTitle = value; OnPropertyChanged(); }
        }

        private readonly UserDTO _guest;
        private readonly GuestReservationsService _service;

        public ICommand RateCommand { get; }
        public ICommand MoveReservationCommand { get; }
        public ICommand CancelReservationCommand { get; }
        public ICommand ShowActiveReservationsCommand { get; }
        public ICommand ShowFinishedReservationsCommand { get; }
        public ICommand ShowChangeRequestsCommand { get; }
        public ICommand CloseRatingDialogCommand { get; }
        public ICommand ShowReportDialogCommand { get; }
        public ICommand CloseReportDialogCommand { get; }
        public ICommand GenerateScheduledReportCommand { get; }
        public ICommand GenerateCancelledReportCommand { get; }

        public event Action<AccommodationReservationDTO> RequestOpenRatingDialog;
        public event Action<AccommodationReservationDTO> RequestOpenMoveDialog;
        public event Action<AccommodationReservationDTO> RequestOpenCancelDialog;

        public GuestReservationsViewModel(UserDTO guest)
        {
            _guest = guest;
            _service = new GuestReservationsService(
                new AccommodationReservationRepository(),
                new ReservationChangeRequestRepository());

            LoadReservations();
            LoadChangeRequests();
            UpdatePieChart();

            RateCommand = new RelayCommand<AccommodationReservationDTO>(RateReservation);
            MoveReservationCommand = new RelayCommand<AccommodationReservationDTO>(MoveReservation);
            CancelReservationCommand = new RelayCommand<AccommodationReservationDTO>(CancelReservation);
            CloseRatingDialogCommand = new RelayCommand<object>(_ => IsRatingDialogVisible = false);

            ShowActiveReservationsCommand = new RelayCommand<object>(_ => CurrentViewType = ReservationViewType.Active);
            ShowFinishedReservationsCommand = new RelayCommand<object>(_ => CurrentViewType = ReservationViewType.Finished);
            ShowChangeRequestsCommand = new RelayCommand<object>(_ => CurrentViewType = ReservationViewType.ChangeRequests);

            ShowReportDialogCommand = new RelayCommand<object>(_ => IsReportDialogVisible = true);
            CloseReportDialogCommand = new RelayCommand<object>(_ => IsReportDialogVisible = false);
            GenerateScheduledReportCommand = new RelayCommand<object>(_ => GenerateScheduledReport());
            GenerateCancelledReportCommand = new RelayCommand<object>(_ => GenerateCancelledReport());

            CurrentViewType = ReservationViewType.Active;
        }

        private void UpdatePieChart()
        {
            var model = new PlotModel { Title = "Moje rezervacije:" };

            int scheduledCount = (ActiveReservations?.Count ?? 0) + (FinishedReservations?.Count ?? 0);
            int cancelledCount = GetCancelledReservationsCount();

            if (scheduledCount == 0 && cancelledCount == 0)
            {
                PieChartModel = model;
                return;
            }

            var pieSeries = new PieSeries
            {
                StrokeThickness = 2.0,
                InsideLabelPosition = 0.8,
                AngleSpan = 360,
                StartAngle = 0
            };

            if (scheduledCount > 0)
            {
                pieSeries.Slices.Add(new PieSlice("Zakazane", scheduledCount) { Fill = OxyColor.FromRgb(76, 175, 80) });
            }

            if (cancelledCount > 0)
            {
                pieSeries.Slices.Add(new PieSlice("Otkazane", cancelledCount) { Fill = OxyColor.FromRgb(244, 67, 54) });
            }

            model.Series.Add(pieSeries);
            PieChartModel = model;
        }

        private int GetCancelledReservationsCount()
        {
            // Simulacija - trebalo bi da pozovete pravi servis za otkazane rezervacije
            // return _service.GetCancelledReservationsForGuest(_guest.Id).Count;

            // Privremeno simuliramo sa nekim brojem
            Random random = new Random();
            return random.Next(1, Math.Max(2, ((ActiveReservations?.Count ?? 0) + (FinishedReservations?.Count ?? 0)) / 2));
        }

        private void LoadReservations()
        {
            ActiveReservations = new ObservableCollection<AccommodationReservationDTO>(
                _service.GetActiveReservationsForGuest(_guest.Id));
            FinishedReservations = new ObservableCollection<AccommodationReservationDTO>(
                _service.GetFinishedReservationsForGuest(_guest.Id));
        }

        private void LoadChangeRequests()
        {
            var requests = _service.GetChangeRequestsForGuest(_guest.Id);
            ChangeRequests = new ObservableCollection<ReservationChangeRequestDTO>(requests);
        }

        private void UpdateVisibility()
        {
            OnPropertyChanged(nameof(IsActiveReservationsVisible));
            OnPropertyChanged(nameof(IsFinishedReservationsVisible));
            OnPropertyChanged(nameof(IsChangeRequestsVisible));
        }

        private void UpdateButtonStates()
        {
            OnPropertyChanged(nameof(ActiveButtonBackground));
            OnPropertyChanged(nameof(ActiveButtonForeground));
            OnPropertyChanged(nameof(FinishedButtonBackground));
            OnPropertyChanged(nameof(FinishedButtonForeground));
            OnPropertyChanged(nameof(ChangeRequestsButtonBackground));
            OnPropertyChanged(nameof(ChangeRequestsButtonForeground));
        }

        private void UpdateCurrentSectionTitle()
        {
            CurrentSectionTitle = CurrentViewType switch
            {
                ReservationViewType.Active => "Aktivne rezervacije",
                ReservationViewType.Finished => "Zavrsene rezervacije",
                ReservationViewType.ChangeRequests => "Zahtevi za pomeranje rezervacije",
                _ => "Aktivne rezervacije"
            };
        }

        private void RateReservation(AccommodationReservationDTO reservation)
        {
            if (!_service.CanRateReservation(reservation))
            {
                IsRatingDialogVisible = true;
                return;
            }
            RequestOpenRatingDialog?.Invoke(reservation);
        }

        private void CancelReservation(AccommodationReservationDTO reservation) =>
            RequestOpenCancelDialog?.Invoke(reservation);

        public void RefreshReservations()
        {
            LoadReservations();
            LoadChangeRequests();
        }

        public void AddNewChangeRequest(ReservationChangeRequestDTO newRequest) =>
            ChangeRequests.Add(newRequest);

        private void MoveReservation(AccommodationReservationDTO reservationDTO) =>
            RequestOpenMoveDialog?.Invoke(reservationDTO);

        private void GenerateScheduledReport()
        {
            try
            {
                IsReportDialogVisible = false;
                GuestReservationsPdfGenerator.GenerateScheduledReservationsPdf(
                    _guest,
                    ActiveReservations.ToList(),
                    FinishedReservations.ToList()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greska pri generisanju izvestaja o zakazanim rezervacijama:\n{ex.Message}",
                    "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateCancelledReport()
        {
            try
            {
                IsReportDialogVisible = false;
                GuestReservationsPdfGenerator.GenerateCancelledReservationsPdf(_guest);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greska pri generisanju izvestaja o otkazanim rezervacijama:\n{ex.Message}",
                    "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}