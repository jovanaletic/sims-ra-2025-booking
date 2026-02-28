using BookingApp.Domain.Model;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface ITouristRepository
    {
        List<Tourist> GetAll();
        Tourist GetById(int id);
        Tourist GetByUserId(int userId);
        Tourist Save(Tourist tourist);
        Tourist Update(Tourist tourist);
        void Delete(Tourist tourist);
        int NextId();
    }
}