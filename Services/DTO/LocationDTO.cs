using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class LocationDTO : INotifyPropertyChanged
    {
        public LocationDTO() { }

        public LocationDTO(Location location)
        {
            Id = location.Id;
            City = location.City;
            Country = location.Country;
        }

        public Location ToLocation()
        {
            return new Location
            {
                Id = Id,
                City = City,
                Country = Country
            };
        }

        public int Id { get; set; }

        private string _city;
        public string City
        {
            get => _city;
            set { if (_city != value) { _city = value; OnPropertyChanged(); } }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { if (_country != value) { _country = value; OnPropertyChanged(); } }
        }

        public string LocationDisplay => $"{City}, {Country}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}