using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class TourGuestDTO : INotifyPropertyChanged
    {
        public TourGuestDTO() { }

        public TourGuestDTO(TourGuest guest)
        {
            Id = guest.Id;
            Name = guest.Name;
            Surname = guest.Surname;
            Age = guest.Age;
        }

        public TourGuest ToTourGuest()
        {
            return new TourGuest
            {
                Id = Id,
                Name = Name,
                Surname = Surname,
                Age = Age
            };
        }

        public int Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(); } }
        }

        private string _surname;
        public string Surname
        {
            get => _surname;
            set { if (_surname != value) { _surname = value; OnPropertyChanged(); } }
        }

        private int _age;
        public int Age
        {
            get => _age;
            set { if (_age != value) { _age = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
