using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class TourRequestDTO : INotifyPropertyChanged
    {
        public TourRequestDTO()
        {
            Participants = new List<ParticipantInfoDTO>();
            CreatedAt = DateTime.Now;
            Status = TourRequest.TourRequestStatus.Pending;
        }

        // Dodaj ovo u TourRequestDTO konstruktor (TourRequestDTO(TourRequest request)):

        public TourRequestDTO(TourRequest request)
        {
            Id = request.Id;
            LocationId = request.LocationId;
            Description = request.Description;
            Language = request.Language;
            NumberOfPeople = request.NumberOfPeople;
            StartDate = request.StartDate;
            EndDate = request.EndDate;
            CreatedAt = request.CreatedAt;
            Status = request.Status;
            TouristId = request.TouristId;
            GuideId = request.GuideId;
            ScheduledDate = request.ScheduledDate;

            // DODAJ OVO - kreiraj LocationDTO objekat
            if (request.Location != null)
            {
                Location = new LocationDTO(request.Location);
                City = request.Location.City;
                Country = request.Location.Country;
            }
            else
            {
                // Ako Location nije učitan, pokušaj da ga učitaš direktno
                var locationRepository = new Repository.LocationRepository();
                var location = locationRepository.GetById(request.LocationId);
                if (location != null)
                {
                    Location = new LocationDTO(location);
                    City = location.City;
                    Country = location.Country;
                }
            }

            Participants = new List<ParticipantInfoDTO>();
        }

        // DODAJ LocationDTO property u TourRequestDTO:
        private LocationDTO _location;
        public LocationDTO Location
        {
            get => _location;
            set { if (_location != value) { _location = value; OnPropertyChanged(); } }
        }

        public TourRequest ToTourRequest()
        {
            return new TourRequest
            {
                Id = Id,
                LocationId = LocationId,
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                StartDate = StartDate,
                EndDate = EndDate,
                CreatedAt = CreatedAt,
                Status = Status,
                TouristId = TouristId,
                GuideId = GuideId,
                ScheduledDate = ScheduledDate
            };
        }

        public int Id { get; set; }

        private int _locationId;
        public int LocationId
        {
            get => _locationId;
            set { if (_locationId != value) { _locationId = value; OnPropertyChanged(); } }
        }

        private string _city;
        public string City
        {
            get => _city;
            set { if (_city != value) { _city = value; OnPropertyChanged(); OnPropertyChanged(nameof(Location)); } }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { if (_country != value) { _country = value; OnPropertyChanged(); OnPropertyChanged(nameof(Location)); } }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set { if (_description != value) { _description = value; OnPropertyChanged(); } }
        }

        private string _language;
        public string Language
        {
            get => _language;
            set { if (_language != value) { _language = value; OnPropertyChanged(); } }
        }

        private int _numberOfPeople;
        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set { if (_numberOfPeople != value) { _numberOfPeople = value; OnPropertyChanged(); } }
        }

        private DateTime _startDate;
        public DateTime StartDate
        {
            get => _startDate;
            set { if (_startDate != value) { _startDate = value; OnPropertyChanged(); } }
        }

        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set { if (_endDate != value) { _endDate = value; OnPropertyChanged(); } }
        }

        private DateTime _createdAt;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set { if (_createdAt != value) { _createdAt = value; OnPropertyChanged(); } }
        }

        private TourRequest.TourRequestStatus _status;
        public TourRequest.TourRequestStatus Status
        {
            get => _status;
            set { if (_status != value) { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); } }
        }

        private int _touristId;
        public int TouristId
        {
            get => _touristId;
            set { if (_touristId != value) { _touristId = value; OnPropertyChanged(); } }
        }

        private int? _guideId;
        public int? GuideId
        {
            get => _guideId;
            set { if (_guideId != value) { _guideId = value; OnPropertyChanged(); } }
        }

        private DateTime? _scheduledDate;
        public DateTime? ScheduledDate
        {
            get => _scheduledDate;
            set { if (_scheduledDate != value) { _scheduledDate = value; OnPropertyChanged(); } }
        }

        private List<ParticipantInfoDTO> _participants;
        public List<ParticipantInfoDTO> Participants
        {
            get => _participants;
            set { if (_participants != value) { _participants = value; OnPropertyChanged(); } }
        }

        // Computed properties

        // U TourRequestDTO klasi, zameni StatusText property sa:

        public string StatusText
        {
            get => Status switch
            {
                TourRequest.TourRequestStatus.Pending => "Na čekanju",
                TourRequest.TourRequestStatus.Accepted => "Prihvaćen",
                TourRequest.TourRequestStatus.Invalid => "Nevažeći",
                _ => "Nepoznato"
            };
            set { } // Dodaj prazan setter
        }

        private string _displayLocation;
        public string DisplayLocation
        {
            get => _displayLocation ?? (string.IsNullOrEmpty(City) || string.IsNullOrEmpty(Country)
                ? "Nepoznata lokacija"
                : $"{City}, {Country}");
            set
            {
                _displayLocation = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}