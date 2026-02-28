using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Serializer;

namespace BookingApp.Repository
{
    public class TourSessionRepository : ITourSessionRepository
    {
        private const string FilePath = "../../../Resources/Data/toursessions.csv";
        private readonly Serializer<TourSession> _serializer;
        private List<TourSession> _sessions;

        public TourSessionRepository()
        {
            _serializer = new Serializer<TourSession>();
            _sessions = _serializer.FromCSV(FilePath);
        }

        public List<TourSession> GetAll() => _sessions = _serializer.FromCSV(FilePath);

        public TourSession GetById(int id) => GetAll().FirstOrDefault(s => s.Id == id);

        public TourSession GetActiveSessionByGuideId(int guideId, List<Tour> allTours)
            => GetAll().FirstOrDefault(s => s.EndedAt == null && s.GuideId == guideId);

        public List<TourSession> GetActiveSessionsByGuideId(int guideId)
            => GetAll().Where(s => s.EndedAt == null && s.TourId != 0).ToList();

        public List<TourSession> GetSessionsByGuideId(int guideId)
            => GetAll().Where(s => s.EndedAt == null && s.GuideId == guideId).ToList();

        public TourSession StartSession(Tour tour)
        {
            var allSessions = GetAll();

            if (allSessions.Any(s => s.EndedAt == null && s.GuideId == tour.Guide.Id))
                throw new InvalidOperationException("Već postoji aktivna tura.");
            if (allSessions.Any(s => s.TourId == tour.Id && s.EndedAt != null))
                throw new InvalidOperationException("Tura je već završena i ne može biti ponovo pokrenuta.");

            var firstKeyPointId = tour.KeyPoints.OrderBy(kp => kp.Order).First().Id;

            var newSession = new TourSession
            {
                Id = NextId(),
                TourId = tour.Id,
                GuideId = tour.Guide.Id,
                StartedAt = DateTime.Now,
                EndedAt = null,
                CurrentKeyPointId = firstKeyPointId,
                PresentTouristIds = new List<int>(),
                MarkedKeyPointIds = new List<int> { firstKeyPointId }
            };

            allSessions.Add(newSession);
            _serializer.ToCSV(FilePath, allSessions);
            return newSession;
        }

        public void MarkNextKeyPoint(TourSession session, List<KeyPoint> tourKeyPoints)
        {
            if (session.EndedAt != null)
                throw new InvalidOperationException("Tura je završena.");

            var orderedKeyPoints = tourKeyPoints.OrderBy(kp => kp.Order).ToList();
            int currentIndex = orderedKeyPoints.FindIndex(kp => kp.Id == session.CurrentKeyPointId);

            if (currentIndex == -1)
                throw new InvalidOperationException("Trenutna ključna tačka nije validna.");

            if (currentIndex == orderedKeyPoints.Count - 1)
            {
                EndSession(session);
                throw new InvalidOperationException("Označena je poslednja ključna tačka. Tura je završena.");
            }

            var nextKeyPoint = orderedKeyPoints[currentIndex + 1];
            session.CurrentKeyPointId = nextKeyPoint.Id;
            session.MarkedKeyPointIds.Add(nextKeyPoint.Id);
            Save(session);
        }

        public void AddPresentTourist(TourSession session, int touristId, int keyPointId)
        {
            if (session.EndedAt != null)
                throw new InvalidOperationException("Tura je završena.");
            if (session.PresentTouristIds.Contains(touristId))
                throw new InvalidOperationException("Turista je već označen kao prisutan.");

            session.PresentTouristIds.Add(touristId);
            session.TouristJoinedAtKeyPointId[touristId] = keyPointId;
            Save(session);
        }

        public void EndSession(TourSession session)
        {
            if (session.EndedAt != null)
                throw new InvalidOperationException("Tura je već završena.");
            session.EndedAt = DateTime.Now;
            Save(session);
        }

        public void Save(TourSession session)
        {
            _sessions = _serializer.FromCSV(FilePath);
            int index = _sessions.FindIndex(s => s.Id == session.Id);
            if (index >= 0)
                _sessions[index] = session;
            else
                _sessions.Add(session);
            _serializer.ToCSV(FilePath, _sessions);
        }

        private int NextId()
        {
            var sessions = GetAll();
            return sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        }
    }
}
