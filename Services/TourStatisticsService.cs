using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class TourStatisticsService
    {
        private readonly ITourSessionRepository _sessionRepo;
        private readonly ITouristRepository _touristRepo;
        private readonly ITourGuestRepository _guestRepo;
        private readonly ITourRepository _tourRepo;
        private readonly ITourReservationRepository _reservationRepo;

        public TourStatisticsService(
            ITourSessionRepository sessionRepo,
            ITouristRepository touristRepo,
            ITourGuestRepository guestRepo,
            ITourRepository tourRepo,
            ITourReservationRepository reservationRepo)
        {
            _sessionRepo = sessionRepo;
            _touristRepo = touristRepo;
            _guestRepo = guestRepo;
            _tourRepo = tourRepo;
            _reservationRepo = reservationRepo;
        }

        public List<TourSessionDTO> GetSessionsByGuide(int guideId)
        {
            return _sessionRepo.GetAll()
                .Where(s => s.GuideId == guideId && s.EndedAt.HasValue)
                .Select(s => new TourSessionDTO(s))
                .ToList();
        }

        public List<int> GetYearsByGuide(int guideId)
        {
            return _sessionRepo.GetAll()
                .Where(s => s.GuideId == guideId && s.EndedAt.HasValue)
                .Select(s => s.EndedAt.Value.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
        }

        public List<Tourist> GetVisitors(TourSessionDTO sessionDto)
        {
            var allReservations = _reservationRepo.GetAll().Where(r => r.TourId == sessionDto.TourId).Select(r => new TourReservationDTO(r)).ToList();

            var visitors = new List<Tourist>();

            foreach (var resDto in allReservations)
            {
                AddVisitorIfNotExists(visitors, _touristRepo.GetById(resDto.TouristId));

                foreach (var guestId in resDto.TourGuestIds)
                {
                    var guest = _guestRepo.GetById(guestId);
                    if (guest != null)
                    {
                        AddVisitorIfNotExists(visitors, new Tourist
                        {
                            Id = guest.Id,
                            Name = guest.Name,
                            Surname = guest.Surname,
                            Age = guest.Age
                        });
                    }
                }
            }
            return visitors;
        }

        private void AddVisitorIfNotExists(List<Tourist> visitors, Tourist? candidate)
        {
            if (candidate != null && !visitors.Any(v => v.Id == candidate.Id))
            {
                visitors.Add(candidate);
            }
        }

        public string GetTourName(int tourId)
        {
            return _tourRepo.GetById(tourId)?.Name ?? "Nepoznata tura";
        }
    }
}
