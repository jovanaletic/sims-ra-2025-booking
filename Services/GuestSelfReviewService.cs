using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class GuestSelfReviewService
    {
        private readonly IGuestRatingRepository _guestRatingRepository;
        private readonly IAccommodationReservationRepository _reservationRepository;
        private readonly IAccommodationRatingRepository _accommodationRatingRepository;

        public GuestSelfReviewService(
            IGuestRatingRepository guestRatingRepository,
            IAccommodationReservationRepository reservationRepository,
            IAccommodationRatingRepository accommodationRatingRepository)
        {
            _guestRatingRepository = guestRatingRepository;
            _reservationRepository = reservationRepository;
            _accommodationRatingRepository = accommodationRatingRepository;
        }

        public ObservableCollection<GuestRatingDTO> GetGuestRatings(UserDTO loggedInUser)
        {
            var allRatings = _guestRatingRepository.GetAll()
                .Select(r => new GuestRatingDTO(r))
                .ToList();

            var allReservations = _reservationRepository.GetAll()
                .Select(r => new AccommodationReservationDTO(r))
                .ToList();

            var myRatings = allRatings
                .Where(r => r.Reservation?.Guest?.Id == loggedInUser.Id)
                .ToList();

            return new ObservableCollection<GuestRatingDTO>(
                myRatings.Where(r => HasGuestRatedOwner(r.Reservation, loggedInUser)).ToList()
            );
        }

        private bool HasGuestRatedOwner(AccommodationReservationDTO reservation, UserDTO loggedInUser)
        {

            var ratings = _accommodationRatingRepository.GetAll()
                .Select(r => new AccommodationRatingDTO(r))
                .ToList();

            return ratings.Any(r => r.Reservation.Id == reservation.Id &&
                                    r.Reservation.Guest.Id == loggedInUser.Id);
        }

        public (double avgCleanliness, double avgRulesRespect) CalculateAverages(ObservableCollection<GuestRatingDTO> guestRatings)
        {
            if (guestRatings.Count > 0)
            {
                return (
                    Math.Round(guestRatings.Average(r => r.Cleanliness), 2),
                    Math.Round(guestRatings.Average(r => r.RulesRespect), 2)
                );
            }

            return (0, 0);
        }
    }
}
