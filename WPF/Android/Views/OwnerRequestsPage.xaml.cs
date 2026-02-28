using BookingApp.Services.DTO;
using BookingApp.WPF.Android.ViewModels;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class OwnerRequestsPage : Page
    {
        public OwnerRequestsPage(UserDTO owner)
        {
            InitializeComponent();
            DataContext = new OwnerRequestsViewModel(owner);
        }
    }
}