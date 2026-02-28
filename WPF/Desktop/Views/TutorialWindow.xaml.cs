using System.Windows;
using BookingApp.WPF.Desktop.ViewModels;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TutorialWindow : Window
    {
        private TutorialViewModel _viewModel;

        public TutorialWindow()
        {
            InitializeComponent();
            _viewModel = new TutorialViewModel();
            DataContext = _viewModel;

            // Proslijedi MediaElement ViewModel-u nakon što se učita
            Loaded += (s, e) => _viewModel.SetMediaElement(TutorialVideo);
        }
    }
}