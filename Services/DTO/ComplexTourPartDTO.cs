using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Repository;

namespace BookingApp.Services.DTO
{
    public class ComplexTourPartDTO : INotifyPropertyChanged
    {
        public ComplexTourPartDTO()
        {
            CreatedAt = DateTime.Now;
            Status = ComplexTourPart.TourPartStatus.Pending;
            Participants = new List<ParticipantInfoDTO>();
        }

        public ComplexTourPartDTO(ComplexTourPart tourPart)
        {
            Id = tourPart.Id;
            ComplexTourRequestId = tourPart.ComplexTourRequestId;
            LocationId = tourPart.LocationId;
            Description = tourPart.Description;
            Language = tourPart.Language;
            NumberOfPeople = tourPart.NumberOfPeople;
            StartDate = tourPart.StartDate;
            EndDate = tourPart.EndDate;
            CreatedAt = tourPart.CreatedAt;
            Status = tourPart.Status;
            GuideId = tourPart.GuideId;
            ScheduledDate = tourPart.ScheduledDate;

           
            if (tourPart.Location != null)
            {
                LocationName = tourPart.Location.ToString();
                City = tourPart.Location.City;
                Country = tourPart.Location.Country;
            }
            else
            {
              
                var locationRepository = new LocationRepository();
                var location = locationRepository.GetById(tourPart.LocationId);
                if (location != null)
                {
                    LocationName = location.ToString();
                    City = location.City;
                    Country = location.Country;
                }
            }

          
            if (tourPart.Guide != null)
            {
                GuideName = $"{tourPart.Guide.Username}";
            }

            Participants = tourPart.Participants?.Select(p => new ParticipantInfoDTO(p)).ToList() ?? new List<ParticipantInfoDTO>();
        }

        public ComplexTourPart ToComplexTourPart()
        {
            return new ComplexTourPart
            {
                Id = Id,
                ComplexTourRequestId = ComplexTourRequestId,
                LocationId = LocationId,
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                StartDate = StartDate,
                EndDate = EndDate,
                CreatedAt = CreatedAt,
                Status = Status,
                GuideId = GuideId,
                ScheduledDate = ScheduledDate
            };
        }

        public int Id { get; set; }

        private int _complexTourRequestId;
        public int ComplexTourRequestId
        {
            get => _complexTourRequestId;
            set { if (_complexTourRequestId != value) { _complexTourRequestId = value; OnPropertyChanged(); } }
        }

        private int _locationId;
        public int LocationId
        {
            get => _locationId;
            set { if (_locationId != value) { _locationId = value; OnPropertyChanged(); } }
        }

        private string _locationName;
        public string LocationName
        {
            get => _locationName;
            set { if (_locationName != value) { _locationName = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLocation)); } }
        }

        private string _city;
        public string City
        {
            get => _city;
            set { if (_city != value) { _city = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLocation)); } }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { if (_country != value) { _country = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayLocation)); } }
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
            set { if (_startDate != value) { _startDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateRange)); } }
        }

        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set { if (_endDate != value) { _endDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateRange)); } }
        }

        private DateTime _createdAt;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set { if (_createdAt != value) { _createdAt = value; OnPropertyChanged(); } }
        }

        private ComplexTourPart.TourPartStatus _status;
        public ComplexTourPart.TourPartStatus Status
        {
            get => _status;
            set { if (_status != value) { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); } }
        }

        private int? _guideId;
        public int? GuideId
        {
            get => _guideId;
            set { if (_guideId != value) { _guideId = value; OnPropertyChanged(); } }
        }

        private string _guideName;
        public string GuideName
        {
            get => _guideName;
            set { if (_guideName != value) { _guideName = value; OnPropertyChanged(); } }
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
        public string StatusText
        {
            get => Status switch
            {
                ComplexTourPart.TourPartStatus.Pending => "Na čekanju",
                ComplexTourPart.TourPartStatus.Accepted => "Prihvaćen",
                ComplexTourPart.TourPartStatus.Invalid => "Nevažeći",
                _ => "Nepoznato"
            };
        }

        public string DisplayLocation
        {
            get => string.IsNullOrEmpty(City) || string.IsNullOrEmpty(Country)
                ? LocationName ?? "Nepoznata lokacija"
                : $"{City}, {Country}";
        }
     
        public bool IsAcceptedByThisGuide { get; set; }

        public bool IsAcceptedByAnotherGuide { get; set; }

        public string DisabledReason
        {
            get
            {
                if (IsAcceptedByThisGuide)
                    return "Prihvaćeno od vas";
                if (IsAcceptedByAnotherGuide)
                    return "Prihvaćeno od drugog vodiča";
                if (!CanGuideAccept)
                    return "Već ste prihvatili jedan deo ove složene ture";
                if (!HasAvailableSlots)
                    return "Nema dostupnih termina";
                return string.Empty;
            }
        }

        public bool IsEnabled => CanGuideAccept && HasAvailableSlots && !IsAcceptedByAnotherGuide;

        public bool CanGuideAccept { get; set; } 
        public bool HasAvailableSlots { get; set; } 

        public string DateRange => $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";

        public string ParticipantsInfo => $"{NumberOfPeople} {(NumberOfPeople == 1 ? "osoba" : "osoba")}";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}