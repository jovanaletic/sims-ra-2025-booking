using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class ForumDetailsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly ForumService _forumService;
        private ForumDTO _forum;
        private ObservableCollection<ForumCommentDisplayDTO> _comments;
        private string _newCommentText;

        public UserDTO CurrentUser => _currentUser;  // DODATO za pristup iz View-a

        public ForumDTO Forum
        {
            get => _forum;
            set
            {
                _forum = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ForumCommentDisplayDTO> Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged();
            }
        }

        public string NewCommentText
        {
            get => _newCommentText;
            set
            {
                _newCommentText = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCommentCommand { get; }
        public ICommand ReportCommentCommand { get; }  // NOVO

        public ForumDetailsViewModel(UserDTO currentUser, ForumDTO forum)
        {
            _currentUser = currentUser;
            _forum = forum;
            _forumService = new ForumService();

            AddCommentCommand = new RelayCommand<object>(_ => AddComment(), _ => CanAddComment());
            ReportCommentCommand = new RelayCommand<ForumCommentDisplayDTO>(ReportComment, CanReportComment);  // NOVO

            LoadComments();
        }

        private void LoadComments()
        {
            var forumWithComments = _forumService.GetForumWithComments(_forum.Id);
            if (forumWithComments != null)
            {
                Forum = forumWithComments;
                SetGuestLocationIndicators();

                var displayComments = Forum.Comments.Select(c => new ForumCommentDisplayDTO
                {
                    Id = c.Id,
                    ForumId = c.ForumId,
                    CreationTime = c.CreationTime,
                    Text = c.Text,
                    User = c.User,
                    WasGuestAtLocation = c.WasGuestAtLocation,
                    UserType = c.User.Role == UserRole.Vlasnik ? " (Vlasnik)" : " (Gost)",
                    IsOwner = c.User.Role == UserRole.Vlasnik,
                    FormattedCreationTime = c.CreationTime.ToString("dd/MM/yyyy HH:mm"),
                    ReportCount = c.ReportCount  // DODATO
                }).OrderBy(c => c.CreationTime);

                Comments = new ObservableCollection<ForumCommentDisplayDTO>(displayComments);
                Forum.CommentCount = Comments.Count;
            }
        }

        private void SetGuestLocationIndicators()
        {
            if (Forum.Comments == null || Forum.Location == null)
                return;

            var guestComments = Forum.Comments.Where(c => c.User?.Role == UserRole.Gost).ToList();
            if (!guestComments.Any())
                return;

            var reservationRepo = new AccommodationReservationRepository();
            var accommodationRepo = new AccommodationRepository();

            var accommodationsAtLocation = accommodationRepo.GetAll()
                .Where(a => a.Location != null && a.Location.Id == Forum.Location.Id)
                .Select(a => a.Id)
                .ToList();

            if (!accommodationsAtLocation.Any())
                return;

            foreach (var guestComment in guestComments)
            {
                if (guestComment.User == null)
                {
                    guestComment.WasGuestAtLocation = false;
                    continue;
                }

                var hasReservationAtLocation = reservationRepo.GetAll()
                    .Any(r => r.Guest != null &&
                             r.Guest.Id == guestComment.User.Id &&
                             r.Accommodation != null &&
                             accommodationsAtLocation.Contains(r.Accommodation.Id));

                guestComment.WasGuestAtLocation = hasReservationAtLocation;
            }
        }

        private bool CanAddComment()
        {
            return !string.IsNullOrWhiteSpace(NewCommentText);
        }

        private void AddComment()
        {
            if (!CanAddComment()) return;

            try
            {
                _forumService.AddComment(_forum.Id, NewCommentText, _currentUser);

                var newComment = new ForumCommentDisplayDTO
                {
                    Id = 0,
                    ForumId = _forum.Id,
                    CreationTime = DateTime.Now,
                    Text = NewCommentText,
                    User = _currentUser,
                    WasGuestAtLocation = false,
                    UserType = _currentUser.Role == UserRole.Vlasnik ? " (Vlasnik)" : " (Gost)",
                    IsOwner = _currentUser.Role == UserRole.Vlasnik,
                    FormattedCreationTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    ReportCount = 0  // DODATO
                };

                Comments.Add(newComment);
                Forum.CommentCount = Comments.Count;
                NewCommentText = string.Empty;

                Forum.Comments = Comments.Select(c => new ForumCommentDTO
                {
                    Id = c.Id,
                    ForumId = c.ForumId,
                    CreationTime = c.CreationTime,
                    Text = c.Text,
                    User = c.User,
                    WasGuestAtLocation = c.WasGuestAtLocation,
                    ReportCount = c.ReportCount  // DODATO
                }).ToList();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri dodavanju komentara: {ex.Message}");
            }
        }

        // NOVO - Logika za prijavljivanje
        private bool CanReportComment(ForumCommentDisplayDTO comment)
        {
            return _currentUser.Role == UserRole.Vlasnik &&
                   comment != null &&
                   comment.User?.Role == UserRole.Gost &&
                   !comment.WasGuestAtLocation;
        }

        private void ReportComment(ForumCommentDisplayDTO comment)
        {
            if (comment == null) return;

            try
            {
                _forumService.ReportComment(comment.Id);
                comment.ReportCount++;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri prijavi komentara: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ForumCommentDisplayDTO : ForumCommentDTO
    {
        private string _userType;
        public string UserType
        {
            get => _userType;
            set
            {
                if (_userType != value)
                {
                    _userType = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isOwner;
        public bool IsOwner
        {
            get => _isOwner;
            set
            {
                if (_isOwner != value)
                {
                    _isOwner = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _formattedCreationTime;
        public string FormattedCreationTime
        {
            get => _formattedCreationTime;
            set
            {
                if (_formattedCreationTime != value)
                {
                    _formattedCreationTime = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}