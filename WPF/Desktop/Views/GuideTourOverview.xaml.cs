using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class GuideTourOverview : UserControl
    {
        public GuideTourOverview(UserDTO guide)
        {
            InitializeComponent();
            DataContext = new GuideTourOverviewViewModel(guide);
        }

        // Ispravljeno ime handler-a da odgovara XAML-u
        private void ToursListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Dobijamo ListView kao sender
            if (sender is ListView listView)
            {
                // Proveravamo da li je neki item selektovan
                if (listView.SelectedItem is TourDTO selectedTour)
                {
                    // Pozivamo komandu iz ViewModel-a
                    if (DataContext is GuideTourOverviewViewModel vm &&
                        vm.OpenTourDetailsCommand.CanExecute(selectedTour))
                    {
                        vm.OpenTourDetailsCommand.Execute(selectedTour);
                    }
                }
            }
        }
    }
}