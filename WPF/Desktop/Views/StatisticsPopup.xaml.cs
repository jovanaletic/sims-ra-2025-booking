using BookingApp.WPF.Desktop.ViewModels;
using System.Windows;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class StatisticsPopup : Window
    {
        public StatisticsPopup(StatisticsPopupViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}