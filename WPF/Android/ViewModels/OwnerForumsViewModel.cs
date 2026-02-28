using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class OwnerForumsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly ForumService _forumService;
        private readonly AccommodationService _accommodationService;
        private List<ForumDTO> _forums;

        public List<ForumDTO> Forums
        {
            get => _forums;
            set
            {
                _forums = value;
                OnPropertyChanged();
            }
        }

        public ICommand OpenForumCommand { get; }
        public event Action<ForumDTO> RequestNavigateToForum;

        public OwnerForumsViewModel(UserDTO currentUser)
        {
            _currentUser = currentUser;
            _forumService = new ForumService();
            _accommodationService = new AccommodationService(new BookingApp.Repository.AccommodationRepository());

            OpenForumCommand = new RelayCommand<ForumDTO>(OpenForum);
            LoadForums();
        }

        private void LoadForums()
        {
            // Uzmi sve forume sa komentarima
            var allForums = _forumService.GetAllForums();

            // Uzmi sve lokacije na kojima vlasnik ima smeštaje
            var ownerAccommodations = _accommodationService.GetAccommodationsByOwner(_currentUser);
            var ownerLocations = ownerAccommodations.Select(a => a.Location.Id).Distinct().ToList();

            // Filtriraj forume samo za lokacije na kojima vlasnik ima smeštaje
            var filteredForums = allForums.Where(f => ownerLocations.Contains(f.Location.Id)).ToList();

            // Za svaki forum, postavi pravilno CommentCount i IsUseful
            foreach (var forum in filteredForums)
            {
                // Učitaj komentare za forum ako već nisu učitani
                if (forum.Comments == null || !forum.Comments.Any())
                {
                    var forumWithComments = _forumService.GetForumWithComments(forum.Id);
                    if (forumWithComments != null)
                    {
                        forum.Comments = forumWithComments.Comments;
                    }
                }

                // Ažuriraj CommentCount
                forum.CommentCount = forum.Comments?.Count ?? 0;
            }

            Forums = filteredForums;
        }

        private void OpenForum(ForumDTO forum)
        {
            RequestNavigateToForum?.Invoke(forum);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}