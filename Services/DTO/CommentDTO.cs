using BookingApp.Domain.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class CommentDTO : INotifyPropertyChanged
    {
        public CommentDTO() { }

        public CommentDTO(Comment comment)
        {
            Id = comment.Id;
            CreationTime = comment.CreationTime;
            Text = comment.Text;
            User = comment.User != null ? new UserDTO(comment.User) : null;
        }

        public Comment ToComment()
        {
            return new Comment
            {
                Id = Id,
                CreationTime = CreationTime,
                Text = Text,
                User = User?.ToUser()
            };
        }

        public int Id { get; set; }

        private DateTime _creationTime;
        public DateTime CreationTime { get => _creationTime; set { if (_creationTime != value) { _creationTime = value; OnPropertyChanged(); } } }

        private string _text;
        public string Text { get => _text; set { if (_text != value) { _text = value; OnPropertyChanged(); } } }

        private UserDTO _user;
        public UserDTO User { get => _user; set { if (_user != value) { _user = value; OnPropertyChanged(); } } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
