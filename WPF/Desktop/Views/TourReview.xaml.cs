using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using System;
using System.Windows.Controls;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourReview : UserControl
    {
        public event Action RequestBack;

        public TourReview(TourSessionDTO tourSession, TourDTO tour)
        {
            InitializeComponent();
            var vm = new TourReviewViewModel(tourSession, tour);
            vm.RequestBack += () => RequestBack?.Invoke(); // forward event
            DataContext = vm;
        }
    }
}
