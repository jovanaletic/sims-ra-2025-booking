using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourReservationRepository
    {
        List<TourReservation> GetAll();
        List<TourReservation> GetByTourId(int tourId);
        List<TourReservation> GetByTouristId(int touristId);
        TourReservation GetById(int id);
        TourReservation Save(TourReservation reservation);
        TourReservation Update(TourReservation reservation);
        void Delete(TourReservation reservation);
    }
}
