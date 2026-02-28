using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Services.DTO
{
    public class ForumCommentDTO : INotifyPropertyChanged
    {
        public ForumCommentDTO() { }

        public ForumCommentDTO(ForumComment comment)
        {
            Id = comment.Id;
            ForumId = comment.ForumId;
            CreationTime = comment.CreationTime;
            Text = comment.Text;
            User = comment.User != null ? new UserDTO(comment.User) : null;
            ReportCount = comment.ReportCount;  // DODATO
        }

        public ForumComment ToForumComment()
        {
            return new ForumComment
            {
                Id = Id,
                ForumId = ForumId,
                CreationTime = CreationTime,
                Text = Text,
                User = User?.ToUser(),
                ReportCount = ReportCount  // DODATO
            };
        }

        public int Id { get; set; }

        private int _forumId;
        public int ForumId
        {
            get => _forumId;
            set { if (_forumId != value) { _forumId = value; OnPropertyChanged(); } }
        }

        private DateTime _creationTime;
        public DateTime CreationTime
        {
            get => _creationTime;
            set { if (_creationTime != value) { _creationTime = value; OnPropertyChanged(); } }
        }

        private string _text;
        public string Text
        {
            get => _text;
            set { if (_text != value) { _text = value; OnPropertyChanged(); } }
        }

        private UserDTO _user;
        public UserDTO User
        {
            get => _user;
            set { if (_user != value) { _user = value; OnPropertyChanged(); } }
        }

        private bool _wasGuestAtLocation;
        public bool WasGuestAtLocation
        {
            get => _wasGuestAtLocation;
            set { if (_wasGuestAtLocation != value) { _wasGuestAtLocation = value; OnPropertyChanged(); } }
        }

        // NOVO - ReportCount
        private int _reportCount;
        public int ReportCount
        {
            get => _reportCount;
            set { if (_reportCount != value) { _reportCount = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}