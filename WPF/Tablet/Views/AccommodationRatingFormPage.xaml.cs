using BookingApp.Services.DTO;
using BookingApp.WPF.Tablet.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class AccommodationRatingFormPage : Page
    {
        private readonly AccommodationRatingFormViewModel _viewModel;

        public AccommodationRatingFormPage(AccommodationReservationDTO reservationDTO)
        {
            InitializeComponent();
            _viewModel = new AccommodationRatingFormViewModel(reservationDTO);
            DataContext = _viewModel;

            // Subscribe to navigation back event
            _viewModel.RequestNavigateBack += () =>
            {
                if (NavigationService.CanGoBack)
                    NavigationService.GoBack();
            };

            // Subscribe to image picker open event
            _viewModel.RequestImagePickerOpen += OpenImagePicker;

            // Subscribe to success dialog event
            _viewModel.ShowSuccessDialog += ShowConfirmationDialog;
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

        private void ShowConfirmationDialog()
        {
            ConfirmationDialog.Visibility = Visibility.Visible;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            ConfirmationDialog.Visibility = Visibility.Collapsed;

            // Navigate back using NavigationService
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}