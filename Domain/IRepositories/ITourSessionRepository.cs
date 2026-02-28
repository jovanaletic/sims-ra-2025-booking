using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourSessionRepository
    {
        List<TourSession> GetAll();
        TourSession GetById(int id);
        TourSession GetActiveSessionByGuideId(int guideId, List<Tour> allTours);
        TourSession StartSession(Tour tour);
        void MarkNextKeyPoint(TourSession session, List<KeyPoint> tourKeyPoints);
        void AddPresentTourist(TourSession session, int touristId, int keyPointId);
        void EndSession(TourSession session);
        void Save(TourSession session);
        List<TourSession> GetActiveSessionsByGuideId(int guideId);
        List<TourSession> GetSessionsByGuideId(int guideId);
    }
}
