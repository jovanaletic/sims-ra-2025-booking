using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IReservationChangeRequestRepository
    {
        List<ReservationChangeRequest> GetAll();
        ReservationChangeRequest GetById(int id);
        ReservationChangeRequest Save(ReservationChangeRequest request);
        void Update(ReservationChangeRequest request);
    }
}

