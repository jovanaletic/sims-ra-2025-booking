using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class AccommodationFormViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationService _accommodationService;
        private readonly UserDTO _currentOwner;

        public AccommodationDTO CurrentAccommodation { get; set; } = new AccommodationDTO();
        public ObservableCollection<string> SelectedImagePaths { get; set; } = new ObservableCollection<string>();
        public List<AccommodationType> AccommodationTypes { get; set; }

        // Dialog properties
        private bool _isDialogVisible;
        private string _dialogTitle;
        private string _dialogMessage;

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

        private AccommodationType _selectedType;
        public AccommodationType SelectedType
        {
            get => _selectedType;
            set { _selectedType = value; OnPropertyChanged(); }
        }

        public string GuestsFilter
        {
            get => CurrentAccommodation.MaxGuests.ToString();
            set
            {
                if (int.TryParse(value, out int result))
                    CurrentAccommodation.MaxGuests = result;
                OnPropertyChanged(nameof(GuestsFilter));
            }
        }

        public string DaysFilter
        {
            get => CurrentAccommodation.MinReservationDays.ToString();
            set
            {
                if (int.TryParse(value, out int result))
                    CurrentAccommodation.MinReservationDays = result;
                OnPropertyChanged(nameof(DaysFilter));
            }
        }

        public string CancellationFilter
        {
            get => CurrentAccommodation.CancellationDeadlineDays.ToString();
            set
            {
                if (int.TryParse(value, out int result))
                    CurrentAccommodation.CancellationDeadlineDays = result;
                OnPropertyChanged(nameof(CancellationFilter));
            }
        }

        public Action RequestImagePickerOpen;

        // --- Komande ---
        public ICommand OpenImagePickerCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand CloseDialogCommand { get; }

        public ICommand RemoveImageCommand => new RelayCommand<string>(path =>
        {
            if (SelectedImagePaths.Contains(path))
                SelectedImagePaths.Remove(path);
        });

        public ICommand IncrementGuestsCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.MaxGuests++;
            OnPropertyChanged(nameof(GuestsFilter));
        });

        public ICommand DecrementGuestsCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.MaxGuests = Math.Max(1, CurrentAccommodation.MaxGuests - 1);
            OnPropertyChanged(nameof(GuestsFilter));
        });

        public ICommand IncrementDaysCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.MinReservationDays++;
            OnPropertyChanged(nameof(DaysFilter));
        });

        public ICommand DecrementDaysCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.MinReservationDays = Math.Max(1, CurrentAccommodation.MinReservationDays - 1);
            OnPropertyChanged(nameof(DaysFilter));
        });

        public ICommand IncrementCancellationCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.CancellationDeadlineDays++;
            OnPropertyChanged(nameof(CancellationFilter));
        });

        public ICommand DecrementCancellationCommand => new RelayCommand<object>(_ =>
        {
            CurrentAccommodation.CancellationDeadlineDays = Math.Max(0, CurrentAccommodation.CancellationDeadlineDays - 1);
            OnPropertyChanged(nameof(CancellationFilter));
        });

        public AccommodationFormViewModel(UserDTO owner)
        {
            _currentOwner = owner;

            _accommodationService = new AccommodationService(
                new AccommodationRepository(),
                new LocationRepository(),
                new ImageRepository()
            );

            AccommodationTypes = Enum.GetValues(typeof(AccommodationType)).Cast<AccommodationType>().ToList();
            SelectedType = AccommodationTypes.First();

            CurrentAccommodation.Owner = _currentOwner;
            CurrentAccommodation.Location = new LocationDTO();

            PrepareImagesForDialog();

            // inicijalizacija komandi
            RegisterCommand = new RelayCommand<object>(_ => Register());
            CancelCommand = new RelayCommand<object>(_ => Cancel());
            AddImageCommand = new RelayCommand<object>(_ => AddImage());
            OpenImagePickerCommand = new RelayCommand<object>(_ => RequestImagePickerOpen?.Invoke());
            CloseDialogCommand = new RelayCommand<object>(_ => CloseDialog());
        }

        private bool ValidateFields()
        {
            var validationErrors = new List<string>();

            // Validacija naziva smeštaja
            if (string.IsNullOrWhiteSpace(CurrentAccommodation.Name))
            {
                validationErrors.Add("Naziv smeštaja je obavezan.");
            }
            else if (CurrentAccommodation.Name.Length < 3)
            {
                validationErrors.Add("Naziv smeštaja mora imati najmanje 3 karaktera.");
            }
            else if (CurrentAccommodation.Name.Length > 100)
            {
                validationErrors.Add("Naziv smeštaja ne može imati više od 100 karaktera.");
            }

            // Validacija grada
            if (string.IsNullOrWhiteSpace(CurrentAccommodation.Location.City))
            {
                validationErrors.Add("Grad je obavezan.");
            }
            else if (CurrentAccommodation.Location.City.Length < 2)
            {
                validationErrors.Add("Naziv grada mora imati najmanje 2 karaktera.");
            }
            else if (CurrentAccommodation.Location.City.Length > 50)
            {
                validationErrors.Add("Naziv grada ne može imati više od 50 karaktera.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(CurrentAccommodation.Location.City, @"^[a-zA-ZšđčćžŠĐČĆŽ\s\-]+$"))
            {
                validationErrors.Add("Naziv grada može sadržavati samo slova, razmake i crtice.");
            }

            // Validacija države
            if (string.IsNullOrWhiteSpace(CurrentAccommodation.Location.Country))
            {
                validationErrors.Add("Država je obavezna.");
            }
            else if (CurrentAccommodation.Location.Country.Length < 2)
            {
                validationErrors.Add("Naziv države mora imati najmanje 2 karaktera.");
            }
            else if (CurrentAccommodation.Location.Country.Length > 50)
            {
                validationErrors.Add("Naziv države ne može imati više od 50 karaktera.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(CurrentAccommodation.Location.Country, @"^[a-zA-ZšđčćžŠĐČĆŽ\s\-]+$"))
            {
                validationErrors.Add("Naziv države može sadržavati samo slova, razmake i crtice.");
            }

            // Validacija slika
            if (SelectedImagePaths.Count == 0)
            {
                validationErrors.Add("Potrebno je dodati najmanje jednu sliku smeštaja.");
            }

            if (validationErrors.Any())
            {
                ShowDialog("Greška u validaciji", string.Join("\n", validationErrors));
                return false;
            }

            return true;
        }

        private void Register()
        {
            try
            {
                // Prvo validiraj polja
                if (!ValidateFields())
                {
                    return;
                }

                int newAccommodationId = _accommodationService.GenerateNewAccommodationId();

                LocationDTO location = _accommodationService.EnsureLocationExists(CurrentAccommodation.Location);
                List<ImageDTO> images = _accommodationService.SaveImages(SelectedImagePaths.ToList(), newAccommodationId);

                CurrentAccommodation.Id = newAccommodationId;
                CurrentAccommodation.Type = SelectedType;

                _accommodationService.SaveAccommodation(CurrentAccommodation, location, images);

                // Prikaži success dialog
                ShowDialog("Uspeh", "Smeštaj uspešno registrovan!");
            }
            catch (Exception ex)
            {
                // Prikaži error dialog
                ShowDialog("Greška", "Greška: " + ex.Message);
            }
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

            // Ako je bio uspešan, zatvori prozor
            if (DialogTitle == "Uspeh")
            {
                CloseWindow();
            }
        }

        private void Cancel()
        {
            CloseWindow();
        }

        private void AddImage()
        {
            string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");

            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                InitialDirectory = imageDir,
                Title = "Odaberi slike za smeštaj"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string filePath in dialog.FileNames)
                {
                    string fileName = Path.GetFileName(filePath);
                    string relativePath = $"Resources/Images/{fileName}";

                    if (!SelectedImagePaths.Contains(relativePath))
                        SelectedImagePaths.Add(relativePath);
                }
            }
        }

        private void PrepareImagesForDialog()
        {
            string projectImageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\Resources\\Images");
            string dialogImageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");

            if (!Directory.Exists(dialogImageDir))
                Directory.CreateDirectory(dialogImageDir);

            foreach (var file in Directory.GetFiles(projectImageDir))
            {
                string destFile = Path.Combine(dialogImageDir, Path.GetFileName(file));
                if (!File.Exists(destFile))
                    File.Copy(file, destFile);
            }
        }

        // --- Event za zatvaranje prozora ---
        public event Action RequestClose;

        private void CloseWindow()
        {
            RequestClose?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}