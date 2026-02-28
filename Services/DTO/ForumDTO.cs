using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class ForumDTO : INotifyPropertyChanged
    {
        public ForumDTO()
        {
            Comments = new List<ForumCommentDTO>();
        }

        public ForumDTO(Forum forum)
        {
            Id = forum.Id;
            Title = forum.Title;
            Location = forum.Location != null ? new LocationDTO(forum.Location) : null;
            Creator = forum.Creator != null ? new UserDTO(forum.Creator) : null;
            CreationTime = forum.CreationTime;
            IsOpen = forum.IsOpen;
            Comments = new List<ForumCommentDTO>();
        }

        public Forum ToForum()
        {
            return new Forum
            {
                Id = Id,
                Title = Title,
                Location = Location?.ToLocation(),
                Creator = Creator?.ToUser(),
                CreationTime = CreationTime,
                IsOpen = IsOpen,
                Comments = Comments?.Select(c => new Comment
                {
                    Id = c.Id,
                    CreationTime = c.CreationTime,
                    Text = c.Text,
                    User = c.User?.ToUser()
                }).ToList() ?? new List<Comment>()
            };
        }

        public int Id { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set { if (_title != value) { _title = value; OnPropertyChanged(); } }
        }

        private LocationDTO _location;
        public LocationDTO Location
        {
            get => _location;
            set { if (_location != value) { _location = value; OnPropertyChanged(); } }
        }

        private UserDTO _creator;
        public UserDTO Creator
        {
            get => _creator;
            set { if (_creator != value) { _creator = value; OnPropertyChanged(); } }
        }

        private DateTime _creationTime;
        public DateTime CreationTime
        {
            get => _creationTime;
            set { if (_creationTime != value) { _creationTime = value; OnPropertyChanged(); } }
        }

        private bool _isOpen;
        public bool IsOpen
        {
            get => _isOpen;
            set { if (_isOpen != value) { _isOpen = value; OnPropertyChanged(); } }
        }

        private List<ForumCommentDTO> _comments;
        public List<ForumCommentDTO> Comments
        {
            get => _comments;
            set
            {
                if (_comments != value)
                {
                    _comments = value;
                    OnPropertyChanged();
                    // Automatski ažuriraj CommentCount kada se Comments promeni
                    CommentCount = _comments?.Count ?? 0;
                    // Ažuriraj IsUseful na osnovu broja komentara
                    UpdateUsefulStatus();
                }
            }
        }

        private int _commentCount;
        public int CommentCount
        {
            get => _commentCount;
            set
            {
                if (_commentCount != value)
                {
                    _commentCount = value;
                    OnPropertyChanged();
                    // Ažuriraj IsUseful kada se promeni broj komentara
                    UpdateUsefulStatus();
                }
            }
        }

        private bool _isUseful;
        public bool IsUseful
        {
            get => _isUseful;
            set
            {
                if (_isUseful != value)
                {
                    _isUseful = value;
                    OnPropertyChanged();
                }
            }
        }

        private void UpdateUsefulStatus()
        {
            if (Comments == null || Location == null)
            {
                IsUseful = false;
                return;
            }

            var ownerComments = Comments.Count(c => c.User?.Role == UserRole.Vlasnik);

            // Prebrojimo samo goste koji su stvarno bili na ovoj lokaciji i postavimo indikator
            var validGuestComments = UpdateGuestLocationIndicatorsAndCount();

            IsUseful = ownerComments >= 10 && validGuestComments >= 20;
        }

        private int UpdateGuestLocationIndicatorsAndCount()
        {
            if (Comments == null || Location == null)
                return 0;

            var guestComments = Comments.Where(c => c.User?.Role == UserRole.Gost).ToList();
            if (!guestComments.Any())
                return 0;

            var reservationRepo = new AccommodationReservationRepository();
            var accommodationRepo = new AccommodationRepository();

            // Uzmi sva smeštaje na ovoj lokaciji
            var accommodationsAtLocation = accommodationRepo.GetAll()
                .Where(a => a.Location != null && a.Location.Id == Location.Id)
                .Select(a => a.Id)
                .ToList();

            if (!accommodationsAtLocation.Any())
                return 0;

            var validGuestCommentsCount = 0;

            foreach (var guestComment in guestComments)
            {
                if (guestComment.User == null)
                {
                    guestComment.WasGuestAtLocation = false;
                    continue;
                }

                // Proverava da li je ovaj gost imao rezervaciju na bilo kom smeštaju na ovoj lokaciji
                var hasReservationAtLocation = reservationRepo.GetAll()
                    .Any(r => r.Guest != null &&
                             r.Guest.Id == guestComment.User.Id &&
                             r.Accommodation != null &&
                             accommodationsAtLocation.Contains(r.Accommodation.Id));

                guestComment.WasGuestAtLocation = hasReservationAtLocation;

                if (hasReservationAtLocation)
                {
                    validGuestCommentsCount++;
                }
            }

            return validGuestCommentsCount;
        }

        public string LocationDisplay => Location != null ? $"{Location.City}, {Location.Country}" : "";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}