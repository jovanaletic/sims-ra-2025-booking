using BookingApp.Domain.Model;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourGuestRepository
    {
        List<TourGuest> GetAll();
        TourGuest GetById(int id);
        TourGuest Save(TourGuest guest);
        TourGuest Update(TourGuest guest);
        void Delete(TourGuest guest);
        int NextId();
    }
}
