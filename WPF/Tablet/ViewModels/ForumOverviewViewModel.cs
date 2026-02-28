using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class ForumOverviewViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;
        private readonly UserDTO _currentUser;

        public ForumOverviewViewModel(UserDTO user)
        {
            _currentUser = user;
            _forumService = new ForumService();

            CreateForumCommand = new RelayCommand<object>(_ => CreateForum());
            OpenForumCommand = new RelayCommand<ForumDTO>(OpenForum);

            LoadData();
        }

        public ICommand CreateForumCommand { get; }
        public ICommand OpenForumCommand { get; }

        public event Action<UserDTO> RequestNavigateToCreateForum;
        public event Action<ForumDTO, UserDTO> RequestNavigateToForumDetails;

        private ObservableCollection<ForumDTO> _forums;
        public ObservableCollection<ForumDTO> Forums
        {
            get => _forums;
            set
            {
                _forums = value;
                OnPropertyChanged();
                UpdateFilteredForums();
            }
        }

        private ObservableCollection<ForumDTO> _filteredForums;
        public ObservableCollection<ForumDTO> FilteredForums
        {
            get => _filteredForums;
            set
            {
                _filteredForums = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<string> _countries;
        public ObservableCollection<string> Countries
        {
            get => _countries;
            set
            {
                _countries = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<string> _cities;
        public ObservableCollection<string> Cities
        {
            get => _cities;
            set
            {
                _cities = value;
                OnPropertyChanged();
            }
        }

        private string _selectedCountry;
        public string SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                _selectedCountry = value;
                OnPropertyChanged();
                UpdateCities();
                UpdateFilteredForums();
            }
        }

        private string _selectedCity;
        public string SelectedCity
        {
            get => _selectedCity;
            set
            {
                _selectedCity = value;
                OnPropertyChanged();
                UpdateFilteredForums();
            }
        }

        private void LoadData()
        {
            var forums = _forumService.GetAllForums();
            Forums = new ObservableCollection<ForumDTO>(forums);

            var locations = _forumService.GetAllLocations();
            Countries = new ObservableCollection<string>(locations.Select(l => l.Country).Distinct().OrderBy(c => c));
            Countries.Insert(0, "Sve države");
            SelectedCountry = "Sve države";
        }

        private void UpdateCities()
        {
            if (SelectedCountry == "Sve države" || string.IsNullOrEmpty(SelectedCountry))
            {
                Cities = new ObservableCollection<string> { "Svi gradovi" };
            }
            else
            {
                var locations = _forumService.GetAllLocations();
                var cities = locations.Where(l => l.Country == SelectedCountry)
                                    .Select(l => l.City)
                                    .Distinct()
                                    .OrderBy(c => c)
                                    .ToList();
                Cities = new ObservableCollection<string>(cities);
                Cities.Insert(0, "Svi gradovi");
            }
            SelectedCity = "Svi gradovi";
        }

        private void UpdateFilteredForums()
        {
            if (Forums == null)
            {
                FilteredForums = new ObservableCollection<ForumDTO>();
                return;
            }

            var filtered = Forums.AsEnumerable();

            if (SelectedCountry != "Sve države" && !string.IsNullOrEmpty(SelectedCountry))
            {
                filtered = filtered.Where(f => f.Location.Country == SelectedCountry);
            }

            if (SelectedCity != "Svi gradovi" && !string.IsNullOrEmpty(SelectedCity))
            {
                filtered = filtered.Where(f => f.Location.City == SelectedCity);
            }

            FilteredForums = new ObservableCollection<ForumDTO>(filtered.OrderByDescending(f => f.CreationTime));
        }

        private void CreateForum()
        {
            RequestNavigateToCreateForum?.Invoke(_currentUser);
        }

        private void OpenForum(ForumDTO forum)
        {
            RequestNavigateToForumDetails?.Invoke(forum, _currentUser);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}