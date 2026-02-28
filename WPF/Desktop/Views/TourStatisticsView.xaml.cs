using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourStatisticsView : UserControl
    {
        public TourStatisticsView(UserDTO guide)
        {
            InitializeComponent();
            DataContext = new TourStatisticsViewModel(guide);
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
