using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System.Collections.Generic;
using System.Windows;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class AvailableTimeSlotsViewModel : INotifyPropertyChanged
    {
        private readonly ComplexTourRequestService _complexTourRequestService;
        private readonly int _guideId;
        private readonly ComplexTourPartDTO _tourPart;

       
        public event EventHandler<bool> RequestClose;

        public AvailableTimeSlotsViewModel(
            List<AvailableTimeSlotDTO> availableSlots,
            ComplexTourPartDTO tourPart,
            ComplexTourRequestService complexTourRequestService,
            int guideId)
        {
            _complexTourRequestService = complexTourRequestService;
            _guideId = guideId;
            _tourPart = tourPart;

            AvailableSlots = new ObservableCollection<AvailableTimeSlotDTO>(availableSlots);
            AcceptSlotCommand = new RelayCommand<object>(_ => AcceptSelectedSlot(), _ => CanAcceptSlot(_));
            CancelCommand = new RelayCommand<object>(_ => CloseWindow(false));
        }

        #region Properties

        private ObservableCollection<AvailableTimeSlotDTO> _availableSlots;
        public ObservableCollection<AvailableTimeSlotDTO> AvailableSlots
        {
            get => _availableSlots;
            set
            {
                if (_availableSlots != value)
                {
                    _availableSlots = value;
                    OnPropertyChanged();
                }
            }
        }

        private AvailableTimeSlotDTO _selectedSlot;
        public AvailableTimeSlotDTO SelectedSlot
        {
            get => _selectedSlot;
            set
            {
                if (_selectedSlot != value)
                {
                    _selectedSlot = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSlotSelected));
                }
            }
        }

        private bool _isProcessing;
        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                if (_isProcessing != value)
                {
                    _isProcessing = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSlotSelected => SelectedSlot != null;

        public ComplexTourPartDTO TourPart => _tourPart;

        public bool? DialogResult { get; set; }

        #endregion

        #region Commands

        public ICommand AcceptSlotCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        #region Methods

        private bool CanAcceptSlot(object parameter)
        {
            return SelectedSlot != null && !IsProcessing;
        }

        private void AcceptSelectedSlot()
        {
            if (SelectedSlot == null) return;

            try
            {
                IsProcessing = true;

                var result = _complexTourRequestService.AcceptTourPart(
                    _guideId,
                    _tourPart.Id,
                    SelectedSlot.Date);

                if (result)
                {
                    MessageBox.Show(
                        $"Uspešno ste prihvatili deo ture '{_tourPart.Description}' za datum {SelectedSlot.DateDisplay}.",
                        "Uspeh",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // ISPRAVKA: Eksplicitno zatvori prozor sa true rezultatom
                    CloseWindow(true);
                }
                else
                {
                    MessageBox.Show(
                        "Došlo je do greške pri prihvatanju dela ture. Molimo pokušajte ponovo.",
                        "Greška",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri prihvatanju dela ture: {ex.Message}",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        // DODAJ: Metoda za zatvaranje prozora
        private void CloseWindow(bool dialogResult)
        {
            DialogResult = dialogResult;
            RequestClose?.Invoke(this, dialogResult);
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        #endregion
    }
}