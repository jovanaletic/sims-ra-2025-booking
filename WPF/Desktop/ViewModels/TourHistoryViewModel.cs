using BookingApp.Services.DTO;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services;
using System.Linq;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourHistoryViewModel : INotifyPropertyChanged
    {
        private readonly TourHistoryService _historyService;
        private readonly UserDTO _currentGuide;

        public ObservableCollection<FinishedTourDisplay> FinishedTours { get; set; }

       
        public ICommand ReviewCommand { get; set; }

        public event Action<FinishedTourDisplay> RequestReview;

        public TourHistoryViewModel(UserDTO guide)
        {
            _currentGuide = guide ?? throw new ArgumentNullException(nameof(guide));
            _historyService = new TourHistoryService(
                new TourSessionRepository(),
                new TourRepository()
            );

            LoadFinishedTours();

            ReviewCommand = new RelayCommand<FinishedTourDisplay>(tour =>
            {
                RequestReview?.Invoke(tour);
            });
        }

        public void LoadFinishedTours()
        {
            var displayList = _historyService.GetFinishedToursForGuide(_currentGuide.Id);
            FinishedTours = new ObservableCollection<FinishedTourDisplay>(displayList.Cast<FinishedTourDisplay>());
            OnPropertyChanged(nameof(FinishedTours));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}