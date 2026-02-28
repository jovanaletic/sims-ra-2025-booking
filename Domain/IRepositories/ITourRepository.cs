using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRepository
    {
        List<Tour> GetAll();
        Tour GetById(int id);
        Tour Save(Tour tour);
        Tour Create(Tour tour);
        Tour Update(Tour tour);
        void Delete(Tour tour);
        void Delete(int tourId);
        int NextId();
        List<Tour> GetByGuideId(int guideId);
        List<Tour> GetUpcomingTours();
        List<Tour> GetPastTours();
        List<Tour> GetAllWithDetails();
    }
}
