using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourHistory : UserControl
    {
        // Event koji MainWindow hvata da otvori TourReview
        public event Action<object> RequestReview;

        public TourHistory(UserDTO guide)
        {
            InitializeComponent();
            var vm = new TourHistoryViewModel(guide);
            DataContext = vm;

            // Forward Review event
            vm.ReviewCommand = new RelayCommand<object>(item => RequestReview?.Invoke(item));
        }

    }
}
