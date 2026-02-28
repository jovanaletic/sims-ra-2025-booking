using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourDetails : UserControl
    {
        public TourDetails(TourDTO tour)
        {
            InitializeComponent();
            var vm = new TourDetailsViewModel(tour);
            DataContext = vm;
        }
    }
}
