using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationRecommendationService
    {
        private readonly IAccommodationRepository _accommodationRepository;
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly ILocationRepository _locationRepository;

        public AccommodationRecommendationService(
            IAccommodationRepository accommodationRepository,
            IAccommodationReservationRepository reservationRepository,
            ILocationRepository locationRepository)
        {
            _accommodationRepository = accommodationRepository;
            _reservationRepository = reservationRepository;
            _locationRepository = locationRepository;
        }

        public List<AccommodationRecommendationDTO> GetRecommendationsForOwner(UserDTO owner)
        {
            var recommendations = new List<AccommodationRecommendationDTO>();
            var cutoffDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-30));

            // Dobij sve smeštaje vlasnika
            var ownerAccommodations = _accommodationRepository.GetAll()
                .Where(a => a.Owner.Id == owner.Id)
                .ToList();

            // Analiziraj rezervacije po lokacijama za poslednjih mesec dana
            var locationStats = new Dictionary<int, LocationStatistics>();

            foreach (var accommodation in ownerAccommodations)
            {
                var locationId = accommodation.Location.Id;

                if (!locationStats.ContainsKey(locationId))
                {
                    var location = _locationRepository.GetById(locationId);
                    locationStats[locationId] = new LocationStatistics
                    {
                        Location = new LocationDTO(location),
                        ReservationsCount = 0,
                        TotalGuestDays = 0,
                        TotalPossibleGuestDays = 0,
                        Accommodations = new List<AccommodationDTO>()
                    };
                }

                var reservations = _reservationRepository.GetByAccommodationId(accommodation.Id)
                    .Where(r => r.StartDate >= cutoffDate || r.EndDate >= cutoffDate)
                    .ToList();

                var stats = locationStats[locationId];
                stats.ReservationsCount += reservations.Count;
                stats.Accommodations.Add(new AccommodationDTO(accommodation));

                // Računaj procenat zauzetosti gostiju
                var daysInPeriod = 30;
                stats.TotalPossibleGuestDays += daysInPeriod * accommodation.MaxGuests;

                foreach (var reservation in reservations)
                {
                    var effectiveStart = reservation.StartDate > cutoffDate ? reservation.StartDate : cutoffDate;
                    var effectiveEnd = reservation.EndDate < DateOnly.FromDateTime(DateTime.Now) ? reservation.EndDate : DateOnly.FromDateTime(DateTime.Now);

                    if (effectiveStart <= effectiveEnd)
                    {
                        var occupiedDays = effectiveEnd.DayNumber - effectiveStart.DayNumber + 1;
                        stats.TotalGuestDays += occupiedDays * reservation.GuestsNumber;
                    }
                }
            }

            // Računaj procenat zauzetosti za svaku lokaciju
            foreach (var stat in locationStats.Values)
            {
                stat.OccupancyRate = stat.TotalPossibleGuestDays > 0
                    ? (double)stat.TotalGuestDays / stat.TotalPossibleGuestDays * 100
                    : 0;
            }

            if (locationStats.Count == 0)
                return recommendations;

            // NAJPOPULARNIJE lokacije - 3 ili više rezervacija
            var popularLocations = locationStats.Values
                .Where(stat => stat.ReservationsCount >= 3)
                .OrderByDescending(stat => stat.ReservationsCount)
                .ThenByDescending(stat => stat.OccupancyRate)
                .ToList();

            foreach (var popularLocation in popularLocations)
            {
                recommendations.Add(new AccommodationRecommendationDTO(
                    RecommendationType.REGISTRUJ_NOVI,
                    popularLocation.Location,
                    $"Lokacija {popularLocation.Location.City}, {popularLocation.Location.Country} ima {popularLocation.ReservationsCount} rezervacija i {popularLocation.OccupancyRate:F1}% zauzetosti gostiju. Preporučujemo registraciju novog smeštaja.",
                    popularLocation.ReservationsCount,
                    popularLocation.OccupancyRate
                ));
            }

            // NAJNEPOPULARNIJE lokacije - manje od 3 rezervacije
            var unpopularLocations = locationStats.Values
                .Where(stat => stat.ReservationsCount < 3)
                .OrderBy(stat => stat.ReservationsCount)
                .ThenBy(stat => stat.OccupancyRate)
                .ToList();

            foreach (var unpopularLocation in unpopularLocations)
            {
                foreach (var accommodation in unpopularLocation.Accommodations)
                {
                    recommendations.Add(new AccommodationRecommendationDTO(
                        RecommendationType.ZATVORI_POSTOJECI,
                        unpopularLocation.Location,
                        $"Lokacija {unpopularLocation.Location.City}, {unpopularLocation.Location.Country} ima samo {unpopularLocation.ReservationsCount} rezervacija i {unpopularLocation.OccupancyRate:F1}% zauzetosti. Preporučujemo zatvaranje smeštaja.",
                        unpopularLocation.ReservationsCount,
                        unpopularLocation.OccupancyRate,
                        accommodation
                    ));
                }
            }

            return recommendations;
        }

        private class LocationStatistics
        {
            public LocationDTO Location { get; set; }
            public int ReservationsCount { get; set; }
            public int TotalGuestDays { get; set; }
            public int TotalPossibleGuestDays { get; set; }
            public double OccupancyRate { get; set; }
            public List<AccommodationDTO> Accommodations { get; set; }
        }
    }
}