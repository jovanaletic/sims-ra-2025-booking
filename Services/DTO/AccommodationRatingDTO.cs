using System;
using BookingApp.Domain.Model;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class AccommodationRatingDTO : INotifyPropertyChanged
    {
        public AccommodationRatingDTO() { }

        public AccommodationRatingDTO(AccommodationRating rating)
        {
            Id = rating.Id;
            Reservation = rating.Reservation != null ? new AccommodationReservationDTO(rating.Reservation) : null;
            Cleanliness = rating.Cleanliness;
            OwnerCorrectness = rating.OwnerCorrectness;
            Comment = rating.Comment;
            Images = rating.Images != null ? rating.Images.Select(i => new ImageDTO(i)).ToList() : new List<ImageDTO>();
        }

        public AccommodationRating ToAccommodationRating()
        {
            return new AccommodationRating
            {
                Id = Id,
                Reservation = Reservation?.ToAccommodationReservation(),
                Cleanliness = Cleanliness,
                OwnerCorrectness = OwnerCorrectness,
                Comment = Comment,
                Images = Images?.Select(i => i.ToImage()).ToList() ?? new List<Image>()
            };
        }

        public int Id { get; set; }

        private AccommodationReservationDTO _reservation;
        public AccommodationReservationDTO Reservation { get => _reservation; set { if (_reservation != value) { _reservation = value; OnPropertyChanged(); } } }

        private int _cleanliness;
        public int Cleanliness { get => _cleanliness; set { if (_cleanliness != value) { _cleanliness = value; OnPropertyChanged(); } } }

        private int _ownerCorrectness;
        public int OwnerCorrectness { get => _ownerCorrectness; set { if (_ownerCorrectness != value) { _ownerCorrectness = value; OnPropertyChanged(); } } }

        private string _comment;
        public string Comment { get => _comment; set { if (_comment != value) { _comment = value; OnPropertyChanged(); } } }

        private List<ImageDTO> _images = new List<ImageDTO>();
        public List<ImageDTO> Images { get => _images; set { if (_images != value) { _images = value; OnPropertyChanged(); } } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
