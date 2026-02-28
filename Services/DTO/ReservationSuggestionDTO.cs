using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class ReservationSuggestionDTO : INotifyPropertyChanged
    {
        private string _display;
        public string Display
        {
            get => _display;
            set { if (_display != value) { _display = value; OnPropertyChanged(); } }
        }

        private DateTime _start;
        public DateTime Start
        {
            get => _start;
            set { if (_start != value) { _start = value; OnPropertyChanged(); } }
        }

        private DateTime _end;
        public DateTime End
        {
            get => _end;
            set { if (_end != value) { _end = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
