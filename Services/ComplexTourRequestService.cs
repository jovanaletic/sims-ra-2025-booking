using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class ComplexTourRequestService
    {
        private readonly IComplexTourPartRepository _complexTourPartRepository;
        private readonly IComplexTourRequestRepository _complexTourRequestRepository;
        private readonly ITourRepository _tourRepository;

        public ComplexTourRequestService(
            IComplexTourPartRepository complexTourPartRepository,
            IComplexTourRequestRepository complexTourRequestRepository,
            ITourRepository tourRepository)
        {
            _complexTourPartRepository = complexTourPartRepository;
            _complexTourRequestRepository = complexTourRequestRepository;
            _tourRepository = tourRepository;
        }

        public List<ComplexTourPartDTO> GetAvailablePartsForGuide(int guideId) =>
            _complexTourPartRepository.GetAll().Select(part => CreatePartDTO(part, guideId)).ToList();

        public List<AvailableTimeSlotDTO> GetAvailableSlotsForGuidePart(int guideId, int tourPartId)
        {
            var tourPart = _complexTourPartRepository.GetById(tourPartId);
            return tourPart == null ? new List<AvailableTimeSlotDTO>() :
                GetAvailableTimeSlotsForGuidePart(guideId, tourPart).Select(date => new AvailableTimeSlotDTO(date, tourPartId)).ToList();
        }

        public bool AcceptTourPart(int guideId, int tourPartId, DateTime scheduledDate)
        {
            var tourPart = _complexTourPartRepository.GetById(tourPartId);
            return CanAcceptTourPart(tourPart, guideId, scheduledDate) && ProcessTourPartAcceptance(tourPartId, guideId, scheduledDate, tourPart.ComplexTourRequestId);
        }

        public void RefreshDataFromFile()
        {
            RefreshRepository(_complexTourPartRepository);
            RefreshRepository(_complexTourRequestRepository);
            RefreshRepository(_tourRepository);
        }

        private ComplexTourPartDTO CreatePartDTO(ComplexTourPart part, int guideId)
        {
            var dto = new ComplexTourPartDTO(part)
            {
                IsAcceptedByThisGuide = IsAcceptedByGuide(part, guideId),
                IsAcceptedByAnotherGuide = IsAcceptedByAnotherGuide(part, guideId),
                CanGuideAccept = CanGuideAcceptPart(part, guideId),
                HasAvailableSlots = false
            };

            if (dto.CanGuideAccept && part.Status == ComplexTourPart.TourPartStatus.Pending)
            {
                dto.HasAvailableSlots = GetAvailableTimeSlotsForGuidePart(guideId, part).Any();
            }

            return dto;
        }

        private bool IsAcceptedByAnotherGuide(ComplexTourPart part, int guideId)
        {
            return part.Status == ComplexTourPart.TourPartStatus.Accepted
                   && part.GuideId.HasValue
                   && part.GuideId.Value != guideId;
        }

        private bool IsAcceptedByGuide(ComplexTourPart part, int guideId) =>
            part.GuideId == guideId && part.Status == ComplexTourPart.TourPartStatus.Accepted;

        private bool CanGuideAcceptPart(ComplexTourPart part, int guideId)
        {
            var hasAccepted = HasGuideAcceptedPartOfThisComplexTour(guideId, part.ComplexTourRequestId);
            var isPending = part.Status == ComplexTourPart.TourPartStatus.Pending;
            return !hasAccepted && isPending;
        }

        private bool ProcessTourPartAcceptance(int tourPartId, int guideId, DateTime scheduledDate, int complexTourRequestId)
        {
            _complexTourPartRepository.AssignGuide(tourPartId, guideId, scheduledDate);
            UpdateComplexTourRequestStatus(complexTourRequestId);
            return true;
        }

        private bool CanAcceptTourPart(ComplexTourPart tourPart, int guideId, DateTime scheduledDate)
        {
            var isValid = tourPart != null;
            var hasNotAccepted = !HasGuideAcceptedPartOfThisComplexTour(guideId, tourPart?.ComplexTourRequestId ?? 0);
            var hasAvailableSlot = tourPart != null && HasAvailableSlot(guideId, tourPart, scheduledDate);
            return isValid && hasNotAccepted && hasAvailableSlot;
        }

        private bool HasAvailableSlot(int guideId, ComplexTourPart tourPart, DateTime scheduledDate) =>
            GetAvailableTimeSlotsForGuidePart(guideId, tourPart).Any(date => date.Date == scheduledDate.Date);

        private bool HasGuideAcceptedPartOfThisComplexTour(int guideId, int complexTourRequestId) =>
            _complexTourPartRepository.GetByComplexTourRequestId(complexTourRequestId)
                .Any(p => p.GuideId == guideId && p.Status == ComplexTourPart.TourPartStatus.Accepted);

        private List<DateTime> GetAvailableTimeSlotsForGuidePart(int guideId, ComplexTourPart tourPart)
        {
            var guideBusyDates = GetGuideBusyDates(guideId, tourPart.StartDate, tourPart.EndDate);
            var conflictingParts = _complexTourPartRepository.GetConflictingParts(tourPart.ComplexTourRequestId, tourPart.StartDate, tourPart.EndDate);

            // NOVO: Uzmi datume već prihvaćenih delova iste složene ture
            var occupiedDatesForComplexTour = GetOccupiedDatesForComplexTour(tourPart.ComplexTourRequestId);

            return EnumerateDates(tourPart.StartDate, tourPart.EndDate)
                .Where(date => IsDateAvailable(date, guideBusyDates, conflictingParts, occupiedDatesForComplexTour))
                .ToList();
        }

        // NOVA METODA
        private List<DateTime> GetOccupiedDatesForComplexTour(int complexTourRequestId)
        {
            return _complexTourPartRepository.GetByComplexTourRequestId(complexTourRequestId)
                .Where(p => p.Status == ComplexTourPart.TourPartStatus.Accepted && p.ScheduledDate.HasValue)
                .Select(p => p.ScheduledDate.Value.Date)
                .Distinct()
                .ToList();
        }

        // IZMENA: Dodaj treći parametar
        private bool IsDateAvailable(DateTime date, List<DateTime> busyDates, List<ComplexTourPart> conflictingParts, List<DateTime> occupiedDatesForComplexTour)
        {
            var guideIsFree = !busyDates.Contains(date.Date);
            var noConflict = !DoesDateConflictWithAcceptedParts(date, conflictingParts);
            var notOccupiedByComplexTour = !occupiedDatesForComplexTour.Contains(date.Date); // NOVO

            return guideIsFree && noConflict && notOccupiedByComplexTour;
        }

        private List<DateTime> GetGuideBusyDates(int guideId, DateTime startDate, DateTime endDate) =>
            _complexTourPartRepository.GetByGuideId(guideId)
                .Where(p => IsPartAcceptedInDateRange(p, startDate, endDate))
                .Select(p => p.ScheduledDate.Value.Date)
                .Distinct()
                .ToList();

        private bool IsPartAcceptedInDateRange(ComplexTourPart part, DateTime startDate, DateTime endDate)
        {
            var isAccepted = part.Status == ComplexTourPart.TourPartStatus.Accepted;
            var hasScheduledDate = part.ScheduledDate.HasValue;
            var isInRange = hasScheduledDate && part.ScheduledDate.Value >= startDate && part.ScheduledDate.Value <= endDate;
            return isAccepted && hasScheduledDate && isInRange;
        }

        private bool DoesDateConflictWithAcceptedParts(DateTime date, List<ComplexTourPart> conflictingParts) =>
            conflictingParts.Any(p => IsPartScheduledOnDate(p, date));

        private bool IsPartScheduledOnDate(ComplexTourPart part, DateTime date)
        {
            var isAccepted = part.Status == ComplexTourPart.TourPartStatus.Accepted;
            var hasScheduledDate = part.ScheduledDate.HasValue;
            var isSameDate = hasScheduledDate && part.ScheduledDate.Value.Date == date.Date;
            return isAccepted && hasScheduledDate && isSameDate;
        }

        private IEnumerable<DateTime> EnumerateDates(DateTime startDate, DateTime endDate)
        {
            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
                yield return date;
        }

        private void RefreshRepository(object repository) =>
            repository.GetType().GetMethod("Refresh")?.Invoke(repository, null);

        private void UpdateComplexTourRequestStatus(int complexTourRequestId)
        {
            var complexTourRequest = _complexTourRequestRepository.GetById(complexTourRequestId);
            var allAccepted = complexTourRequest?.AreAllPartsAccepted() == true;
            if (allAccepted)
                _complexTourRequestRepository.UpdateStatus(complexTourRequestId, ComplexTourRequest.ComplexTourRequestStatus.Accepted);
        }
    }
}