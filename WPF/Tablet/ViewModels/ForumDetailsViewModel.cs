using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class ForumDetailsViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;
        private readonly UserDTO _currentUser;

        public ForumDetailsViewModel(ForumDTO forum, UserDTO user)
        {
            _currentUser = user;
            _forumService = new ForumService();
            _forum = forum;

            AddCommentCommand = new RelayCommand<object>(_ => AddComment(), _ => CanAddComment());
            ToggleForumStatusCommand = new RelayCommand<object>(_ => CloseForum(), _ => CanCloseForum);

            LoadComments();
        }

        public ICommand AddCommentCommand { get; }
        public ICommand ToggleForumStatusCommand { get; }

        private ForumDTO _forum;
        public ForumDTO Forum
        {
            get => _forum;
            set
            {
                _forum = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanModifyForum));
                OnPropertyChanged(nameof(CanCloseForum));
                OnPropertyChanged(nameof(CloseButtonText));
                OnPropertyChanged(nameof(CloseButtonBackground));
            }
        }

        private ObservableCollection<ForumCommentDTO> _comments;
        public ObservableCollection<ForumCommentDTO> Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged();
            }
        }

        private string _newComment;
        public string NewComment
        {
            get => _newComment;
            set
            {
                _newComment = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddComment));
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public bool CanModifyForum => Forum?.Creator?.Id == _currentUser.Id;

        /// <summary>
        /// Forum se može zatvoriti samo ako je otvoren i ako je korisnik kreator
        /// Jednom zatvoren forum ne može se ponovo otvoriti
        /// </summary>
        public bool CanCloseForum => CanModifyForum && Forum?.IsOpen == true;

        public string CloseButtonText => "Zatvori forum";

        public string CloseButtonBackground => "Red";

        private void LoadComments()
        {
            try
            {
                var forumWithComments = _forumService.GetForumWithComments(Forum.Id);
                if (forumWithComments != null)
                {
                    Forum = forumWithComments;
                    Comments = new ObservableCollection<ForumCommentDTO>(
                        forumWithComments.Comments.OrderBy(c => c.CreationTime));
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri učitavanju komentara: {ex.Message}";
            }
        }

        private bool CanAddComment()
        {
            return !string.IsNullOrWhiteSpace(NewComment) && Forum?.IsOpen == true;
        }

        private void AddComment()
        {
            try
            {
                ErrorMessage = string.Empty;

                _forumService.AddComment(Forum.Id, NewComment.Trim(), _currentUser);

                // Refresh comments
                LoadComments();

                // Clear the input
                NewComment = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri dodavanju komentara: {ex.Message}";
            }
        }

        /// <summary>
        /// Zatvara forum - jednom zatvoren, ne može se ponovo otvoriti
        /// </summary>
        private void CloseForum()
        {
            try
            {
                ErrorMessage = string.Empty;

                if (!Forum.IsOpen)
                {
                    ErrorMessage = "Forum je već zatvoren.";
                    return;
                }

                _forumService.CloseForum(Forum.Id);
                Forum.IsOpen = false;

                // Refresh the forum data
                LoadComments();

                OnPropertyChanged(nameof(CanModifyForum));
                OnPropertyChanged(nameof(CanCloseForum));
                OnPropertyChanged(nameof(CloseButtonText));
                OnPropertyChanged(nameof(CloseButtonBackground));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri zatvaranju foruma: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}