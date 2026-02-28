using System;
using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourPartRepository
    {
        List<ComplexTourPart> GetAll();
        ComplexTourPart GetById(int id);
        ComplexTourPart Save(ComplexTourPart complexTourPart);
        ComplexTourPart Update(ComplexTourPart complexTourPart);
        void Delete(ComplexTourPart complexTourPart);
        List<ComplexTourPart> GetByComplexTourRequestId(int complexTourRequestId);
        List<ComplexTourPart> GetByLocationId(int locationId);
        List<ComplexTourPart> GetByGuideId(int guideId);
        List<ComplexTourPart> GetByStatus(ComplexTourPart.TourPartStatus status);
        List<ComplexTourPart> GetPendingParts();
        List<ComplexTourPart> GetPartsForGuide(int guideId, DateTime startDate, DateTime endDate);
        List<ComplexTourPart> GetAvailablePartsForGuide(int guideId);
        void UpdateStatus(int id, ComplexTourPart.TourPartStatus status);
        void AssignGuide(int id, int guideId, DateTime scheduledDate);
        List<ComplexTourPart> GetConflictingParts(int complexTourRequestId, DateTime startDate, DateTime endDate);
    }
}