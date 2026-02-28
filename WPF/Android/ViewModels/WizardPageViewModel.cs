using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class WizardPageViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private int _currentPageIndex = 0;
        private bool _dontShowAgain = false;

        public UserDTO CurrentUser => _currentUser;

        // Visibility properties for each page
        public bool IsPage1Visible => _currentPageIndex == 0;
        public bool IsPage2Visible => _currentPageIndex == 1;
        public bool IsPage3Visible => _currentPageIndex == 2;
        public bool IsPage4Visible => _currentPageIndex == 3;
        public bool IsPage5Visible => _currentPageIndex == 4;

        public bool DontShowAgain
        {
            get => _dontShowAgain;
            set
            {
                _dontShowAgain = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand NextCommand { get; }
        public ICommand PreviousCommand { get; }
        public ICommand CloseWizardCommand { get; }
        public ICommand FinishWizardCommand { get; }

        // Events
        public event Action<bool> RequestCloseWizard; // bool parameter indicates if "don't show again" was checked
        public event Action RequestNavigateToHome;

        public WizardPageViewModel(UserDTO user)
        {
            _currentUser = user;

            NextCommand = new RelayCommand<object>(_ => NextPage());
            PreviousCommand = new RelayCommand<object>(_ => PreviousPage());
            CloseWizardCommand = new RelayCommand<object>(_ => CloseWizard());
            FinishWizardCommand = new RelayCommand<object>(_ => FinishWizard());
        }

        private void NextPage()
        {
            if (_currentPageIndex < 4) // 0-4 = 5 pages
            {
                _currentPageIndex++;
                OnAllVisibilityPropertiesChanged();
            }
        }

        private void PreviousPage()
        {
            if (_currentPageIndex > 0)
            {
                _currentPageIndex--;
                OnAllVisibilityPropertiesChanged();
            }
        }

        private void CloseWizard()
        {
            RequestCloseWizard?.Invoke(DontShowAgain);
        }

        private void FinishWizard()
        {
            RequestCloseWizard?.Invoke(DontShowAgain);
            RequestNavigateToHome?.Invoke();
        }

        private void OnAllVisibilityPropertiesChanged()
        {
            OnPropertyChanged(nameof(IsPage1Visible));
            OnPropertyChanged(nameof(IsPage2Visible));
            OnPropertyChanged(nameof(IsPage3Visible));
            OnPropertyChanged(nameof(IsPage4Visible));
            OnPropertyChanged(nameof(IsPage5Visible));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}