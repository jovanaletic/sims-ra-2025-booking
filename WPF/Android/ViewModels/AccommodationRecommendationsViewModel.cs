using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using BookingApp.Repository;

namespace BookingApp.WPF.Android.ViewModels
{
    public class AccommodationRecommendationsViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationRecommendationService _recommendationService;
        private readonly AccommodationService _accommodationService;
        private readonly UserDTO _currentUser;

        public AccommodationRecommendationsViewModel(UserDTO user)
        {
            _currentUser = user;
            _recommendationService = new AccommodationRecommendationService(
                new AccommodationRepository(),
                new AccommodationReservationRepository(),
                new LocationRepository()
            );

            _accommodationService = new AccommodationService(
                new AccommodationRepository(),
                new LocationRepository(),
                new ImageRepository()
            );

            Recommendations = new ObservableCollection<AccommodationRecommendationDTO>();

            LoadRecommendationsCommand = new RelayCommand<object>(_ => LoadRecommendations());
            ExecuteRecommendationCommand = new RelayCommand<AccommodationRecommendationDTO>(ExecuteRecommendation);

            LoadRecommendations();
        }

        private ObservableCollection<AccommodationRecommendationDTO> _recommendations;
        public ObservableCollection<AccommodationRecommendationDTO> Recommendations
        {
            get => _recommendations;
            set
            {
                if (_recommendations != value)
                {
                    _recommendations = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasRecommendations));
                }
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { if (_isLoading != value) { _isLoading = value; OnPropertyChanged(); } }
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { if (_statusMessage != value) { _statusMessage = value; OnPropertyChanged(); } }
        }

        public bool HasRecommendations => Recommendations?.Count > 0;

        public ICommand LoadRecommendationsCommand { get; }
        public ICommand ExecuteRecommendationCommand { get; }

        public event Action<UserDTO, LocationDTO> RequestNavigateToRegisterAccommodation;

        private void LoadRecommendations()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Analiziram rezervacije za poslednjih mesec dana...";

                var recommendations = _recommendationService.GetRecommendationsForOwner(_currentUser);

                Recommendations.Clear();
                foreach (var recommendation in recommendations)
                {
                    Recommendations.Add(recommendation);
                }

                StatusMessage = recommendations.Count > 0
                    ? $"Pronađeno {recommendations.Count} preporuka na osnovu statistika rezervacija."
                    : "Nema dovoljno podataka za generisanje preporuka.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteRecommendation(AccommodationRecommendationDTO recommendation)
        {
            if (recommendation == null) return;

            try
            {
                if (recommendation.Type == RecommendationType.REGISTRUJ_NOVI)
                {
                    // Navigiraj na formu za registraciju sa predloženom lokacijom
                    RequestNavigateToRegisterAccommodation?.Invoke(_currentUser, recommendation.Location);
                }
                else if (recommendation.Type == RecommendationType.ZATVORI_POSTOJECI)
                {
                    // Prikaži potvrdni dijalog
                    var result = MessageBox.Show(
                        $"Da li ste sigurni da želite da zatvorite smeštaj '{recommendation.ExistingAccommodation.Name}'?\n\n",
                        "Potvrda zatvaranja smeštaja",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Obriši smeštaj
                        _accommodationService.Delete(recommendation.ExistingAccommodation);
                        StatusMessage = $"Smeštaj '{recommendation.ExistingAccommodation.Name}' je uspešno zatvoren.";

                        // Ponovo učitaj preporuke
                        LoadRecommendations();
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}