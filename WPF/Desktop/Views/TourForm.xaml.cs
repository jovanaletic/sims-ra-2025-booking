using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using BookingApp.WPF.Desktop.Views;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourForm : UserControl
    {
        private Window _imagePickerWindow;
        private TourFormViewModel _viewModel;

        public event Action<TourDTO> TourCreated;
        public event Action RequestClose;

        public TourForm(UserDTO guide)
        {
            InitializeComponent();

            // Kreiraj ViewModel
            _viewModel = new TourFormViewModel(guide);
            this.DataContext = _viewModel;

            // Postavi referencu na TourForm u ViewModel-u
            _viewModel.SetTourFormReference(this);

            // Prosledi evente
            _viewModel.TourCreated += (tour) => TourCreated?.Invoke(tour);
            _viewModel.RequestClose += () => RequestClose?.Invoke();
        }

        // Metoda za pokazivanje image picker-a
        public void ShowImagePicker(ImagePickerPage imagePickerPage)
        {
            _imagePickerWindow = new Window
            {
                Content = imagePickerPage,
                Title = "Dodaj slike za turu",
                Width = 900,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this),
                ResizeMode = ResizeMode.CanResize
            };

            _imagePickerWindow.ShowDialog();
        }

        // Metoda za zatvaranje image picker-a
        public void CloseImagePicker()
        {
            _imagePickerWindow?.Close();
            _imagePickerWindow = null;
        }

        // Cleanup kada se UserControl uništi
        private void UserControl_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.TourCreated -= (tour) => TourCreated?.Invoke(tour);
                _viewModel.RequestClose -= () => RequestClose?.Invoke();
            }
        }
    }
}