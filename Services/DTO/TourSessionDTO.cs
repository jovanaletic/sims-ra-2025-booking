using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class TourSessionDTO : INotifyPropertyChanged
    {
        public TourSessionDTO()
        {
            PresentTouristIds = new List<int>();
            MarkedKeyPointIds = new List<int>();
            TouristJoinedAtKeyPointId = new Dictionary<int, int>();
        }

        public TourSessionDTO(TourSession session)
        {
            Id = session.Id;
            TourId = session.TourId;
            GuideId = session.GuideId;
            StartedAt = session.StartedAt;
            EndedAt = session.EndedAt;
            CurrentKeyPointId = session.CurrentKeyPointId;
            PresentTouristIds = new List<int>(session.PresentTouristIds);
            MarkedKeyPointIds = new List<int>(session.MarkedKeyPointIds);
            TouristJoinedAtKeyPointId = new Dictionary<int, int>(session.TouristJoinedAtKeyPointId);
        }

        public TourSession ToTourSession()
        {
            return new TourSession
            {
                Id = Id,
                TourId = TourId,
                GuideId = GuideId,
                StartedAt = StartedAt,
                EndedAt = EndedAt,
                CurrentKeyPointId = CurrentKeyPointId,
                PresentTouristIds = new List<int>(PresentTouristIds),
                MarkedKeyPointIds = new List<int>(MarkedKeyPointIds),
                TouristJoinedAtKeyPointId = new Dictionary<int, int>(TouristJoinedAtKeyPointId)
            };
        }

        public int Id { get; set; }
        public int TourId { get; set; }
        public int GuideId { get; set; }

        private DateTime _startedAt;
        public DateTime StartedAt
        {
            get => _startedAt;
            set { if (_startedAt != value) { _startedAt = value; OnPropertyChanged(); } }
        }

        private DateTime? _endedAt;
        public DateTime? EndedAt
        {
            get => _endedAt;
            set { if (_endedAt != value) { _endedAt = value; OnPropertyChanged(); } }
        }

        private int _currentKeyPointId;
        public int CurrentKeyPointId
        {
            get => _currentKeyPointId;
            set { if (_currentKeyPointId != value) { _currentKeyPointId = value; OnPropertyChanged(); } }
        }

        private List<int> _presentTouristIds;
        public List<int> PresentTouristIds
        {
            get => _presentTouristIds;
            set { _presentTouristIds = value; OnPropertyChanged(); }
        }

        private List<int> _markedKeyPointIds;
        public List<int> MarkedKeyPointIds
        {
            get => _markedKeyPointIds;
            set { _markedKeyPointIds = value; OnPropertyChanged(); }
        }

        private Dictionary<int, int> _touristJoinedAtKeyPointId;
        public Dictionary<int, int> TouristJoinedAtKeyPointId
        {
            get => _touristJoinedAtKeyPointId;
            set { _touristJoinedAtKeyPointId = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
