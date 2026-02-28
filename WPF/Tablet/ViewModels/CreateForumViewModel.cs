using BookingApp.Domain.Model;
using BookingApp.Repository;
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
    public class CreateForumViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;
        private readonly LocationRepository _locationRepository;
        private readonly UserDTO _currentUser;

        public CreateForumViewModel(UserDTO user)
        {
            _currentUser = user;
            _forumService = new ForumService();
            _locationRepository = new LocationRepository();

            CreateForumCommand = new RelayCommand<object>(_ => CreateForum(), _ => CanCreateForum());
            CancelCommand = new RelayCommand<object>(_ => Cancel());
            AddNewLocationCommand = new RelayCommand<object>(_ => AddNewLocation());
            SaveNewLocationCommand = new RelayCommand<object>(_ => SaveNewLocation(), _ => CanSaveNewLocation());
            CancelNewLocationCommand = new RelayCommand<object>(_ => CancelNewLocation());

            LoadLocations();
        }

        public ICommand CreateForumCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddNewLocationCommand { get; }
        public ICommand SaveNewLocationCommand { get; }
        public ICommand CancelNewLocationCommand { get; }

        public event Action<UserDTO> RequestNavigateToForumOverview;
        public event Action<ForumDTO, UserDTO> RequestNavigateToForumDetails;

        private ObservableCollection<LocationDTO> _locations;
        public ObservableCollection<LocationDTO> Locations
        {
            get => _locations;
            set
            {
                _locations = value;
                OnPropertyChanged();
            }
        }

        private LocationDTO _selectedLocation;
        public LocationDTO SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                _selectedLocation = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreateForum));
            }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreateForum));
            }
        }

        private string _firstComment;
        public string FirstComment
        {
            get => _firstComment;
            set
            {
                _firstComment = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreateForum));
            }
        }

        private bool _isAddingNewLocation;
        public bool IsAddingNewLocation
        {
            get => _isAddingNewLocation;
            set
            {
                _isAddingNewLocation = value;
                OnPropertyChanged();
            }
        }

        private string _newLocationCity;
        public string NewLocationCity
        {
            get => _newLocationCity;
            set
            {
                _newLocationCity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveNewLocation));
            }
        }

        private string _newLocationCountry;
        public string NewLocationCountry
        {
            get => _newLocationCountry;
            set
            {
                _newLocationCountry = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSaveNewLocation));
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

        private void LoadLocations()
        {
            var locations = _forumService.GetAllLocations();
            Locations = new ObservableCollection<LocationDTO>(locations.OrderBy(l => l.Country).ThenBy(l => l.City));
        }

        private bool CanCreateForum()
        {
            return !string.IsNullOrWhiteSpace(Title) &&
                   SelectedLocation != null &&
                   !string.IsNullOrWhiteSpace(FirstComment);
        }

        private void CreateForum()
        {
            try
            {
                ErrorMessage = string.Empty;

                var forumDto = _forumService.CreateForum(Title, SelectedLocation, _currentUser, FirstComment);
                RequestNavigateToForumDetails?.Invoke(forumDto, _currentUser);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri kreiranju foruma: {ex.Message}";
            }
        }

        private void Cancel()
        {
            RequestNavigateToForumOverview?.Invoke(_currentUser);
        }

        private void AddNewLocation()
        {
            IsAddingNewLocation = true;
            NewLocationCity = string.Empty;
            NewLocationCountry = string.Empty;
        }

        private bool CanSaveNewLocation()
        {
            return !string.IsNullOrWhiteSpace(NewLocationCity) &&
                   !string.IsNullOrWhiteSpace(NewLocationCountry);
        }

        private void SaveNewLocation()
        {
            try
            {
                ErrorMessage = string.Empty;

                // Check if location already exists
                var existingLocation = Locations.FirstOrDefault(l =>
                    l.City.Equals(NewLocationCity, StringComparison.OrdinalIgnoreCase) &&
                    l.Country.Equals(NewLocationCountry, StringComparison.OrdinalIgnoreCase));

                if (existingLocation != null)
                {
                    ErrorMessage = "Lokacija već postoji.";
                    return;
                }

                var newLocation = new Location(NewLocationCity.Trim(), NewLocationCountry.Trim());
                var savedLocation = _locationRepository.Save(newLocation);

                var locationDto = new LocationDTO(savedLocation);
                Locations.Add(locationDto);

                // Sort locations again
                var sortedLocations = Locations.OrderBy(l => l.Country).ThenBy(l => l.City).ToList();
                Locations = new ObservableCollection<LocationDTO>(sortedLocations);

                SelectedLocation = locationDto;
                CancelNewLocation();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri dodavanju nove lokacije: {ex.Message}";
            }
        }

        private void CancelNewLocation()
        {
            IsAddingNewLocation = false;
            NewLocationCity = string.Empty;
            NewLocationCountry = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}