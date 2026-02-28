using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Model;

namespace BookingApp.Services.DTO
{
    public class ImageDTO : INotifyPropertyChanged
    {
        public ImageDTO() { }

        public ImageDTO(Image image)
        {
            Id = image.Id;
            Path = image.Path;
            AccommodationId = image.AccommodationId;
        }

        public Image ToImage()
        {
            return new Image
            {
                Id = Id,
                Path = Path,
                AccommodationId = AccommodationId
            };
        }

        public int Id { get; set; }

        private string _path;
        public string Path
        {
            get => _path;
            set { if (_path != value) { _path = value; OnPropertyChanged(); } }
        }

        private int _accommodationId;
        public int AccommodationId
        {
            get => _accommodationId;
            set { if (_accommodationId != value) { _accommodationId = value; OnPropertyChanged(); } }
        }

       
        public string PackUri
        {
            get
            {
                if (string.IsNullOrEmpty(Path))
                    return null;
                return $"pack://application:,,,/{Path}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
