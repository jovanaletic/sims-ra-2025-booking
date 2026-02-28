using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class TourDTO : INotifyPropertyChanged
    {
        public TourDTO()
        {
            KeyPoints = new List<KeyPointDTO>();
            StartTimes = new List<TourStartTimeDTO>();
            Images = new List<ImageDTO>();
        }

        public TourDTO(Tour tour)
        {
            Id = tour.Id;
            Name = tour.Name;
            Description = tour.Description;
            Language = tour.Language;
            MaxTourists = tour.MaxTourists;
            DurationHours = tour.DurationHours;
            Location = MapLocation(tour.Location);
            Guide = MapGuide(tour.Guide);
            KeyPoints = MapKeyPoints(tour.KeyPoints);
            StartTimes = MapStartTimes(tour.StartTimes);
            Images = MapImages(tour.Images);

            CurrentImageIndex = 0;
        }
        public Tour ToTour() => new Tour
        {
            Id = Id,
            Name = Name,
            Description = Description,
            Language = Language,
            MaxTourists = MaxTourists,
            DurationHours = DurationHours,
            Location = Location?.ToLocation(),
            Guide = Guide?.ToUser(),
            KeyPoints = KeyPoints?.Select(kp => kp.ToKeyPoint()).ToList() ?? new List<KeyPoint>(),
            StartTimes = StartTimes?.Select(st => st.ToTourStartTime()).ToList() ?? new List<TourStartTime>(),
            Images = Images?.Select(img => img.ToImage()).ToList() ?? new List<Image>()
        };
        public int Id { get; set; }

        private string _name;
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _description;
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        private string _language;
        public string Language { get => _language; set => SetProperty(ref _language, value); }

        private int _maxTourists;
        public int MaxTourists { get => _maxTourists; set => SetProperty(ref _maxTourists, value); }

        private double _durationHours;
        public double DurationHours { get => _durationHours; set => SetProperty(ref _durationHours, value); }

        private LocationDTO _location;
        public LocationDTO Location { get => _location; set => SetProperty(ref _location, value); }

        private UserDTO _guide;
        public UserDTO Guide { get => _guide; set => SetProperty(ref _guide, value); }

        private List<KeyPointDTO> _keyPoints;
        public List<KeyPointDTO> KeyPoints { get => _keyPoints; set => SetProperty(ref _keyPoints, value); }

        private List<TourStartTimeDTO> _startTimes;
        public List<TourStartTimeDTO> StartTimes { get => _startTimes; set => SetProperty(ref _startTimes, value); }
        private List<ImageDTO> _images;
        public List<ImageDTO> Images
        {
            get => _images;
            set => SetPropertyWithAdditional(ref _images, value, nameof(CurrentImage));
        }
        private int _currentImageIndex;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set => SetPropertyWithAdditional(ref _currentImageIndex, value, nameof(CurrentImage));
        }
        public ImageDTO CurrentImage => GetCurrentImage();
        public void PreviousImage()
        {
            if (HasImages())
                CurrentImageIndex = CalculatePreviousIndex();
        }
        public void NextImage()
        {
            if (HasImages())
                CurrentImageIndex = CalculateNextIndex();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void SetProperty<T>(ref T field, T value)
        {
            if (!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                OnPropertyChanged();
            }
        }
        private void SetPropertyWithAdditional<T>(ref T field, T value, string additionalProperty)
        {
            if (!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                OnPropertyChanged();
                OnPropertyChanged(additionalProperty);
            }
        }
        private LocationDTO MapLocation(Location location) =>
            IsValidEntity(location) ? new LocationDTO(new LocationRepository().GetById(location.Id)) : null;

        private UserDTO MapGuide(User guide) =>
            IsValidEntity(guide) ? new UserDTO(new UserRepository().GetById(guide.Id)) : null;
        private List<KeyPointDTO> MapKeyPoints(List<KeyPoint> keyPoints) =>
            HasItems(keyPoints) ? keyPoints.Select(kp => new KeyPointDTO(kp)).ToList() : new List<KeyPointDTO>();
        private List<TourStartTimeDTO> MapStartTimes(List<TourStartTime> startTimes) =>
            HasItems(startTimes) ? LoadStartTimes(startTimes) : new List<TourStartTimeDTO>();
        private List<ImageDTO> MapImages(List<Image> images) =>
            HasItems(images) ? LoadImages(images) : new List<ImageDTO>();
        private List<TourStartTimeDTO> LoadStartTimes(List<TourStartTime> startTimes)
        {
            var repo = new TourStartTimeRepository();
            return startTimes.Select(st => new TourStartTimeDTO(repo.GetById(st.Id))).ToList();
        }
        private List<ImageDTO> LoadImages(List<Image> images)
        {
            var repo = new ImageRepository();
            return images.Select(img => new ImageDTO(repo.GetById(img.Id))).ToList();
        }
        private bool IsValidEntity(object entity) => entity != null && ((dynamic)entity).Id != 0;
        private bool HasItems<T>(List<T> list) => list != null && list.Count > 0;
        private bool HasImages() => Images != null && Images.Count > 0;
        private ImageDTO GetCurrentImage() => HasImages() ? Images[CurrentImageIndex] : null;
        private int CalculatePreviousIndex() => (CurrentImageIndex - 1 + Images.Count) % Images.Count;
        private int CalculateNextIndex() => (CurrentImageIndex + 1) % Images.Count;
    }
}