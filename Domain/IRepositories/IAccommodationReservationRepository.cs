using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationReservationRepository
    {
        List<AccommodationReservation> GetAll();
        AccommodationReservation GetById(int id);
        List<AccommodationReservation> GetByAccommodationId(int accommodationId);
        AccommodationReservation Save(AccommodationReservation reservation);
        AccommodationReservation Update(AccommodationReservation reservation);
        void Delete(AccommodationReservation reservation);
        int NextId();
        List<AccommodationReservation> GetAllWithAccommodationOwners();
        bool IsPeriodReserved(int accommodationId, DateOnly newStart, DateOnly newEnd, int excludeReservationId = -1);
    }
}
