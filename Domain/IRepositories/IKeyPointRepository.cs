using BookingApp.Domain.Model;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface IKeyPointRepository
    {
        List<KeyPoint> GetAll();
        KeyPoint GetById(int id);
        KeyPoint Save(KeyPoint keyPoint);
        KeyPoint Update(KeyPoint keyPoint);
        void Delete(KeyPoint keyPoint);
        int NextId();
    }
}
