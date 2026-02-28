using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using static BookingApp.WPF.Desktop.ViewModels.TourSessionOverviewViewModel;

namespace BookingApp.Services
{
    public class TourSessionService
    {
        private readonly ITourRepository _tourRepository;
        private readonly ITourSessionRepository _sessionRepository;
        private readonly ITouristRepository _touristRepository;
        private readonly ITourGuestRepository _guestRepository;
        private readonly ITourReservationRepository _reservationRepository;

        public TourSessionService(
            ITourRepository tourRepository,
            ITourSessionRepository sessionRepository,
            ITouristRepository touristRepository,
            ITourGuestRepository guestRepository,
            ITourReservationRepository reservationRepository)
        {
            _tourRepository = tourRepository;
            _sessionRepository = sessionRepository;
            _touristRepository = touristRepository;
            _guestRepository = guestRepository;
            _reservationRepository = reservationRepository;
        }

        public List<Tour> GetToursByGuide(int guideId) => _tourRepository.GetByGuideId(guideId);
        public List<TourSession> GetSessionsByGuide(int guideId) => _sessionRepository.GetSessionsByGuideId(guideId);
        public TourSession GetActiveSession(int guideId, List<Tour> tours) => _sessionRepository.GetActiveSessionByGuideId(guideId, tours);
        public void StartSession(Tour tour) => _sessionRepository.StartSession(tour);
        public void MarkNextKeyPoint(TourSession session, List<KeyPoint> keyPoints) => _sessionRepository.MarkNextKeyPoint(session, keyPoints);
        public void AddPresentTourist(TourSession session, int touristId, int keyPointId) => _sessionRepository.AddPresentTourist(session, touristId, keyPointId);
        public void EndSession(TourSession session) => _sessionRepository.EndSession(session);
        public Tourist GetTourist(int id) => _touristRepository.GetById(id);
        public TourGuest GetGuest(int id) => _guestRepository.GetById(id);
        public List<TourReservation> GetReservations() => _reservationRepository.GetAll();

        public List<TourDTO> GetTodayAvailableTours(int guideId)
        {
            var sessionsTourIds = GetSessionsByGuide(guideId).Select(s => s.TourId).ToHashSet();
            return GetToursByGuide(guideId).Select(t => new TourDTO(t))
                .Where(t => HasTodayStartTime(t) && IsNotInSession(t.Id, sessionsTourIds)).ToList();
        }

        private bool HasTodayStartTime(TourDTO tour) => tour.StartTimes.Any(st => st.StartTime.Date == DateTime.Now.Date);
        private bool IsNotInSession(int tourId, HashSet<int> sessionTourIds) => !sessionTourIds.Contains(tourId);

        public List<TouristDTO> GetGuestsToAdd(List<TourReservation> reservations, TourSessionDTO session)
        {
            var allGuestIds = reservations.Select(r => r.TouristId).Concat(reservations.SelectMany(r => r.TourGuestIds)).Distinct();
            return allGuestIds.Except(session.PresentTouristIds).Select(CreateTouristDTO).Where(dto => dto != null).ToList();
        }

        private TouristDTO CreateTouristDTO(int id)
        {
            var guest = GetGuest(id);
            if (guest != null)
            {
                var g = new TourGuestDTO(guest);
                return new TouristDTO { Id = id, Name = $"{g.Name} {g.Surname}" };
            }
            var tourist = GetTourist(id);
            return tourist != null ? new TouristDTO(tourist) : null;
        }

        public PresentTouristInfo GetPresentTouristInfo(int id, TourDTO tour, TourSessionDTO session)
        {
            var keyPointId = session.TouristJoinedAtKeyPointId.GetValueOrDefault(id);
            var keyPointName = tour?.KeyPoints.FirstOrDefault(kp => kp.Id == keyPointId)?.Name ?? "(nema)";

            var guest = GetGuest(id);
            if (guest != null)
            {
                var dto = new TourGuestDTO(guest);
                return new PresentTouristInfo { Name = $"{dto.Name} {dto.Surname}", JoinedKeyPointName = keyPointName };
            }

            var tourist = GetTourist(id);
            if (tourist != null)
            {
                var dto = new TouristDTO(tourist);
                return new PresentTouristInfo { Name = dto.Name, JoinedKeyPointName = keyPointName };
            }

            return null;
        }

        public void AddTouristToActiveSessionFull(int guideId, int tourId, int touristId, TourSessionDTO sessionDto)
        {
            var sessionModel = GetSessionsByGuide(guideId).FirstOrDefault(s => s.TourId == tourId)
                ?? throw new Exception("Nema aktivne sesije.");

            AddPresentTourist(sessionModel, touristId, sessionModel.CurrentKeyPointId);
            sessionDto.PresentTouristIds.Add(touristId);
            sessionDto.TouristJoinedAtKeyPointId[touristId] = sessionModel.CurrentKeyPointId;
        }

        public (bool Success, string Message, MessageBoxImage Icon) MarkNextKeyPoint(UserDTO guide, TourSessionDTO activeSession)
        {
            if (activeSession == null)
                return (false, "Nema aktivne ture.", MessageBoxImage.Warning);

            try
            {
                var tourDTO = new TourDTO(GetToursByGuide(guide.Id).First(t => t.Id == activeSession.TourId));
                var sessionModel = GetSessionsByGuide(guide.Id).FirstOrDefault(s => s.TourId == activeSession.TourId)
                    ?? throw new Exception("Nema aktivne sesije za ovu turu.");

                if (sessionModel.EndedAt != null)
                    return (false, "Sesija je već završena.", MessageBoxImage.Warning);

                MarkNextKeyPoint(sessionModel, tourDTO.KeyPoints.Select(kp => kp.ToKeyPoint()).ToList());
                activeSession.CurrentKeyPointId = sessionModel.CurrentKeyPointId;

                return (true, "Sledeća ključna tačka označena.", MessageBoxImage.Information);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("poslednja ključna tačka"))
            {
                return (true, "Označena je poslednja ključna tačka. Tura je završena.", MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, MessageBoxImage.Error);
            }
        }
    }
}