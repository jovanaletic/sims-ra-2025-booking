using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Utils.Commands;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Threading.Tasks;

namespace BookingApp.WPF.Tablet.ViewModels
{
    public class GuestSelfReviewsViewModel : INotifyPropertyChanged
    {
        private readonly GuestSelfReviewService _service;
        private readonly UserDTO _loggedInUser;

        private ObservableCollection<GuestRatingDTO> _guestRatings;
        public ObservableCollection<GuestRatingDTO> GuestRatings
        {
            get => _guestRatings;
            set { _guestRatings = value; OnPropertyChanged(); }
        }

        private double _avgCleanliness;
        public double AvgCleanliness
        {
            get => _avgCleanliness;
            set { _avgCleanliness = value; OnPropertyChanged(); }
        }

        private double _avgRulesRespect;
        public double AvgRulesRespect
        {
            get => _avgRulesRespect;
            set { _avgRulesRespect = value; OnPropertyChanged(); }
        }

        private PlotModel _chartModel;
        public PlotModel ChartModel
        {
            get => _chartModel;
            set { _chartModel = value; OnPropertyChanged(); }
        }

        // Komande
        public ICommand CloseCommand { get; }
        public event Action RequestClose;

        public GuestSelfReviewsViewModel(UserDTO loggedInUser)
        {
            _loggedInUser = loggedInUser;

            // Ručna injekcija zavisnosti
            var reservationRepo = new Repository.AccommodationReservationRepository();
            _service = new GuestSelfReviewService(
                new Repository.GuestRatingRepository(reservationRepo),
                reservationRepo,
                new Repository.AccommodationRatingRepository(reservationRepo)
            );

            CloseCommand = new RelayCommand<object>(_ => RequestClose?.Invoke());
            LoadRatings();
        }

        private void LoadRatings()
        {
            GuestRatings = _service.GetGuestRatings(_loggedInUser);
            (AvgCleanliness, AvgRulesRespect) = _service.CalculateAverages(GuestRatings);
            CreateChart();
        }

        private void CreateChart()
        {
            var plotModel = new PlotModel
            {
                Background = OxyColors.Transparent,
                PlotAreaBorderThickness = new OxyThickness(0),
                Padding = new OxyThickness(80, 20, 20, 40) // Increased left padding for better label alignment
            };

            // Value axis (X-axis)
            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = 0,
                Maximum = 5,
                MajorStep = 1,
                FontSize = 11,
                TextColor = OxyColor.FromRgb(107, 44, 60),
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(232, 180, 203),
                MinorGridlineStyle = LineStyle.None,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColor.FromRgb(184, 58, 74),
                AxislineThickness = 1,
                Title = "Ocena",
                TitleColor = OxyColor.FromRgb(107, 44, 60),
                TitleFontSize = 11
            };
            plotModel.Axes.Add(valueAxis);

            // Category axis (Y-axis) - Better aligned labels
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                FontSize = 12,
                TextColor = OxyColor.FromRgb(107, 44, 60),
                TickStyle = TickStyle.None,
                MajorGridlineStyle = LineStyle.None,
                MinorGridlineStyle = LineStyle.None,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColor.FromRgb(184, 58, 74),
                AxislineThickness = 1,
                // Better label positioning
                Angle = 0,
                IsZoomEnabled = false,
                IsPanEnabled = false
            };
            categoryAxis.Labels.Add("Čistoća");
            categoryAxis.Labels.Add("Poštovanje pravila");
            plotModel.Axes.Add(categoryAxis);

            // Simplified bar series
            var barSeries = new BarSeries
            {
                FillColor = OxyColor.FromRgb(184, 58, 74),
                StrokeColor = OxyColor.FromRgb(139, 38, 53),
                StrokeThickness = 1
            };

            barSeries.Items.Add(new BarItem { Value = AvgCleanliness });
            barSeries.Items.Add(new BarItem { Value = AvgRulesRespect });

            plotModel.Series.Add(barSeries);

            ChartModel = plotModel;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}