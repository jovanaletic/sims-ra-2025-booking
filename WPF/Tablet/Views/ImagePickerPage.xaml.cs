using BookingApp.WPF.Tablet.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Tablet.Views
{
    public partial class ImagePickerPage : Page
    {
        private readonly AccommodationRatingFormViewModel _mainViewModel;
        private readonly AccommodationRatingFormPage _parentPage;
        private readonly ImagePickerViewModel _viewModel;

        public ImagePickerPage(AccommodationRatingFormViewModel mainViewModel, AccommodationRatingFormPage parentPage)
        {
            InitializeComponent();
            _mainViewModel = mainViewModel;
            _parentPage = parentPage;
            _viewModel = new ImagePickerViewModel(_mainViewModel);
            DataContext = _viewModel;

            _viewModel.RequestClose += () =>
            {
                _viewModel.Cleanup(); // Clean up event subscriptions
                _parentPage.CloseImagePicker();
            };
        }
    }
}