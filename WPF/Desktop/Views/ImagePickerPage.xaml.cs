using BookingApp.WPF.Desktop.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class ImagePickerPage : Page
    {
        private readonly TourFormViewModel _mainViewModel;
        private readonly TourForm _parentForm;
        private readonly ImagePickerViewModel _viewModel;

        public ImagePickerPage(TourFormViewModel mainViewModel, TourForm parentForm)
        {
            InitializeComponent();

            _mainViewModel = mainViewModel;
            _parentForm = parentForm;
            _viewModel = new ImagePickerViewModel(_mainViewModel);

            DataContext = _viewModel;

            // Kada se zatvori picker, cleanup event subscriptions
            _viewModel.RequestClose += () =>
            {
                _viewModel.Cleanup(); // Očisti event subscriptions da ne bi bilo memory leak-a
                _parentForm.CloseImagePicker(); // Zatvori dijalog
            };
        }

        // Opciono: Cleanup kada se Page uništi
        private void Page_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _viewModel?.Cleanup();
        }
    }
}