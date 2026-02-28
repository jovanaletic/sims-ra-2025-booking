using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourRequestService
    {
        private readonly ITourRequestRepository _tourRequestRepository;
        private readonly IParticipantInfoRepository _participantRepository;
        private readonly ITourReservationRepository _reservationRepository;
        private readonly ILocationRepository _locationRepository;

        public TourRequestService(
            ITourRequestRepository tourRequestRepository,
            IParticipantInfoRepository participantRepository,
            ITourReservationRepository reservationRepository,
            ILocationRepository locationRepository)
        {
            _tourRequestRepository = tourRequestRepository;
            _participantRepository = participantRepository;
            _reservationRepository = reservationRepository;
            _locationRepository = locationRepository;
        }

        public List<TourRequestDTO> GetFilteredTourRequests(TourRequestFilterDTO filter)
        {
            UpdateExpiredRequests();
            var requests = _tourRequestRepository.GetByStatus(TourRequest.TourRequestStatus.Pending);
            requests = ApplyFilters(requests, filter).OrderByDescending(r => r.CreatedAt).ToList();
            return ConvertToDTO(requests);
        }

        public TourRequestDTO AcceptTourRequest(int requestId, int guideId, DateTime scheduledDate)
        {
            var tourRequest = _tourRequestRepository.GetById(requestId);
            ValidateTourRequest(tourRequest, scheduledDate, guideId);

            tourRequest.Status = TourRequest.TourRequestStatus.Accepted;
            tourRequest.GuideId = guideId;
            tourRequest.ScheduledDate = scheduledDate;

            var updatedRequest = _tourRequestRepository.Update(tourRequest);
            CreateTourReservation(updatedRequest);

            return CreateDTO(updatedRequest);
        }

        public TourRequestDTO GetTourRequestById(int id)
        {
            var request = _tourRequestRepository.GetById(id) ?? throw new ArgumentException("Zahtev za turu ne postoji.");
            return CreateDTO(request);
        }

        public List<TourRequestDTO> GetPendingRequests()
        {
            UpdateExpiredRequests();
            var requests = _tourRequestRepository.GetByStatus(TourRequest.TourRequestStatus.Pending)
                .OrderByDescending(r => r.CreatedAt).ToList();
            return ConvertToDTO(requests);
        }
        public List<TourRequestDTO> GetAllTourRequests() => ConvertToDTO(_tourRequestRepository.GetAll());
        public void UpdateExpiredRequests()
        {
            var cutoffDate = DateTime.Now.AddHours(-48);
            var expiredRequests = _tourRequestRepository.GetAll()
                .Where(r => r.Status == TourRequest.TourRequestStatus.Pending && r.StartDate <= cutoffDate);

            foreach (var request in expiredRequests)
            {
                request.Status = TourRequest.TourRequestStatus.Invalid;
                _tourRequestRepository.Update(request);
            }
        }
        public bool IsGuideAvailable(int guideId, DateTime date)
        {
            var guideRequests = _tourRequestRepository.GetByGuideId(guideId);
            return !guideRequests.Any(r => IsAcceptedOnDate(r, date));
        }
        private List<TourRequest> ApplyFilters(List<TourRequest> requests, TourRequestFilterDTO filter)
        {
            var filtered = requests.AsEnumerable();
            if (!string.IsNullOrEmpty(filter.Location))
                filtered = filtered.Where(r => MatchesLocation(r, filter.Location));
            if (filter.NumberOfPeople.HasValue)
                filtered = filtered.Where(r => r.NumberOfPeople == filter.NumberOfPeople.Value);
            if (!string.IsNullOrEmpty(filter.Language))
                filtered = filtered.Where(r => r.Language.ToLower().Contains(filter.Language.ToLower()));
            filtered = ApplyDateFilter(filtered, filter);
            return filtered.ToList();
        }
        private IEnumerable<TourRequest> ApplyDateFilter(IEnumerable<TourRequest> requests, TourRequestFilterDTO filter)
        {
            var hasDateFrom = filter.DateFrom.HasValue;
            var hasDateTo = filter.DateTo.HasValue;
          if (hasDateFrom && hasDateTo)
                return requests.Where(r => r.StartDate <= filter.DateTo.Value && r.EndDate >= filter.DateFrom.Value);
            if (hasDateFrom)
                return requests.Where(r => r.EndDate >= filter.DateFrom.Value);
            if (hasDateTo)
                return requests.Where(r => r.StartDate <= filter.DateTo.Value);
            return requests;
        }
        private bool MatchesLocation(TourRequest request, string filterLocation)
        {
            var location = _locationRepository.GetById(request.LocationId);
            var lowerFilter = filterLocation.ToLower();
            return location.City.ToLower().Contains(lowerFilter) ||
                   location.Country.ToLower().Contains(lowerFilter) ||
                   $"{location.City}, {location.Country}".ToLower().Contains(lowerFilter);
        }
        private void ValidateTourRequest(TourRequest tourRequest, DateTime scheduledDate, int guideId)
        {
            if (tourRequest == null)
                throw new ArgumentException("Zahtev za turu ne postoji.");
            if (tourRequest.Status != TourRequest.TourRequestStatus.Pending)
                throw new InvalidOperationException("Zahtev za turu nije na čekanju.");
            var isDateInRange = scheduledDate.Date >= tourRequest.StartDate.Date && scheduledDate.Date <= tourRequest.EndDate.Date;
            if (!isDateInRange)
                throw new ArgumentException("Zakazani datum mora biti u opsegu datuma koje je turista naveo.");
             if (!IsGuideAvailable(guideId, scheduledDate))
                throw new InvalidOperationException("Vodič nije slobodan u izabranom terminu.");
        }
        private bool IsAcceptedOnDate(TourRequest request, DateTime date)
        {
            var isAccepted = request.Status == TourRequest.TourRequestStatus.Accepted;
            var hasScheduledDate = request.ScheduledDate.HasValue;
            var isSameDate = hasScheduledDate && request.ScheduledDate.Value.Date == date.Date;
            return isAccepted && hasScheduledDate && isSameDate;
        }
        private List<TourRequestDTO> ConvertToDTO(IEnumerable<TourRequest> requests) =>
            requests.Select(CreateDTO).ToList();
        private TourRequestDTO CreateDTO(TourRequest request)
        {
            var requestDto = new TourRequestDTO(request);
            var participants = _participantRepository.GetByTourRequestId(request.Id);
            requestDto.Participants = participants.Select(p => new ParticipantInfoDTO(p)).ToList();
            return requestDto;
        }
        private string FormatLocationName(Location location) =>
            location != null ? $"{location.City}, {location.Country}" : "";
        private void CreateTourReservation(TourRequest tourRequest)
        {
            var reservation = new TourReservation(0, tourRequest.Id, tourRequest.TouristId,
                tourRequest.NumberOfPeople, new List<int> { 2, 3 });
            _reservationRepository.Save(reservation);
        }
    }
}