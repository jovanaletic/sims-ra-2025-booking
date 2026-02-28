using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IImageRepository
    {
        List<Image> Save(List<string> relativePaths, int accommodationId);
        List<Image> GetByAccommodationId(int accommodationId);
    }
}
