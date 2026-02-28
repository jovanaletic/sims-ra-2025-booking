using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.Repository;
using BookingApp.Domain.Model;
using BookingApp.Services;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class CancelReservationViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationReservationRepository _reservationRepository;
        private readonly CancelledReservationRepository _cancelledReservationRepository;
        private readonly AccommodationReservationDTO _reservation;
        private string _cancellationReason = "";

        public AccommodationReservationDTO ReservationToCancel { get; }

        public string CancellationReason
        {
            get => _cancellationReason;
            set
            {
                if (_cancellationReason != value)
                {
                    _cancellationReason = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ReservationDetailsText
        {
            get
            {
                if (ReservationToCancel?.StartDate != null && ReservationToCancel?.EndDate != null)
                {
                    var startDate = ReservationToCancel.StartDate.Value;
                    var endDate = ReservationToCancel.EndDate.Value;
                    var duration = (endDate - startDate).Days;
                    return $"Vasa rezervacija traje {duration} dana.";
                }
                return "";
            }
        }

        public string CancellationRulesText
        {
            get
            {
                var cancellationDeadline = ReservationToCancel?.Accommodation?.CancellationDeadlineDays ?? 1;
                return $"Ova rezervacija se moze otkazati, jer se nalazi unutar dozvoljenog roka ({cancellationDeadline} dan" +
                       (cancellationDeadline == 1 ? " unapred)" : "a unapred)");
            }
        }

        public string CancellationStatusText
        {
            get
            {
                return CanCancelReservation ? "Moze se otkazati" : "Ne moze se otkazati";
            }
        }

        public bool CanCancelReservation
        {
            get
            {
                if (ReservationToCancel?.StartDate == null || ReservationToCancel?.Accommodation == null)
                    return false;

                var today = DateTime.Today;
                var startDate = ReservationToCancel.StartDate.Value.Date;
                var daysUntilStart = (startDate - today).TotalDays;
                var requiredDays = ReservationToCancel.Accommodation.CancellationDeadlineDays;

                return daysUntilStart >= requiredDays;
            }
        }

        public ICommand CancelReservationCommand { get; }

        public event Action<bool> CancellationCompleted;

        public CancelReservationViewModel(AccommodationReservationDTO reservation)
        {
            _reservation = reservation;
            ReservationToCancel = reservation;
            _reservationRepository = new AccommodationReservationRepository();
            _cancelledReservationRepository = new CancelledReservationRepository();

            CancelReservationCommand = new RelayCommand<object>(_ => CancelReservation(), _ => CanCancelReservation);
        }

        private void CancelReservation()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CancellationReason))
                {
                    MessageBox.Show("Molimo unesite razlog otkazivanja.", "Greska",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Da li ste sigurni da zelite da otkazete rezervaciju u smestaju \"{ReservationToCancel.Accommodation.Name}\"?",
                    "Potvrda otkazivanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Kreiraj zapis o otkazanoj rezervaciji
                    var cancelledReservation = new CancelledReservation(_reservation.ToAccommodationReservation(), CancellationReason);
                    _cancelledReservationRepository.Save(cancelledReservation);

                    // Obrisi originalnu rezervaciju iz baze
                    _reservationRepository.Delete(_reservation.ToAccommodationReservation());

                    // **NOVO: Pošalji obaveštenje vlasniku**
                    CancellationNotificationCache.AddCancellationNotification(ReservationToCancel, CancellationReason);

                    MessageBox.Show(
                        $"Rezervacija u smestaju \"{ReservationToCancel.Accommodation.Name}\" je uspesno otkazana.\n" +
                        $"Vlasnik je obavestjen o otkazivanju.",
                        "Rezervacija otkazana",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Vrati se na prethodnu stranicu
                    CancellationCompleted?.Invoke(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greska prilikom otkazivanja rezervacije: {ex.Message}",
                              "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}