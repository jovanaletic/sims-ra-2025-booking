using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows;
using BookingApp.WPF.Utils;

namespace BookingApp.WPF.Android.Views
{
    public partial class AccommodationFormPage : Page
    {
        private readonly UserDTO _currentUser;
        private readonly AccommodationFormViewModel _viewModel;

 
        public AccommodationFormPage(UserDTO owner)
        {
            InitializeComponent();
            _currentUser = owner;
            _viewModel = new AccommodationFormViewModel(owner);
            DataContext = _viewModel;
            _viewModel.RequestClose += OnRequestClose;
            _viewModel.RequestImagePickerOpen += OpenImagePicker;

            // Pretplati se na promene tooltip stanja
            TooltipManager.TooltipsEnabledChanged += OnTooltipsEnabledChanged;
        }

    
        public AccommodationFormPage(UserDTO owner, LocationDTO suggestedLocation)
        {
            InitializeComponent();
            _currentUser = owner;
            _viewModel = new AccommodationFormViewModel(owner);

        
            if (suggestedLocation != null)
            {
                _viewModel.CurrentAccommodation.Location.City = suggestedLocation.City;
                _viewModel.CurrentAccommodation.Location.Country = suggestedLocation.Country;
            }

            DataContext = _viewModel;
            _viewModel.RequestClose += OnRequestClose;
            _viewModel.RequestImagePickerOpen += OpenImagePicker;

            // Pretplati se na promene tooltip stanja
            TooltipManager.TooltipsEnabledChanged += OnTooltipsEnabledChanged;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Ažuriraj tooltipove kada se stranica učita
            TooltipManager.UpdateAllTooltips(this);
        }

        private void OnTooltipsEnabledChanged(bool enabled)
        {
            // Ažuriraj sve tooltipove kada se stanje promeni
            TooltipManager.UpdateAllTooltips(this);
        }

        private void OnRequestClose()
        {
            if (NavigationService != null)
                NavigationService.Navigate(new OwnerAccommodationOverviewPage(_currentUser));
        }

        private void OpenImagePicker()
        {
            ImagePickerFrame.Visibility = System.Windows.Visibility.Visible;
            ImagePickerFrame.Navigate(new ImagePickerPage(_viewModel, this));
        }

        public void CloseImagePicker()
        {
            ImagePickerFrame.Visibility = System.Windows.Visibility.Collapsed;
            ImagePickerFrame.Content = null;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            // Otkaži pretplate kada se stranica ukloni
            if (_viewModel != null)
            {
                _viewModel.RequestClose -= OnRequestClose;
                _viewModel.RequestImagePickerOpen -= OpenImagePicker;
            }

            TooltipManager.TooltipsEnabledChanged -= OnTooltipsEnabledChanged;
        }
    }
}