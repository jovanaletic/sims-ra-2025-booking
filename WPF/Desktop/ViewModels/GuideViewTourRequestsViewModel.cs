using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System.IO;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class GuideViewTourRequestsViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestService _tourRequestService;
        private readonly int _guideId;
        private TourRequestFilterDTO _filterCriteria;

        public GuideViewTourRequestsViewModel(TourRequestService tourRequestService, int guideId)
        {
            _tourRequestService = tourRequestService;
            _guideId = guideId;

            TourRequests = new ObservableCollection<TourRequestDTO>();

          
            _filterCriteria = new TourRequestFilterDTO();
            _filterCriteria.PropertyChanged += (s, e) => OnFilterCriteriaChanged();

            LoadTourRequestsCommand = new RelayCommand<object>(_ => LoadTourRequests());
            FilterCommand = new RelayCommand<object>(_ => FilterTourRequests());
            AcceptRequestCommand = new RelayCommand<TourRequestDTO>(AcceptRequest, CanAcceptRequest);
            ClearFilterCommand = new RelayCommand<object>(_ => ClearFilter());

            LoadTourRequests();
        }

        public ObservableCollection<TourRequestDTO> TourRequests { get; set; }

        public TourRequestFilterDTO FilterCriteria
        {
            get => _filterCriteria;
            set
            {
                if (_filterCriteria != null)
                    _filterCriteria.PropertyChanged -= (s, e) => OnFilterCriteriaChanged();

                _filterCriteria = value;
                if (_filterCriteria != null)
                    _filterCriteria.PropertyChanged += (s, e) => OnFilterCriteriaChanged();

                OnPropertyChanged();
            }
        }

        private TourRequestDTO _selectedRequest;
        public TourRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsRequestSelected));

                CommandManager.InvalidateRequerySuggested();
            }
        }

        private DateTime _selectedScheduledDate = DateTime.Now.AddDays(1);
        public DateTime SelectedScheduledDate
        {
            get => _selectedScheduledDate;
            set
            {
                _selectedScheduledDate = value;
                OnPropertyChanged();

                CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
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
        public bool IsRequestSelected => SelectedRequest != null;


        public ICommand LoadTourRequestsCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand AcceptRequestCommand { get; }
        public ICommand ClearFilterCommand { get; }
        public ICommand ShowStatisticsCommand { get; }

        private void LoadTourRequests()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var requests = _tourRequestService.GetFilteredTourRequests(new TourRequestFilterDTO());

                TourRequests.Clear();
                foreach (var request in requests)
                {
                    TourRequests.Add(request);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri učitavanju zahteva: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
        private void FilterTourRequests()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var requests = _tourRequestService.GetFilteredTourRequests(FilterCriteria);

                TourRequests.Clear();
                foreach (var request in requests)
                {
                    TourRequests.Add(request);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Greška pri filtriranju zahteva: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }


        private void AcceptRequest(TourRequestDTO request)
        {
            try
            {
                ErrorMessage = string.Empty;

                
                var acceptedRequest = _tourRequestService.AcceptTourRequest(
                    request.Id,
                    _guideId,
                    SelectedScheduledDate);

                TourRequests.Remove(request);

                MessageBox.Show(
           $"Obaveštenje poslato turistu!\n\n" +
           $"Zahtev prihvaćen za datum: {SelectedScheduledDate:dd.MM.yyyy}",
           "Tura zakazana",
           MessageBoxButton.OK,
           MessageBoxImage.Information);

                
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains("opsegu datuma"))
                {
                    ErrorMessage = $"Izabrani datum ({SelectedScheduledDate:dd.MM.yyyy}) mora biti u opsegu od {request.StartDate:dd.MM.yyyy} do {request.EndDate:dd.MM.yyyy}.";
                }
                else
                {
                    ErrorMessage = ex.Message;
                }
            }
            catch (InvalidOperationException ex)
            {
               
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                
                ErrorMessage = $"Greška pri prihvatanju zahteva: {ex.Message}";
            }
        }

        private bool CanAcceptRequest(TourRequestDTO request)
        {
           
            return request != null;
        }

        private void ClearFilter()
        {
            FilterCriteria.Location = string.Empty;
            FilterCriteria.Language = string.Empty;
            FilterCriteria.NumberOfPeople = null;
            FilterCriteria.DateFrom = null;
            FilterCriteria.DateTo = null;

            LoadTourRequests();
        }
        private string _locationValidationStatus = "Valid";
        public string LocationValidationStatus
        {
            get => _locationValidationStatus;
            set
            {
                _locationValidationStatus = value;
                OnPropertyChanged();
            }
        }

        private string _languageValidationStatus = "Valid";
        public string LanguageValidationStatus
        {
            get => _languageValidationStatus;
            set
            {
                _languageValidationStatus = value;
                OnPropertyChanged();
            }
        }
        private void OnFilterCriteriaChanged()
        {
            ValidateInputFields();
            if (LocationValidationStatus == "Valid" && LanguageValidationStatus == "Valid")
            {
                FilterTourRequests();
            }
        }

        private void ValidateInputFields()
        {
            if (!string.IsNullOrWhiteSpace(FilterCriteria.Location))
            {
                bool containsNumbers = FilterCriteria.Location.Any(char.IsDigit);
                LocationValidationStatus = containsNumbers ? "Invalid" : "Valid";
            }
            else
            {
                LocationValidationStatus = "Valid";
            }
            if (!string.IsNullOrWhiteSpace(FilterCriteria.Language))
            {
                bool containsNumbers = FilterCriteria.Language.Any(char.IsDigit);
                LanguageValidationStatus = containsNumbers ? "Invalid" : "Valid";
            }
            else
            {
                LanguageValidationStatus = "Valid";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}