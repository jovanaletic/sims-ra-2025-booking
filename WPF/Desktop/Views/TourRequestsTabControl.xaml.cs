using System.Windows.Controls;
using BookingApp.WPF.Desktop.Views;
using BookingApp.Services;
using BookingApp.Repository;
using BookingApp.Services.DTO;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class TourRequestsTabControl : UserControl
    {
        public TourRequestsTabControl()
        {
            InitializeComponent();
            LoadTabContent();
        }

        private void LoadTabContent()
        {
            // Kreiraj i učitaj kontrole za tabove
            var allRequestsControl = new GuideViewTourRequests();
            var statisticsControl = new TourRequestStatistics();

            // Postavi sadržaj tabova
            AllRequestsContent.Content = allRequestsControl;
            StatisticsContent.Content = statisticsControl;

            // Učitaj treći tab za kompleksne ture
            LoadComplexToursTab();

            // Poveži DataContext-e kada se setuje glavni ViewModel
            DataContextChanged += (s, e) =>
            {
                if (DataContext is ViewModels.TourRequestsTabViewModel tabViewModel)
                {
                    allRequestsControl.DataContext = tabViewModel.AllRequestsViewModel;
                    statisticsControl.DataContext = tabViewModel.StatisticsViewModel;
                    tabViewModel.StatisticsViewModel.RequestCreateTour += tabViewModel.OnRequestCreateTour;

                    // Refresh complex tours tab sa pravim guide objektom
                    LoadComplexToursTab();
                }
            };
        }

        private void LoadComplexToursTab()
        {
            try
            {
                // Kreiraj servise
                var complexTourPartRepository = new ComplexTourPartRepository();
                var complexTourRequestRepository = new ComplexTourRequestRepository();
                var tourRepository = new TourRepository();

                var complexTourRequestService = new ComplexTourRequestService(
                    complexTourPartRepository,
                    complexTourRequestRepository,
                    tourRepository
                );

                // Dobij UserDTO umesto int
                UserDTO currentGuide = GetCurrentGuide();

                if (currentGuide != null)
                {
                    var complexToursControl = new GuideComplexTourParts(complexTourRequestService, currentGuide);
                    ComplexToursContent.Content = complexToursControl;
                }
                else
                {
                    ComplexToursContent.Content = new TextBlock
                    {
                        Text = "Učitavanje kompleksnih tura...",
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                        VerticalAlignment = System.Windows.VerticalAlignment.Center
                    };
                }
            }
            catch (System.Exception ex)
            {
                // Fallback u slučaju greške
                ComplexToursContent.Content = new TextBlock
                {
                    Text = "Greška pri učitavanju kompleksnih tura: " + ex.Message,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    TextWrapping = System.Windows.TextWrapping.Wrap,
                    Margin = new System.Windows.Thickness(20)
                };
            }
        }

        private UserDTO GetCurrentGuide()
        {
            if (DataContext is ViewModels.TourRequestsTabViewModel tabViewModel)
            {
                return tabViewModel.CurrentGuide;
            }

            return null;
        }
    }
}