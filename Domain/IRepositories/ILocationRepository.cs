using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface ILocationRepository
    {
        List<Location> GetAll();
        Location GetById(int id);
        Location Save(Location location);
        Location Update(Location location);
        void Delete(Location location);
    }
}
