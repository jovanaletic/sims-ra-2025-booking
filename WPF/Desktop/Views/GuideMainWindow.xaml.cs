using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;
using System.Windows;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class GuideMainWindow : Window
    {
        public GuideMainWindow(UserDTO guide)
        {
            InitializeComponent();
            this.DataContext = new GuideMainWindowViewModel(guide, this);
        }
    }
}
