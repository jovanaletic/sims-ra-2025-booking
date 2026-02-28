using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class GuideTourService
    {
        private readonly ITourRepository _tourRepo;
        private readonly ITourSessionRepository _sessionRepo;

        public GuideTourService(ITourRepository tourRepo, ITourSessionRepository sessionRepo)
        {
            _tourRepo = tourRepo;
            _sessionRepo = sessionRepo;
        }

        public List<TourDTO> GetToursByGuide(UserDTO guide)
        {
            return _tourRepo.GetAllWithDetails()
                .Where(t => t.Guide.Id == guide.Id)
                .Select(t => new TourDTO(t))
                .ToList();
        }

        public void DeleteTour(TourDTO tour)
        {
            _tourRepo.Delete(tour.Id);
        }

        public List<TourSessionDTO> GetTourSessions(TourDTO tour)
        {
            return _sessionRepo.GetAll()
                .Where(s => s.TourId == tour.Id)
                .Select(s => new TourSessionDTO(s))
                .ToList();
        }

        public void EndSession(TourSessionDTO session)
        {
            session.EndedAt = DateTime.Now;
            _sessionRepo.EndSession(session.ToTourSession());
        }

        public bool CanCancelTour(TourDTO tour)
        {
            var now = DateTime.Now;
            var earliestStart = tour.StartTimes.Min(st => st.StartTime);

            // Ne može se otkazati ako je manje od 48 sati do početka
            if ((earliestStart - now) < TimeSpan.FromHours(48))
            {
                return false;
            }

            // Ne može se otkazati ako ima završene sesije
            var sessions = GetTourSessions(tour);
            if (sessions.Any(s => s.EndedAt.HasValue))
            {
                return false;
            }

            return true;
        }
        public bool HasFinishedSessions(TourDTO tour)
        {
            var sessions = GetTourSessions(tour);
            return sessions.Any(s => s.EndedAt.HasValue);
        }
    }
}
