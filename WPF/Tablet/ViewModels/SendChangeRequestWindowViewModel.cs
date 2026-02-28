using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.Domain.Model;
using BookingApp.WPF.Utils.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class SendChangeRequestViewModel : INotifyPropertyChanged
    {
        private readonly ReservationChangeRequestService _service;
        private readonly AccommodationReservationDTO _reservationDTO;
        private DateTime? _newStartDate;
        private DateTime? _newEndDate;

        public string AccommodationName { get; }
        public string OldDates { get; }

        public DateTime? NewStartDate
        {
            get => _newStartDate;
            set { _newStartDate = value; OnPropertyChanged(); }
        }

        public DateTime? NewEndDate
        {
            get => _newEndDate;
            set { _newEndDate = value; OnPropertyChanged(); }
        }

        public ICommand SendRequestCommand { get; }

        // Event za prosleđivanje DTO nazad (koristi ga GuestReservationsPage da doda zahtev)
        public event EventHandler<ReservationChangeRequestDTO> RequestSaved;
        public event Action ShowSuccessDialog;

        public SendChangeRequestViewModel(AccommodationReservationDTO reservationDTO)
        {
            _reservationDTO = reservationDTO;
            _service = new ReservationChangeRequestService(new ReservationChangeRequestRepository());
            AccommodationName = reservationDTO.Accommodation.Name;
            OldDates = $"{reservationDTO.StartDate:dd-MM-yyyy} - {reservationDTO.EndDate:dd-MM-yyyy}";
            SendRequestCommand = new RelayCommand<object>(SendRequest);
        }

        private void SendRequest(object obj)
        {
            // Validacija da su datumi izabrani
            if (NewStartDate == null || NewEndDate == null)
            {
                MessageBox.Show("Molimo izaberite nove datume.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validacija da datumi nisu u prošlosti
            var today = DateTime.Today;
            if (NewStartDate.Value.Date < today)
            {
                MessageBox.Show("Početni datum ne može biti u prošlosti.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NewEndDate.Value.Date < today)
            {
                MessageBox.Show("Krajnji datum ne može biti u prošlosti.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validacija da je krajnji datum posle početnog
            if (NewEndDate.Value.Date <= NewStartDate.Value.Date)
            {
                MessageBox.Show("Krajnji datum mora biti posle početnog datuma.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var requestDTO = new ReservationChangeRequestDTO
            {
                Reservation = _reservationDTO,
                OldStartDate = DateOnly.FromDateTime(_reservationDTO.StartDate.Value),
                OldEndDate = DateOnly.FromDateTime(_reservationDTO.EndDate.Value),
                NewStartDate = DateOnly.FromDateTime(NewStartDate.Value),
                NewEndDate = DateOnly.FromDateTime(NewEndDate.Value),
                Status = RequestStatus.U_PROCESU,
                OwnerComment = ""
            };

            var savedRequest = _service.Save(requestDTO);
            RequestSaved?.Invoke(this, savedRequest);

            // Add notification for the guest
            var message = $"Vaš zahtev za pomeranje rezervacije smeštaja '{AccommodationName}' je uspešno poslat vlasniku. Čeka se odgovor.";
            GuestNotificationService.AddNotification(_reservationDTO.Guest.Id, message, DateTime.Now);

            // Show custom dialog instead of MessageBox
            ShowSuccessDialog?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}