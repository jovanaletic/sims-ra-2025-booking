using BookingApp.Repository;
using BookingApp.Services.DTO;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.WPF.Android.Views;  // za OwnerAccommodationOverview
using BookingApp.WPF.Tablet.Views;   // za AccommodationOverview
using BookingApp.WPF.Desktop.Views;   // za GuideTourOverview

namespace BookingApp.WPF
{
    public partial class SignInForm : Window
    {
        private readonly UserRepository _repository;
        public UserDTO CurrentUser { get; set; }

        public SignInForm()
        {
            InitializeComponent();
            _repository = new UserRepository();

           
            CurrentUser = new UserDTO();
            DataContext = CurrentUser;
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            var user = _repository.GetByUsername(CurrentUser.Username);

            if (user == null)
            {
                ShowError("Wrong username!");
                return;
            }

            if (user.Password != txtPassword.Password)
            {
                ShowError("Wrong password!");
                return;
            }

            ProceedWithLogin(user);
            Close();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ProceedWithLogin(BookingApp.Domain.Model.User user)
        {
            UserDTO userDto = new UserDTO(user);

            switch (user.Role)
            {
                case BookingApp.Domain.Model.UserRole.Vlasnik:
                    new MainMobileWindow(userDto).Show();
                    break;
                case BookingApp.Domain.Model.UserRole.Gost:
                    new MainTabletWindow(userDto).Show();
                    break;
                case BookingApp.Domain.Model.UserRole.Vodic:
                    new GuideMainWindow(userDto).Show();    
                    break;
                case BookingApp.Domain.Model.UserRole.Turista:
                    new TourOverview(user).Show();  
                    break;
            }
        }

    }
}
