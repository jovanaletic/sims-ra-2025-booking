using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using BookingApp.WPF.Desktop.Views;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourFormViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentGuide;
        private readonly TourService _tourService;
        private TourForm _tourForm;

        public TourDTO CurrentTour { get; set; } = new TourDTO();

      
        public ObservableCollection<TourStartTimeDTO> StartTimes { get; set; }
        public DateTime? SelectedDate { get; set; }
        public int SelectedHour { get; set; }
        public int SelectedMinute { get; set; }

      
        private string _newKeyPoint;
        public string NewKeyPoint
        {
            get => _newKeyPoint;
            set
            {
                _newKeyPoint = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<string> KeyPoints { get; set; }

        
        public ObservableCollection<string> SelectedImagePaths { get; set; }
        public event Action OnImageSelectionChanged;

        
        public ICommand AddStartTimeCommand { get; }
        public ICommand CreateTourCommand { get; }
        public ICommand CancelCommand { get; }

        
        public ICommand AddKeyPointCommand { get; }
        public ICommand RemoveKeyPointCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand RemoveStartTimeCommand { get; }

        
        public event Action<TourDTO> TourCreated;
        public event Action RequestClose;
        public event PropertyChangedEventHandler PropertyChanged;

        public TourFormViewModel(UserDTO guide, TourSuggestionDTO suggestion = null)
        {
            _currentGuide = guide ?? throw new ArgumentNullException(nameof(guide));

            _tourService = new TourService(
                new TourRepository(),
                new LocationRepository(),
                new KeyPointRepository(),
                new TourStartTimeRepository(),
                new ImageRepository()
            );

            CurrentTour.StartTimes ??= new System.Collections.Generic.List<TourStartTimeDTO>();
            CurrentTour.Images ??= new System.Collections.Generic.List<ImageDTO>();
            CurrentTour.Location ??= new LocationDTO();

            StartTimes = new ObservableCollection<TourStartTimeDTO>(CurrentTour.StartTimes);

            KeyPoints = new ObservableCollection<string>();
            SelectedImagePaths = new ObservableCollection<string>();

            AddStartTimeCommand = new RelayCommand<object>(_ => AddStartTime());
            CreateTourCommand = new RelayCommand<object>(_ => CreateTour());
            CancelCommand = new RelayCommand<object>(_ => RequestClose?.Invoke());

            AddKeyPointCommand = new RelayCommand<object>(_ => AddKeyPoint(), _ => CanAddKeyPoint());
            RemoveKeyPointCommand = new RelayCommand<string>(RemoveKeyPoint);
            AddImageCommand = new RelayCommand<object>(_ => OpenImagePicker());
            RemoveImageCommand = new RelayCommand<string>(RemoveImage);
            RemoveStartTimeCommand = new RelayCommand<TourStartTimeDTO>(RemoveStartTime);

           
            if (suggestion != null)
            {
                ApplySuggestion(suggestion);
            }
        }

        public void SetTourFormReference(TourForm tourForm)
        {
            _tourForm = tourForm;
        }
        private void AddStartTime()
        {
            if (SelectedDate == null) return;

            DateTime dt = SelectedDate.Value.Date
                .AddHours(SelectedHour)
                .AddMinutes(SelectedMinute);

            if (!StartTimes.Any(st => st.StartTime == dt))
            {
                var dto = new TourStartTimeDTO { StartTime = dt };
                StartTimes.Add(dto);
                CurrentTour.StartTimes.Add(dto);
            }
        }

        private void CreateTour()
        {
            try
            {
                
                string keyPointsString = string.Join(", ", KeyPoints);
                CurrentTour.KeyPoints = _tourService.ParseAndSaveKeyPoints(keyPointsString);

                CurrentTour.Images.Clear();
                foreach (string imagePath in SelectedImagePaths)
                {
                    CurrentTour.Images.Add(new ImageDTO { Path = imagePath });
                }

                _tourService.CreateTour(CurrentTour, _currentGuide);

                MessageBox.Show("Tura uspešno kreirana!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                TourCreated?.Invoke(CurrentTour);
                RequestClose?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom kreiranja ture: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanAddKeyPoint()
        {
            return !string.IsNullOrWhiteSpace(NewKeyPoint);
        }

        private void AddKeyPoint()
        {
            if (!string.IsNullOrWhiteSpace(NewKeyPoint) && !KeyPoints.Contains(NewKeyPoint.Trim()))
            {
                KeyPoints.Add(NewKeyPoint.Trim());
                NewKeyPoint = string.Empty;
            }
        }

        private void RemoveKeyPoint(string keyPoint)
        {
            KeyPoints.Remove(keyPoint);
        }

        private void OpenImagePicker()
        {
            if (_tourForm != null)
            {
                var imagePickerPage = new ImagePickerPage(this, _tourForm);
                _tourForm.ShowImagePicker(imagePickerPage);
            }
        }

        private void RemoveImage(string imagePath)
        {
            SelectedImagePaths.Remove(imagePath);
            OnImageSelectionChanged?.Invoke();
        }
        private void RemoveStartTime(TourStartTimeDTO startTime)
        {
            StartTimes.Remove(startTime);
            CurrentTour.StartTimes.Remove(startTime);
        }

        public string GetKeyPointsAsString()
        {
            return string.Join(", ", KeyPoints);
        }

        public void LoadKeyPointsFromString(string keyPointsString)
        {
            if (!string.IsNullOrWhiteSpace(keyPointsString))
            {
                var points = keyPointsString.Split(',').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p));
                KeyPoints.Clear();
                foreach (var point in points)
                {
                    KeyPoints.Add(point);
                }
            }
        }
        public void ApplySuggestion(TourSuggestionDTO suggestion)
        {
            if (suggestion != null)
            {
                if (CurrentTour.Location == null)
                {
                    CurrentTour.Location = new LocationDTO();
                }
                if (!string.IsNullOrEmpty(suggestion.SuggestedLocation))
                {
                    var locationParts = suggestion.SuggestedLocation.Split(',');
                    if (locationParts.Length >= 2)
                    {
                        CurrentTour.Location.City = locationParts[0].Trim();
                        CurrentTour.Location.Country = locationParts[1].Trim();
                    }
                }

                if (!string.IsNullOrEmpty(suggestion.SuggestedLanguage))
                {
                    CurrentTour.Language = suggestion.SuggestedLanguage;
                }

                MessageBox.Show($"Predlog sistema:\n" +
                               $"Lokacija: {suggestion.SuggestedLocation} ({suggestion.LocationRequestCount} zahteva)\n" +
                               $"Jezik: {suggestion.SuggestedLanguage} ({suggestion.LanguageRequestCount} zahteva)",
                               "Predlog ture", MessageBoxButton.OK, MessageBoxImage.Information);

                OnPropertyChanged(nameof(CurrentTour));
            }
        }
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}