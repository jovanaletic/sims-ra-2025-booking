using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.WPF.Utils.Commands;
using System.Linq;
using System;
using BookingApp.Repository;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class GuideMainWindowViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _guide;
        private readonly Window _window;

        
        private GuideTourOverview _overview;
        private TourHistory _historyControl;
        public event Action<int> RequestOpenTourRequests;

        public GuideMainWindowViewModel(UserDTO guide, Window window)
        {
            _guide = guide;
            _window = window;

            NavigateCommand = new RelayCommand<string>(Navigate);
            LogoutCommand = new RelayCommand<object>(_ => Logout());

            _overview = new GuideTourOverview(_guide);
            CurrentView = _overview;

            BindOverviewEvents();
        }

        #region Bind Overview Events
        private void BindOverviewEvents()
        {
            if (_overview.DataContext is GuideTourOverviewViewModel vm)
            {
                vm.RequestNavigation += Navigate;
                vm.RequestLogout += () => Logout();
                vm.RequestAddTour += OpenTourForm;
            }
        }
        #endregion

        #region Open TourForm
        private void OpenTourForm()
        {
            var tourForm = new TourForm(_guide);

            tourForm.TourCreated += (newTour) =>
            {
                if (_overview.DataContext is GuideTourOverviewViewModel vmOverview)
                {
                    vmOverview.Tours.Add(newTour);
                }
            };

           
            tourForm.RequestClose += () =>
            {
                CurrentView = _overview;
            };

            CurrentView = tourForm;
        }
        #endregion

        #region CurrentView Property
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }
        #endregion

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        #region Navigation
        private void Navigate(string destination)
        {
            if (destination.StartsWith("TourDetails:"))
            {
                var tourIdString = destination.Substring("TourDetails:".Length);
                if (int.TryParse(tourIdString, out int tourId))
                {
                    OpenTourDetails(tourId);
                }
                return;
            }

            switch (destination)
            {
                case "Overview":
                    CurrentView = _overview;
                    break;

                case "Session":
                    CurrentView = new TourSessionOverview(_guide);
                    break;

                case "History":
                    if (_historyControl == null)
                    {
                        _historyControl = new TourHistory(_guide);
                        _historyControl.RequestReview += OpenTourReview;
                    }
                    CurrentView = _historyControl;
                    break;

                case "Statistics":
                    CurrentView = new TourStatisticsView(_guide);
                    break;

                case "TourRequests":
                    try
                    {
                        var tourReservationRepository = new Repository.TourReservationRepository();
                        var participantInfoRepository = new Repository.ParticipantInfoRepository();
                        var tourRequestRepository = new Repository.TourRequestRepository();
                        var locationRepository = new Repository.LocationRepository();

                        var tourRequestService = new Services.TourRequestService(
                            tourRequestRepository,
                            participantInfoRepository,
                            tourReservationRepository,
                            locationRepository);
                        var tabControl = new Views.TourRequestsTabControl();
                        var tabViewModel = new TourRequestsTabViewModel(tourRequestService, _guide.Id);
                        tabViewModel.RequestCreateTour += (suggestion) => OpenTourFormWithSuggestion(suggestion);

                        tabControl.DataContext = tabViewModel;
                        CurrentView = tabControl;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri otvaranju zahteva za turu: {ex.Message}");
                    }
                    break;


                case "ComplexTourParts":
                case "ComplexTours":
                    try
                    {
                        var complexTourPartRepository = new Repository.ComplexTourPartRepository();
                        var complexTourRequestRepository = new Repository.ComplexTourRequestRepository();
                        var tourRepository = new Repository.TourRepository();

                        var complexTourRequestService = new Services.ComplexTourRequestService(
                            complexTourPartRepository,
                            complexTourRequestRepository,
                            tourRepository);

                        var complexToursControl = new Views.GuideComplexTourParts();
                        var complexToursViewModel = new GuideComplexTourPartsViewModel(complexTourRequestService, _guide);

                        complexToursControl.DataContext = complexToursViewModel;
                        CurrentView = complexToursControl;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri otvaranju kompleksnih tura: {ex.Message}");
                    }
                    break;
                case "CreateTour":
                    OpenTourForm();
                    break;
            }
        }
        private void ShowTourRequestStatistics(Services.TourRequestService tourRequestService)
        {
            try
            {
                var statisticsControl = new Views.TourRequestStatistics();
                var statisticsViewModel = new TourRequestStatisticsViewModel(tourRequestService);

                statisticsViewModel.RequestBack += () => Navigate("TourRequests");
                statisticsViewModel.RequestCreateTour += (suggestion) => OpenTourFormWithSuggestion(suggestion);

                statisticsControl.DataContext = statisticsViewModel;
                CurrentView = statisticsControl;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri otvaranju statistike: {ex.Message}");
            }
        }
        private void OpenTourFormWithSuggestion(TourSuggestionDTO suggestion)
        {
            try
            { 
                var tourForm = new TourForm(_guide);

                if (tourForm.DataContext is TourFormViewModel tourFormVM)
                {
                   
                    tourFormVM.ApplySuggestion(suggestion);
                }
                else
                {
                    MessageBox.Show("ViewModel NIJE pronađen!");
                }

                tourForm.TourCreated += (newTour) =>
                {
                    if (_overview.DataContext is GuideTourOverviewViewModel vmOverview)
                    {
                        vmOverview.Tours.Add(newTour);
                    }
                };

                tourForm.RequestClose += () =>
                {
                    CurrentView = _overview;
                };
                CurrentView = tourForm;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška u OpenTourFormWithSuggestion: {ex.Message}");
            }
        }

        #region Open TourDetails
        private void OpenTourDetails(int tourId)
        {
            // Pronađi turu iz Overview-a
            if (_overview.DataContext is GuideTourOverviewViewModel overviewVm)
            {
                var tour = overviewVm.Tours.FirstOrDefault(t => t.Id == tourId);
                if (tour != null)
                {
                    var tourDetailsControl = new TourDetails(tour);

                    // Subscribe na close event da se vrati na Overview
                    if (tourDetailsControl.DataContext is TourDetailsViewModel detailsVm)
                    {
                        detailsVm.RequestClose += () =>
                        {
                            CurrentView = _overview;
                        };
                    }

                    CurrentView = tourDetailsControl;
                }
                else
                {
                    MessageBox.Show("Tura nije pronađena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
        #endregion

        #region Open TourReview
        private void OpenTourReview(object item)
        {
            if (item == null) return;

            // Uzmi DTO-ove iz itema
            var tourSession = item.GetType().GetProperty("TourSession")?.GetValue(item) as TourSessionDTO;
            var tourDTO = item.GetType().GetProperty("TourDTO")?.GetValue(item) as TourDTO;

            if (tourSession == null || tourDTO == null) return;

            // Napravi TourReview UserControl
            var reviewControl = new TourReview(tourSession, tourDTO);

            // Subscribe na Back event
            reviewControl.RequestBack += () =>
            {
                CurrentView = _historyControl; // vrati se na History
            };

            // Prikaži TourReview u ContentControl
            CurrentView = reviewControl;
        }
        #endregion

        private void Logout()
        {
            var result = MessageBox.Show(
                $"Poštovani vodiču {_guide.Username},\n\nDa li ste sigurni da želite da se odjavite?",
                "Potvrda odjave", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                new SignInForm().Show();
                _window.Close();
            }
        }
        #endregion

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        #endregion
    }
}