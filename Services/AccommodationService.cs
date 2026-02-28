using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationService
    {
        private readonly IAccommodationRepository _accommodationRepository;
        private readonly ILocationRepository _locationRepository;
        private readonly IImageRepository _imageRepository;
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationAvailabilityService _availabilityService;

        public AccommodationService(IAccommodationRepository accommodationRepository,
                                    ILocationRepository locationRepository)
        {
            _accommodationRepository = accommodationRepository;
            _locationRepository = locationRepository;
            _reservationService = new AccommodationReservationService(new AccommodationReservationRepository());
            _availabilityService = new AccommodationAvailabilityService(_reservationService);
        }

        public AccommodationService(IAccommodationRepository accommodationRepository)
        {
            _accommodationRepository = accommodationRepository;
            _reservationService = new AccommodationReservationService(new AccommodationReservationRepository());
            _availabilityService = new AccommodationAvailabilityService(_reservationService);
        }

        public AccommodationService(
          IAccommodationRepository accommodationRepository,
          ILocationRepository locationRepository,
          IImageRepository imageRepository)
        {
            _accommodationRepository = accommodationRepository;
            _locationRepository = locationRepository;
            _imageRepository = imageRepository;
            _reservationService = new AccommodationReservationService(new AccommodationReservationRepository());
            _availabilityService = new AccommodationAvailabilityService(_reservationService);
        }

        public List<AccommodationDTO> GetAllAccommodations()
        {
            return _accommodationRepository.GetAll()
                .Select(a => new AccommodationDTO(a))
                .ToList();
        }

        public List<LocationDTO> GetAllLocations()
        {
            return _locationRepository.GetAll()
                .Select(l => new LocationDTO(l))
                .ToList();
        }

        public List<AccommodationDTO> GetAccommodationsByOwner(UserDTO owner)
        {
            return _accommodationRepository.GetAll()
                .Where(a => a.Owner != null && a.Owner.Id == owner.Id)
                .Select(a => new AccommodationDTO(a))
                .ToList();
        }

        public AccommodationDTO Save(AccommodationDTO dto)
        {
            var saved = _accommodationRepository.Save(dto.ToAccommodation());
            return new AccommodationDTO(saved);
        }

        public AccommodationDTO Update(AccommodationDTO dto)
        {
            var updated = _accommodationRepository.Update(dto.ToAccommodation());
            return new AccommodationDTO(updated);
        }

        public void Delete(AccommodationDTO dto)
        {
            _accommodationRepository.Delete(dto.ToAccommodation());
        }

        public AccommodationDTO GetById(int id)
        {
            var accommodation = _accommodationRepository.GetById(id);
            return accommodation != null ? new AccommodationDTO(accommodation) : null;
        }

        public int GenerateNewAccommodationId()
        {
            return _accommodationRepository.GetAll().Any()
                ? _accommodationRepository.GetAll().Max(a => a.Id) + 1
                : 1;
        }

        public LocationDTO EnsureLocationExists(LocationDTO locationDTO)
        {
            var location = _locationRepository.GetAll()
                .FirstOrDefault(l => l.City == locationDTO.City &&
                                     l.Country == locationDTO.Country);

            if (location == null)
                location = _locationRepository.Save(new Location(locationDTO.City, locationDTO.Country));

            return new LocationDTO(location);
        }

        public List<ImageDTO> SaveImages(List<string> paths, int accommodationId)
        {
            var images = _imageRepository.Save(paths, accommodationId);
            return images.Select(i => new ImageDTO(i)).ToList();
        }

        public void SaveAccommodation(AccommodationDTO dto, LocationDTO location, List<ImageDTO> images)
        {
            dto.Location = location;
            dto.Images = images;
            _accommodationRepository.Save(dto.ToAccommodation());
        }

        public List<AccommodationDTO> ApplyFilters(
                List<AccommodationDTO> results,
                string name,
                string city,
                string country,
                string typeString,
                string guestsText,
                string daysText)
        {
            var filter = new AccommodationFilter(name, city, country, typeString, guestsText, daysText);
            return filter.Apply(results);
        }

        public List<AvailableSlotDTO> FindAvailableSlots(int guests, int days, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var eligibleAccommodations = GetAllAccommodations()
                .Where(acc => acc.MaxGuests >= guests && acc.MinReservationDays <= days)
                .ToList();

            return _availabilityService.FindAvailableSlots(eligibleAccommodations, days, fromDate, toDate);
        }

        public bool IsAccommodationAvailable(int accommodationId, DateTime startDate, DateTime endDate)
        {
            return _availabilityService.IsAccommodationAvailable(accommodationId, startDate, endDate);
        }

        public List<AvailableSlotDTO> FindAlternativeSlots(int accommodationId, DateTime startDate, DateTime endDate)
        {
            var accommodation = GetById(accommodationId);
            if (accommodation == null) return new List<AvailableSlotDTO>();

            return _availabilityService.FindAlternativeSlots(accommodation, startDate, endDate);
        }
    }
}