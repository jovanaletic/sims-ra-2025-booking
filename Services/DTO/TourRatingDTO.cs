using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Model;

namespace BookingApp.Services.DTO
{
    public class TourRatingDTO : INotifyPropertyChanged
    {
        public TourRatingDTO()
        {
            Images = new List<ImageDTO>();
            CreatedAt = DateTime.Now;
            IsValid = true;
        }

        public TourRatingDTO(TourRating rating)
        {
            Id = rating.Id;
            TourSessionId = rating.TourSessionId;
            TouristId = rating.TouristId;
            GuideKnowledge = rating.GuideKnowledge;
            GuideLanguage = rating.GuideLanguage;
            TourInterestingness = rating.TourInterestingness;
            Comment = rating.Comment;
            CreatedAt = rating.CreatedAt;
            IsValid = rating.IsValid;
            Images = MapImages(rating.Images);
            CurrentImageIndex = 0;
        }

        public TourRating ToTourRating() => new TourRating
        {
            Id = Id,
            TourSessionId = TourSessionId,
            TouristId = TouristId,
            GuideKnowledge = GuideKnowledge,
            GuideLanguage = GuideLanguage,
            TourInterestingness = TourInterestingness,
            Comment = Comment,
            CreatedAt = CreatedAt,
            IsValid = IsValid,
            Images = Images?.Select(i => i.ToImage()).ToList() ?? new List<Image>()
        };

        public int Id { get; set; }
        public int TourSessionId { get; set; }
        public int TouristId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? JoinedAtKeyPointId { get; set; }

        private int _guideKnowledge;
        public int GuideKnowledge
        {
            get => _guideKnowledge;
            set => SetProperty(ref _guideKnowledge, value);
        }

        private int _guideLanguage;
        public int GuideLanguage
        {
            get => _guideLanguage;
            set => SetProperty(ref _guideLanguage, value);
        }

        private int _tourInterestingness;
        public int TourInterestingness
        {
            get => _tourInterestingness;
            set => SetProperty(ref _tourInterestingness, value);
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set => SetProperty(ref _comment, value);
        }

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

        private bool _isValid;
        public bool IsValid
        {
            get => _isValid;
            set => SetProperty(ref _isValid, value);
        }

        private string _touristName;
        public string TouristName
        {
            get => _touristName;
            set => SetProperty(ref _touristName, value);
        }

        private string _joinedAtKeyPointName;
        public string JoinedAtKeyPointName
        {
            get => _joinedAtKeyPointName;
            set => SetProperty(ref _joinedAtKeyPointName, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void SetProperty<T>(ref T field, T value)
        {
            field = value;
            OnPropertyChanged();
        }

        private void SetPropertyWithAdditional<T>(ref T field, T value, string additionalProperty)
        {
            field = value;
            OnPropertyChanged();
            OnPropertyChanged(additionalProperty);
        }

        private ImageDTO GetCurrentImage()
        {
            var hasImages = Images != null && Images.Count > 0;
            return hasImages ? Images[CurrentImageIndex] : null;
        }

        private List<ImageDTO> MapImages(List<Image> images)
        {
            var hasImages = images != null && images.Count > 0;
            return hasImages ? images.Select(img => new ImageDTO(img)).ToList() : new List<ImageDTO>();
        }
    }
}