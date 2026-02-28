using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;

namespace BookingApp.WPF.Android.Views
{
    public partial class HelpPage : Page
    {
        private readonly HelpPageViewModel _viewModel;

        public HelpPage(UserDTO user)
        {
            InitializeComponent();
            _viewModel = new HelpPageViewModel(user);
            DataContext = _viewModel;
        }

        public HelpPage()
        {
            InitializeComponent();
            _viewModel = new HelpPageViewModel(null);
            DataContext = _viewModel;
        }
    }
}