using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class TouristDTO : INotifyPropertyChanged
    {
        public TouristDTO() { }

        public TouristDTO(Tourist tourist)
        {
            Id = tourist.Id;
            UserId = tourist.UserId;
            Name = tourist.Name;
            Surname = tourist.Surname;
            Age = tourist.Age;
        }

        public Tourist ToTourist()
        {
            return new Tourist
            {
                Id = Id,
                UserId = UserId,
                Name = Name,
                Surname = Surname,
                Age = Age
            };
        }

        public int Id { get; set; }

        private int _userId;
        public int UserId
        {
            get => _userId;
            set { if (_userId != value) { _userId = value; OnPropertyChanged(); } }
        }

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
