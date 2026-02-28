using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Model;

namespace BookingApp.Services.DTO
{
    public class KeyPointDTO : INotifyPropertyChanged
    {
        public KeyPointDTO() { }

        public KeyPointDTO(KeyPoint keyPoint)
        {
            Id = keyPoint.Id;
            Name = keyPoint.Name;
            Order = keyPoint.Order;
        }

        public KeyPoint ToKeyPoint()
        {
            return new KeyPoint
            {
                Id = Id,
                Name = Name,
                Order = Order
            };
        }

        private int _id;
        public int Id
        {
            get => _id;
            set { if (_id != value) { _id = value; OnPropertyChanged(); } }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(); } }
        }

        private int _order;
        public int Order
        {
            get => _order;
            set { if (_order != value) { _order = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
