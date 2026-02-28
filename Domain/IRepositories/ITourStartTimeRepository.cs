using BookingApp.Domain.Model;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourStartTimeRepository
    {
        List<TourStartTime> GetAll();
        TourStartTime GetById(int id);
        TourStartTime Save(TourStartTime startTime);
        TourStartTime Update(TourStartTime startTime);
        void Delete(TourStartTime startTime);
        int NextId();
    }
}
