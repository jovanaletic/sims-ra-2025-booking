using BookingApp.Services.DTO;
using BookingApp.Services;
using BookingApp.Repository;
using BookingApp.Domain.Model;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class OwnerRequestsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ReservationChangeRequestDTO> Requests { get; set; }

        private ReservationChangeRequestDTO _selectedRequest;
        public ReservationChangeRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
            }
        }

        private bool _isCommentDialogVisible;
        public bool IsCommentDialogVisible
        {
            get => _isCommentDialogVisible;
            set
            {
                _isCommentDialogVisible = value;
                OnPropertyChanged();
            }
        }

        private string _commentText;
        public string CommentText
        {
            get => _commentText;
            set
            {
                _commentText = value;
                OnPropertyChanged();
            }
        }

        private string _dialogTitle;
        public string DialogTitle
        {
            get => _dialogTitle;
            set
            {
                _dialogTitle = value;
                OnPropertyChanged();
            }
        }

        private string _dialogPrompt;
        public string DialogPrompt
        {
            get => _dialogPrompt;
            set
            {
                _dialogPrompt = value;
                OnPropertyChanged();
            }
        }

        private string _confirmButtonText;
        public string ConfirmButtonText
        {
            get => _confirmButtonText;
            set
            {
                _confirmButtonText = value;
                OnPropertyChanged();
            }
        }

        private bool _isAcceptMode;
        public bool IsAcceptMode
        {
            get => _isAcceptMode;
            set
            {
                _isAcceptMode = value;
                OnPropertyChanged();
            }
        }

        // Result dialog properties
        private bool _isResultDialogVisible;
        private string _resultDialogTitle;
        private string _resultDialogMessage;

        public bool IsResultDialogVisible
        {
            get => _isResultDialogVisible;
            set
            {
                _isResultDialogVisible = value;
                OnPropertyChanged();
            }
        }

        public string ResultDialogTitle
        {
            get => _resultDialogTitle;
            set
            {
                _resultDialogTitle = value;
                OnPropertyChanged();
            }
        }

        public string ResultDialogMessage
        {
            get => _resultDialogMessage;
            set
            {
                _resultDialogMessage = value;
                OnPropertyChanged();
            }
        }

        private readonly UserDTO _owner;
        private readonly ReservationChangeRequestService _requestService;
        private readonly AccommodationReservationService _reservationService;

        public ICommand AcceptCommand { get; }
        public ICommand RejectCommand { get; }
        public ICommand ConfirmCommentCommand { get; }
        public ICommand CancelCommentCommand { get; }
        public ICommand CloseResultDialogCommand { get; }

        public OwnerRequestsViewModel(UserDTO owner)
        {
            _owner = owner;

            _requestService = new ReservationChangeRequestService(new ReservationChangeRequestRepository());
            _reservationService = new AccommodationReservationService(new AccommodationReservationRepository());

            LoadRequests();

            AcceptCommand = new RelayCommand<object>(_ => ShowAcceptDialog(), _ => SelectedRequest != null);
            RejectCommand = new RelayCommand<object>(_ => ShowRejectDialog(), _ => SelectedRequest != null);
            ConfirmCommentCommand = new RelayCommand<object>(_ => ConfirmComment());
            CancelCommentCommand = new RelayCommand<object>(_ => CancelComment());
            CloseResultDialogCommand = new RelayCommand<object>(_ => CloseResultDialog());
        }

        private void LoadRequests()
        {
            var dtos = _requestService.GetAll()
                .Where(r => IsOwnedByCurrentOwner(r))
                .Select(dto =>
                {
                    if (dto.Reservation?.Accommodation != null)
                    {
                        dto.AvailabilityInfo = CheckAvailability(dto);
                    }
                    return dto;
                })
                .ToList();

            Requests = new ObservableCollection<ReservationChangeRequestDTO>(dtos);
            OnPropertyChanged(nameof(Requests));
        }

        private string CheckAvailability(ReservationChangeRequestDTO dto)
        {
            var allReservations = _reservationService.GetByAccommodationId(dto.Reservation.Accommodation.Id);
            var monthAgo = DateTime.Now.AddMonths(-1);

            bool zauzeto = allReservations.Any(r =>
                r.Id != dto.Reservation.Id &&
                r.StartDate >= monthAgo &&
                r.StartDate < dto.NewEndDate.ToDateTime(TimeOnly.MinValue) &&
                r.EndDate > dto.NewStartDate.ToDateTime(TimeOnly.MinValue));

            return zauzeto ? "Novi datumi su zauzeti!" : "Novi datumi su slobodni";
        }

        private bool IsOwnedByCurrentOwner(ReservationChangeRequestDTO r)
        {
            return r.Reservation?.Accommodation?.Owner?.Id == _owner.Id;
        }

        private void ShowAcceptDialog()
        {
            if (SelectedRequest == null) return;

            IsAcceptMode = true;
            DialogTitle = "Prihvatanje zahteva";
            DialogPrompt = "Unesite komentar za gosta (opciono):";
            ConfirmButtonText = "Prihvati zahtev";
            CommentText = "Vaš zahtev je odobren. Hvala na razumevanju!";
            IsCommentDialogVisible = true;
        }

        private void ShowRejectDialog()
        {
            if (SelectedRequest == null) return;

            IsAcceptMode = false;
            DialogTitle = "Razlog odbijanja rezervacije";
            DialogPrompt = "Unesite razlog:";
            ConfirmButtonText = "Odbij zahtev";
            CommentText = "Nazalost, u izabranom periodu imamo zakazanu veoma bitnu konferenciju.";
            IsCommentDialogVisible = true;
        }

        private void ConfirmComment()
        {
            if (SelectedRequest == null) return;

            if (IsAcceptMode)
            {
                // Prihvatanje zahteva
                SelectedRequest.Status = RequestStatus.PRIHVACENA;
                SelectedRequest.OwnerComment = string.IsNullOrWhiteSpace(CommentText) ? "" : CommentText.Trim();
                _requestService.Update(SelectedRequest);

                var reservation = SelectedRequest.Reservation;
                reservation.StartDate = SelectedRequest.NewStartDate.ToDateTime(TimeOnly.MinValue);
                reservation.EndDate = SelectedRequest.NewEndDate.ToDateTime(TimeOnly.MinValue);
                _reservationService.Update(reservation);

                // POŠALJI OBAVEŠTENJE GOSTU
                GuestNotificationService.NotifyRequestStatusChange(SelectedRequest);

                ShowResultDialog("Uspešno", "Zahtev prihvaćen i rezervacija ažurirana.");
            }
            else
            {
                // Odbijanje zahteva - ovde komentar mora biti obavezan
                if (string.IsNullOrWhiteSpace(CommentText))
                {
                    ShowResultDialog("Greška", "Morate uneti razlog odbijanja.");
                    return;
                }

                SelectedRequest.Status = RequestStatus.ODBIJENA;
                SelectedRequest.OwnerComment = CommentText.Trim();
                _requestService.Update(SelectedRequest);

                // POŠALJI OBAVEŠTENJE GOSTU
                GuestNotificationService.NotifyRequestStatusChange(SelectedRequest);

                ShowResultDialog("Uspešno", "Zahtev odbijen.");
            }

            IsCommentDialogVisible = false;
            CommentText = string.Empty;
        }

        private void ShowResultDialog(string title, string message)
        {
            ResultDialogTitle = title;
            ResultDialogMessage = message;
            IsResultDialogVisible = true;
        }

        private void CloseResultDialog()
        {
            IsResultDialogVisible = false;
            RefreshUI();
        }

        private void CancelComment()
        {
            IsCommentDialogVisible = false;
            CommentText = string.Empty;
        }

        private void RefreshUI()
        {
            Requests.Clear();
            var filtered = _requestService.GetAll()
                .Where(r => r.Reservation?.Accommodation?.Owner?.Id == _owner.Id)
                .Select(dto =>
                {
                    if (dto.Reservation?.Accommodation != null)
                    {
                        var allReservations = _reservationService.GetByAccommodationId(dto.Reservation.Accommodation.Id);
                        var monthAgo = DateTime.Now.AddMonths(-1);

                        bool zauzeto = allReservations.Any(res => OverlapsWith(res, dto, monthAgo));

                        dto.AvailabilityInfo = zauzeto
                            ? "Novi datumi su zauzeti!"
                            : "Novi datumi su slobodni";
                    }
                    return dto;
                });

            foreach (var r in filtered)
                Requests.Add(r);
        }

        private bool OverlapsWith(AccommodationReservationDTO res, ReservationChangeRequestDTO dto, DateTime monthAgo)
        {
            return res.Id != dto.Reservation.Id
                && res.StartDate >= monthAgo
                && res.StartDate < dto.NewEndDate.ToDateTime(TimeOnly.MinValue)
                && res.EndDate > dto.NewStartDate.ToDateTime(TimeOnly.MinValue);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}