using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class AccommodationRatingFormViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationRatingService _ratingService;
        private readonly AccommodationReservationDTO _reservationDTO;

        public event Action RequestNavigateBack;
        public event Action RequestImagePickerOpen;
        public event Action ShowSuccessDialog;
        public event PropertyChangedEventHandler PropertyChanged;

        private AccommodationRatingDTO _ratingDTO = new AccommodationRatingDTO();
        public AccommodationRatingDTO RatingDTO
        {
            get => _ratingDTO;
            set
            {
                _ratingDTO = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<string> _selectedImagePaths = new ObservableCollection<string>();
        public ObservableCollection<string> SelectedImagePaths
        {
            get => _selectedImagePaths;
            set
            {
                _selectedImagePaths = value;
                OnPropertyChanged();
            }
        }

        private int _cleanlinessIndex;
        public int CleanlinessIndex
        {
            get => _cleanlinessIndex;
            set
            {
                _cleanlinessIndex = value;
                OnPropertyChanged();
            }
        }

        private int _ownerCorrectnessIndex;
        public int OwnerCorrectnessIndex
        {
            get => _ownerCorrectnessIndex;
            set
            {
                _ownerCorrectnessIndex = value;
                OnPropertyChanged();
            }
        }

        public ICommand OpenImagePickerCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AccommodationRatingFormViewModel(AccommodationReservationDTO reservationDTO)
        {
            _reservationDTO = reservationDTO;

            // Initialize RatingDTO with reservation
            RatingDTO = new AccommodationRatingDTO
            {
                Reservation = _reservationDTO
            };

            PrepareImagesForDialog();

            var ratingRepo = new AccommodationRatingRepository(new AccommodationReservationRepository());
            _ratingService = new AccommodationRatingService(ratingRepo);

            OpenImagePickerCommand = new RelayCommand<object>(_ => OpenImagePicker());
            AddImageCommand = new RelayCommand<object>(_ => AddImage());
            RemoveImageCommand = new RelayCommand<string>(RemoveImage);
            PreviousImageCommand = new RelayCommand<object>(PreviousImage);
            NextImageCommand = new RelayCommand<object>(NextImage);
            SaveCommand = new RelayCommand<object>(_ => Save());
            CancelCommand = new RelayCommand<object>(_ => RequestNavigateBack?.Invoke());
        }

        private void PrepareImagesForDialog()
        {
            string projectImageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\Resources\\Images");
            string dialogImageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");

            if (!Directory.Exists(dialogImageDir))
                Directory.CreateDirectory(dialogImageDir);

            if (Directory.Exists(projectImageDir))
            {
                foreach (var file in Directory.GetFiles(projectImageDir))
                {
                    string destFile = Path.Combine(dialogImageDir, Path.GetFileName(file));
                    if (!File.Exists(destFile))
                        File.Copy(file, destFile);
                }
            }
        }

        private void OpenImagePicker()
        {
            RequestImagePickerOpen?.Invoke();
        }

        public void AddImage()
        {
            string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
            if (!Directory.Exists(imageDir)) Directory.CreateDirectory(imageDir);

            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                InitialDirectory = imageDir
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string filePath in dialog.FileNames)
                {
                    string fileName = Path.GetFileName(filePath);
                    string destPath = Path.Combine(imageDir, fileName);
                    string relativePath = $"Resources/Images/{fileName}";

                    if (!File.Exists(destPath)) File.Copy(filePath, destPath);
                    if (!SelectedImagePaths.Contains(relativePath)) SelectedImagePaths.Add(relativePath);
                }
            }
        }

        private void RemoveImage(string imagePath)
        {
            if (SelectedImagePaths.Contains(imagePath))
            {
                SelectedImagePaths.Remove(imagePath);
                // Notify image picker if it's open to update checkboxes
                OnImageSelectionChanged?.Invoke();
            }
        }

        // Event to notify image picker when selection changes
        public event Action OnImageSelectionChanged;

        private int _currentImageIndex = 0;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                _currentImageIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentAccommodationImage));
            }
        }

        public ImageDTO CurrentAccommodationImage
        {
            get
            {
                if (RatingDTO?.Reservation?.Accommodation?.Images != null &&
                    RatingDTO.Reservation.Accommodation.Images.Count > 0 &&
                    CurrentImageIndex >= 0 &&
                    CurrentImageIndex < RatingDTO.Reservation.Accommodation.Images.Count)
                {
                    return RatingDTO.Reservation.Accommodation.Images[CurrentImageIndex];
                }
                return RatingDTO?.Reservation?.Accommodation?.Images?.FirstOrDefault();
            }
        }

        private void PreviousImage(object parameter)
        {
            if (RatingDTO?.Reservation?.Accommodation?.Images != null && RatingDTO.Reservation.Accommodation.Images.Count > 1)
            {
                CurrentImageIndex = CurrentImageIndex == 0 ? RatingDTO.Reservation.Accommodation.Images.Count - 1 : CurrentImageIndex - 1;
            }
        }

        private void NextImage(object parameter)
        {
            if (RatingDTO?.Reservation?.Accommodation?.Images != null && RatingDTO.Reservation.Accommodation.Images.Count > 1)
            {
                CurrentImageIndex = CurrentImageIndex == RatingDTO.Reservation.Accommodation.Images.Count - 1 ? 0 : CurrentImageIndex + 1;
            }
        }

        private void Save()
        {
            try
            {
                if (_reservationDTO.Accommodation == null)
                {
                    MessageBox.Show("Greška: Rezervacija nema povezan smeštaj.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int cleanliness = CleanlinessIndex + 1;
                int correctness = OwnerCorrectnessIndex + 1;

                var imageRepo = new ImageRepository();
                var images = imageRepo.Save(SelectedImagePaths.ToList(), _reservationDTO.Accommodation.Id);

                RatingDTO.Reservation = _reservationDTO;
                RatingDTO.Cleanliness = cleanliness;
                RatingDTO.OwnerCorrectness = correctness;
                RatingDTO.Images = images.Select(i => new ImageDTO(i)).ToList();

                _ratingService.SaveRating(RatingDTO);

                // Show custom dialog instead of MessageBox
                ShowSuccessDialog?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri čuvanju: " + ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}