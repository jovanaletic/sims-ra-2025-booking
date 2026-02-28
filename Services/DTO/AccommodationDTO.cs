using System;
using BookingApp.Domain.Model;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class AccommodationDTO : INotifyPropertyChanged
    {
        public AccommodationDTO()
        {
            Images = new List<ImageDTO>();
        }

        public AccommodationDTO(Accommodation acc)
        {
            var accRepo = new AccommodationRepository();
            var userRepo = new UserRepository();
            var locationRepo = new LocationRepository();
            var imageRepo = new ImageRepository();

            Id = acc.Id;

            var dbAcc = accRepo.GetById(acc.Id);
            Name = !string.IsNullOrWhiteSpace(acc.Name) ? acc.Name : dbAcc?.Name;
            Type = acc.Type != 0 ? acc.Type : dbAcc?.Type ?? AccommodationType.Apartment;
            MaxGuests = acc.MaxGuests;
            MinReservationDays = acc.MinReservationDays;
            CancellationDeadlineDays = acc.CancellationDeadlineDays;

            Owner = (acc.Owner?.Id > 0) ? new UserDTO(userRepo.GetById(acc.Owner.Id)) : null;
            Location = (acc.Location?.Id > 0) ? new LocationDTO(locationRepo.GetById(acc.Location.Id)) : null;

            Images = (acc.Images?.Count > 0)
                ? acc.Images.Select(i => new ImageDTO(i)).ToList()
                : imageRepo.GetByAccommodationId(acc.Id).Select(i => new ImageDTO(i)).ToList();

            CurrentImageIndex = 0;
        }

        public Accommodation ToAccommodation()
        {
            return new Accommodation
            {
                Id = Id,
                Name = Name,
                Type = Type,
                MaxGuests = MaxGuests,
                MinReservationDays = MinReservationDays,
                CancellationDeadlineDays = CancellationDeadlineDays,
                Owner = Owner?.ToUser(),
                Location = Location?.ToLocation(),
                Images = Images?.Select(i => i.ToImage()).ToList() ?? new List<Image>()
            };
        }

        public int Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(); } }
        }

        private AccommodationType _type;
        public AccommodationType Type
        {
            get => _type;
            set { if (_type != value) { _type = value; OnPropertyChanged(); } }
        }

        private int _maxGuests;
        public int MaxGuests
        {
            get => _maxGuests;
            set { if (_maxGuests != value) { _maxGuests = value; OnPropertyChanged(); } }
        }

        private int _minReservationDays;
        public int MinReservationDays
        {
            get => _minReservationDays;
            set { if (_minReservationDays != value) { _minReservationDays = value; OnPropertyChanged(); } }
        }

        private int _cancellationDeadlineDays = 1;
        public int CancellationDeadlineDays
        {
            get => _cancellationDeadlineDays;
            set { if (_cancellationDeadlineDays != value) { _cancellationDeadlineDays = value; OnPropertyChanged(); } }
        }

        private LocationDTO _location;
        public LocationDTO Location
        {
            get => _location;
            set { if (_location != value) { _location = value; OnPropertyChanged(); } }
        }

        private UserDTO _owner;
        public UserDTO Owner
        {
            get => _owner;
            set { if (_owner != value) { _owner = value; OnPropertyChanged(); } }
        }

        private List<ImageDTO> _images;
        public List<ImageDTO> Images
        {
            get => _images;
            set { if (_images != value) { _images = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentImage)); } }
        }

        private int _currentImageIndex;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (_currentImageIndex != value)
                {
                    _currentImageIndex = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CurrentImage));
                }
            }
        }

        public ImageDTO CurrentImage => (Images?.Count > 0) ? Images[CurrentImageIndex] : null;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
