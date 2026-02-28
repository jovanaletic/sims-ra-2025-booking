using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public enum RecommendationType
    {
        REGISTRUJ_NOVI,
        ZATVORI_POSTOJECI
    }

    public class AccommodationRecommendationDTO : INotifyPropertyChanged
    {
        public AccommodationRecommendationDTO() { }

        public AccommodationRecommendationDTO(
            RecommendationType type,
            LocationDTO location,
            string reason,
            int reservationsCount,
            double occupancyRate,
            AccommodationDTO existingAccommodation = null)
        {
            Type = type;
            Location = location;
            Reason = reason;
            ReservationsCount = reservationsCount;
            OccupancyRate = occupancyRate;
            ExistingAccommodation = existingAccommodation;
        }

        private RecommendationType _type;
        public RecommendationType Type
        {
            get => _type;
            set { if (_type != value) { _type = value; OnPropertyChanged(); OnPropertyChanged(nameof(TypeText)); OnPropertyChanged(nameof(ActionButtonText)); } }
        }

        private LocationDTO _location;
        public LocationDTO Location
        {
            get => _location;
            set { if (_location != value) { _location = value; OnPropertyChanged(); OnPropertyChanged(nameof(LocationText)); } }
        }

        private string _reason;
        public string Reason
        {
            get => _reason;
            set { if (_reason != value) { _reason = value; OnPropertyChanged(); } }
        }

        private int _reservationsCount;
        public int ReservationsCount
        {
            get => _reservationsCount;
            set { if (_reservationsCount != value) { _reservationsCount = value; OnPropertyChanged(); } }
        }

        private double _occupancyRate;
        public double OccupancyRate
        {
            get => _occupancyRate;
            set { if (_occupancyRate != value) { _occupancyRate = value; OnPropertyChanged(); OnPropertyChanged(nameof(OccupancyRateFormatted)); } }
        }

        private AccommodationDTO _existingAccommodation;
        public AccommodationDTO ExistingAccommodation
        {
            get => _existingAccommodation;
            set { if (_existingAccommodation != value) { _existingAccommodation = value; OnPropertyChanged(); } }
        }

        // Computed properties
        public string TypeText => Type == RecommendationType.REGISTRUJ_NOVI ? "Registruj novi smeštaj" : "Zatvori postojeći smeštaj";
        public string LocationText => Location != null ? $"{Location.City}, {Location.Country}" : "";
        public string OccupancyRateFormatted => $"{OccupancyRate:F1}%";
        public string ActionButtonText => Type == RecommendationType.REGISTRUJ_NOVI ? "REGISTRUJ SMEŠTAJ" : "ZATVORI SMEŠTAJ";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}