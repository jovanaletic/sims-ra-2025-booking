using System;
using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRequestRepository
    {
        List<TourRequest> GetAll();
        TourRequest GetById(int id);
        TourRequest Save(TourRequest tourRequest);
        TourRequest Update(TourRequest tourRequest);
        void Delete(TourRequest tourRequest);
        int NextId();

     
        List<TourRequest> GetByTouristId(int touristId);
        List<TourRequest> GetByGuideId(int guideId);
        List<TourRequest> GetByStatus(TourRequest.TourRequestStatus status);
    }
}