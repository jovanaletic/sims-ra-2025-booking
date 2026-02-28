using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class ParticipantInfoDTO : INotifyPropertyChanged
    {
        public ParticipantInfoDTO() { }

        public ParticipantInfoDTO(ParticipantInfo participant)
        {
            Id = participant.Id;
            FirstName = participant.FirstName;
            LastName = participant.LastName;
            Age = participant.Age;
            TourRequestId = participant.TourRequestId;
        }

        public int Id { get; set; }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { if (_firstName != value) { _firstName = value; OnPropertyChanged(); } }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { if (_lastName != value) { _lastName = value; OnPropertyChanged(); } }
        }

        private int _age;
        public int Age
        {
            get => _age;
            set { if (_age != value) { _age = value; OnPropertyChanged(); } }
        }

        private int _tourRequestId;
        public int TourRequestId
        {
            get => _tourRequestId;
            set { if (_tourRequestId != value) { _tourRequestId = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    }
}
