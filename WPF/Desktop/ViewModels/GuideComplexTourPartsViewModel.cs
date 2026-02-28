using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System.Linq;
using System.Windows;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class GuideComplexTourPartsViewModel : INotifyPropertyChanged
    {
        private readonly ComplexTourRequestService _complexTourRequestService;
        private readonly UserDTO _currentGuide;

        public GuideComplexTourPartsViewModel(ComplexTourRequestService complexTourRequestService, UserDTO currentGuide)
        {
            _complexTourRequestService = complexTourRequestService;
            _currentGuide = currentGuide ?? throw new ArgumentNullException(nameof(currentGuide));

            AvailableParts = new ObservableCollection<ComplexTourPartDTO>();

            LoadAvailablePartsCommand = new RelayCommand<object>(_ => LoadAvailableParts());
            RefreshCommand = new RelayCommand<object>(_ => LoadAvailableParts());

            ViewAvailableSlotsCommand = new RelayCommand<ComplexTourPartDTO>(ViewAvailableSlots);

            LoadAvailableParts();
        }



        private ObservableCollection<ComplexTourPartDTO> _availableParts;
        public ObservableCollection<ComplexTourPartDTO> AvailableParts
        {
            get => _availableParts;
            set
            {
                if (_availableParts != value)
                {
                    _availableParts = value;
                    OnPropertyChanged();
                }
            }
        }

        private ComplexTourPartDTO _selectedPart;
        public ComplexTourPartDTO SelectedPart
        {
            get => _selectedPart;
            set
            {
                if (_selectedPart != value)
                {
                    _selectedPart = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPartSelected));
                }
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsPartSelected => SelectedPart != null;




        public ICommand LoadAvailablePartsCommand { get; }
        public ICommand ViewAvailableSlotsCommand { get; }
        public ICommand RefreshCommand { get; }




        private void LoadAvailableParts()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Učitavam dostupne delove tura...";

                var availableParts = _complexTourRequestService.GetAvailablePartsForGuide(_currentGuide.Id);


                AvailableParts = new ObservableCollection<ComplexTourPartDTO>(availableParts);

                if (AvailableParts.Count == 0)
                {
                    StatusMessage = "Trenutno nema dostupnih delova tura za prihvatanje.";
                }
                else
                {
                    StatusMessage = $"Pronađeno je {AvailableParts.Count} dostupnih delova tura.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri učitavanju: {ex.Message}";
                MessageBox.Show($"Greška pri učitavanju dostupnih delova tura: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ViewAvailableSlots(ComplexTourPartDTO tourPart)
        {
            if (tourPart == null) return;
            if (!tourPart.CanGuideAccept)
            {
                MessageBox.Show(
                    "Već ste prihvatili jedan deo ove složene ture.\n\n" +
                    "Kako bi se pružila prilika i drugim vodičima, možete prihvatiti samo jedan deo po složenoj turi.",
                    "Ograničenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (!tourPart.HasAvailableSlots)
            {
                MessageBox.Show(
                    "Nema dostupnih termina za ovaj deo ture.\n\n" +
                    "Svi termini su zauzeti ili se preklapaju sa već prihvaćenim delovima.",
                    "Nema termina",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                var availableSlots = _complexTourRequestService.GetAvailableSlotsForGuidePart(_currentGuide.Id, tourPart.Id);

                if (availableSlots.Count == 0)
                {
                    MessageBox.Show("Nema dostupnih termina za ovaj deo ture.",
                        "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var availableSlotsWindow = new Views.AvailableTimeSlotsWindow(
                    availableSlots, tourPart, _complexTourRequestService, _currentGuide.Id);

                var dialogResult = availableSlotsWindow.ShowDialog();

                if (dialogResult == true)
                {
                    try
                    {
                        _complexTourRequestService.RefreshDataFromFile();
                    }
                    catch (Exception refreshEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Refresh greška: {refreshEx.Message}");
                    }

                    LoadAvailableParts();
                    StatusMessage = "Uspešno ste prihvatili deo ture!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju dostupnih termina: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    }
}