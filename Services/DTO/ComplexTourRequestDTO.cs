using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using BookingApp.Domain.Model;

namespace BookingApp.Services.DTO
{
    public class ComplexTourRequestDTO : INotifyPropertyChanged
    {
        public ComplexTourRequestDTO()
        {
            TourParts = new List<ComplexTourPartDTO>();
            CreatedAt = DateTime.Now;
            Status = ComplexTourRequest.ComplexTourRequestStatus.Pending;
        }

        public ComplexTourRequestDTO(ComplexTourRequest request)
        {
            Id = request.Id;
            TouristId = request.TouristId;
            CreatedAt = request.CreatedAt;
            Status = request.Status;

           
            TourParts = request.TourParts?.Select(tp => new ComplexTourPartDTO(tp)).ToList() ?? new List<ComplexTourPartDTO>();

            
            if (request.Tourist != null)
            {
                TouristName = $"{request.Tourist.Username}";
            }
        }

        public ComplexTourRequest ToComplexTourRequest()
        {
            return new ComplexTourRequest
            {
                Id = Id,
                TouristId = TouristId,
                CreatedAt = CreatedAt,
                Status = Status,
                TourParts = TourParts?.Select(tp => tp.ToComplexTourPart()).ToList() ?? new List<ComplexTourPart>()
            };
        }

        public int Id { get; set; }

        private int _touristId;
        public int TouristId
        {
            get => _touristId;
            set { if (_touristId != value) { _touristId = value; OnPropertyChanged(); } }
        }

        private string _touristName;
        public string TouristName
        {
            get => _touristName;
            set { if (_touristName != value) { _touristName = value; OnPropertyChanged(); } }
        }

        private DateTime _createdAt;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set { if (_createdAt != value) { _createdAt = value; OnPropertyChanged(); } }
        }

        private ComplexTourRequest.ComplexTourRequestStatus _status;
        public ComplexTourRequest.ComplexTourRequestStatus Status
        {
            get => _status;
            set { if (_status != value) { _status = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); } }
        }

        private List<ComplexTourPartDTO> _tourParts;
        public List<ComplexTourPartDTO> TourParts
        {
            get => _tourParts;
            set { if (_tourParts != value) { _tourParts = value; OnPropertyChanged(); } }
        }

        public string StatusText
        {
            get => Status switch
            {
                ComplexTourRequest.ComplexTourRequestStatus.Pending => "Na čekanju",
                ComplexTourRequest.ComplexTourRequestStatus.Accepted => "Prihvaćen",
                ComplexTourRequest.ComplexTourRequestStatus.Invalid => "Nevažeći",
                ComplexTourRequest.ComplexTourRequestStatus.Cancelled => "Otkazan",
                _ => "Nepoznato"
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
