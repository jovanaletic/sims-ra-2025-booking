using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Android.ViewModels
{
    public class HelpPageViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;

        public UserDTO CurrentUser => _currentUser;

        public ObservableCollection<HelpItemViewModel> HelpItems { get; set; }

        public HelpPageViewModel(UserDTO user)
        {
            _currentUser = user;
            InitializeHelpItems();
            InitializeCommands();
        }

        private void InitializeHelpItems()
        {
            HelpItems = new ObservableCollection<HelpItemViewModel>
            {
                new HelpItemViewModel
                {
                    Title = "Pomoć:",
                    Description = "",
                    IconPath = "/Resources/Icons/help.png"
                },
                new HelpItemViewModel
                {
                    Title = "Registracija smestaja:",
                    Description = "Kako uneti naziv, lokaciju, tip, broj gostiju, minimalne dane, otkazne rokove i slike prilikom registracije smestaja.",
                    IconPath = "/Resources/Icons/register.png"
                },
                new HelpItemViewModel
                {
                    Title = "Ocenjivanje gostiju:",
                    Description = "Kako oceniti gosta nakon boravka (1-5 čistoca, pravila + komentar). Podsetnici do 5 dana.",
                    IconPath = "/Resources/Icons/rating.png"
                },
                new HelpItemViewModel
                {
                    Title = "Recenzije gostiju:",
                    Description = "Pregled statistike po smeštajima: rezervacije, otkazivanja, zauzetost.",
                    IconPath = "/Resources/Icons/reviews.png"
                },
                new HelpItemViewModel
                {
                    Title = "Pomeranje rezervacija:",
                    Description = "Kako pregledati i odobriti/odbiti zahteve za pomeranje rezervacija.",
                    IconPath = "/Resources/Icons/requests.png"
                },
                new HelpItemViewModel
                {
                    Title = "Statistike smestaja:",
                    Description = "Kako pregledati broj rezervacija, otkazivanja, pomeranja i zauzetost po godinama/mesecima.",
                    IconPath = "/Resources/Icons/chart.png"
                },
                new HelpItemViewModel
                {
                    Title = "Predlozi uklanjanja i dodavanja smestaja:",
                    Description = "Kako sistem predlaže otvaranje novih ili zatvaranje postojećih smeštaja na osnovu statistike.",
                    IconPath = "/Resources/Icons/info.png"
                },
                new HelpItemViewModel
                {
                    Title = "Forum i komentari, prijava komentara:",
                    Description = "Kako ostavljati komentare kao vlasnik, razlikovanje vlasnika i gostiju, i označavanje foruma kao korisnog, kao i kako prijaviti nevalidan komentar od gosta koji nije boravio na lokaciji.",
                    IconPath = "/Resources/Icons/comments.png"
                }
            };
        }

        private void InitializeCommands()
        {
            // Možete dodati komande za interakciju sa help stavkama
            ShowHelpDetailsCommand = new RelayCommand<HelpItemViewModel>(ShowHelpDetails);
        }

        public ICommand ShowHelpDetailsCommand { get; private set; }

        private void ShowHelpDetails(HelpItemViewModel helpItem)
        {
            // Implementacija za prikazivanje detaljnih informacija o help stavci
            // Na primer, otvaranje detaljnog prozora ili navigacija na specifičnu help stranicu
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class HelpItemViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconPath { get; set; }
    }
}