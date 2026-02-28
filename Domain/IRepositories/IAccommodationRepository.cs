using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationRepository
    {
        List<Accommodation> GetAll();
        Accommodation GetById(int id);
        Accommodation Save(Accommodation accommodation);
        Accommodation Update(Accommodation accommodation);
        void Delete(Accommodation accommodation);
    }
}
