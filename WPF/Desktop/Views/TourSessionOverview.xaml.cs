using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourSessionOverview : UserControl
    {
        public TourSessionOverview(UserDTO currentGuide)
        {
            InitializeComponent();
            DataContext = new TourSessionOverviewViewModel(currentGuide);
        }
    }
}