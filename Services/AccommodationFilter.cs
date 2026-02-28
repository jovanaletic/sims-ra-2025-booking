using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class AccommodationFilter
    {
        private readonly string _name;
        private readonly string _city;
        private readonly string _country;
        private readonly string _typeString;
        private readonly int? _guests;
        private readonly int? _days;

        public AccommodationFilter(string name, string city, string country,
                                   string typeString, string guestsText, string daysText)
        {
            _name = name;
            _city = city;
            _country = country;
            _typeString = typeString;
            _guests = int.TryParse(guestsText, out int g) ? g : (int?)null;
            _days = int.TryParse(daysText, out int d) ? d : (int?)null;
        }

        public List<AccommodationDTO> Apply(List<AccommodationDTO> accommodations)
        {
            var results = accommodations;

            if (!string.IsNullOrEmpty(_name))
                results = results.Where(a => a.Name.ToLower().Contains(_name.ToLower())).ToList();

            if (!string.IsNullOrEmpty(_city))
                results = results.Where(a => a.Location?.City.ToLower().Contains(_city.ToLower()) ?? false).ToList();

            if (!string.IsNullOrEmpty(_country))
                results = results.Where(a => a.Location?.Country.ToLower().Contains(_country.ToLower()) ?? false).ToList();

            if (!string.IsNullOrEmpty(_typeString) && Enum.TryParse(_typeString, out AccommodationType parsedType))
                results = results.Where(a => a.Type == parsedType).ToList();

            if (_guests.HasValue)
                results = results.Where(a => _guests.Value <= a.MaxGuests).ToList();

            if (_days.HasValue)
                results = results.Where(a => _days.Value >= a.MinReservationDays).ToList();

            return results;
        }
    }
}