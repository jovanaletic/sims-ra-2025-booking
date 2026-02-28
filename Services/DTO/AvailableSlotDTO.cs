using System;
using BookingApp.Services.DTO;

namespace BookingApp.Services.DTO
{
    public class AvailableSlotDTO
    {
        public AccommodationDTO Accommodation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationDays { get; set; }

        public AvailableSlotDTO()
        {
        }

        public AvailableSlotDTO(AccommodationDTO accommodation, DateTime startDate, DateTime endDate)
        {
            Accommodation = accommodation;
            StartDate = startDate;
            EndDate = endDate;
            DurationDays = (endDate - startDate).Days + 1;
        }
    }
}