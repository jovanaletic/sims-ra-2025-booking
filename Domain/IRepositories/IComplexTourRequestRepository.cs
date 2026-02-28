using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourRequestRepository
    {
        List<ComplexTourRequest> GetAll();
        ComplexTourRequest GetById(int id);
        ComplexTourRequest Save(ComplexTourRequest complexTourRequest);
        ComplexTourRequest Update(ComplexTourRequest complexTourRequest);
        void Delete(ComplexTourRequest complexTourRequest);
        List<ComplexTourRequest> GetByTouristId(int touristId);
        List<ComplexTourRequest> GetByStatus(ComplexTourRequest.ComplexTourRequestStatus status);
        List<ComplexTourRequest> GetPendingRequests();
        List<ComplexTourRequest> GetExpiredRequests();
        void UpdateStatus(int id, ComplexTourRequest.ComplexTourRequestStatus status);
    }
}