using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Model;

namespace BookingApp.WPF
{
    public partial class AlternativeTours : Window, INotifyPropertyChanged
    {
        public ObservableCollection<Tour> Tours { get; set; }

        private readonly User LoggedInUser;

        public AlternativeTours(List<Tour> alternativeTours, User user)
        {
            InitializeComponent();
            DataContext = this;

            LoggedInUser = user;
            Tours = new ObservableCollection<Tour>(alternativeTours);
            AlternativeToursListView.ItemsSource = Tours;
        }

        private void AlternativeToursListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AlternativeToursListView.SelectedItem is Tour selectedTour)
            {
                var tourInfoWindow = new TourInfo(selectedTour, LoggedInUser);
                tourInfoWindow.ShowDialog();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}


