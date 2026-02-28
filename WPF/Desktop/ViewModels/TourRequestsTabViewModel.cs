using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.Views;
using BookingApp.WPF.Utils.Commands;
using BookingApp.Repository;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourRequestsTabViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestService _tourRequestService;
        private readonly int _guideId;

        public TourRequestsTabViewModel(TourRequestService tourRequestService, int guideId)
        {
            _tourRequestService = tourRequestService;
            _guideId = guideId;

            // DODAJ: Učitaj UserDTO iz guideId
            var userRepository = new UserRepository();
            var user = userRepository.GetById(guideId);
            if (user != null)
            {
                CurrentGuide = new UserDTO(user);
            }

            // Kreiraj child ViewModels
            AllRequestsViewModel = new GuideViewTourRequestsViewModel(_tourRequestService, _guideId);
            StatisticsViewModel = new TourRequestStatisticsViewModel(_tourRequestService);
        }

        // DODAJ: Public property za CurrentGuide
        public int GuideId => _guideId;
        public UserDTO CurrentGuide { get; private set; }

        public GuideViewTourRequestsViewModel AllRequestsViewModel { get; }
        public TourRequestStatisticsViewModel StatisticsViewModel { get; }

        private int _selectedTabIndex;
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                _selectedTabIndex = value;
                OnPropertyChanged();
                OnTabChanged();
            }
        }

        private void OnTabChanged()
        {
            switch (SelectedTabIndex)
            {
                case 0:
                    AllRequestsViewModel.LoadTourRequestsCommand.Execute(null);
                    break;
                case 1:
                    StatisticsViewModel.LoadStatisticsCommand.Execute(null);
                    break;
            }
        }

        public ICommand ShowTutorialCommand => new RelayCommand<object>(_ => ShowTutorial());

        private void ShowTutorial()
        {
            try
            {
                var tutorialWindow = new TutorialWindow();
                tutorialWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri otvaranju tutorial-a: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ICommand _generatePDFReportCommand;
        public ICommand GeneratePDFReportCommand
        {
            get
            {
                return _generatePDFReportCommand ??= new RelayCommand<object>(_ => GeneratePDFReport());
            }
        }

        private void GeneratePDFReport()
        {
            try
            {
                var reportGenerator = new TourRequestReportGenerator();

                Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog()
                {
                    Title = "Sačuvaj PDF izveštaj",
                    Filter = "PDF fajlovi (*.pdf)|*.pdf",
                    DefaultExt = "pdf",
                    FileName = $"Statistika_Zahteva_Za_Ture_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.pdf",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string selectedPath = saveFileDialog.FileName;
                    reportGenerator.GeneratePDFReport(selectedPath);
                    MessageBoxResult result = MessageBox.Show(
                        $"PDF izveštaj je uspešno kreiran!\n\nLokacija: {selectedPath}\n\nDa li želite da otvorite fajl?",
                        "Uspeh",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information);
                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                            {
                                FileName = selectedPath,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception openEx)
                        {
                            MessageBox.Show($"Fajl je kreiran ali se ne može otvoriti:\n{openEx.Message}",
                                          "Upozorenje",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri kreiranju PDF izveštaja:\n{ex.Message}",
                              "Greška",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        public event Action<TourSuggestionDTO> RequestCreateTour;

        public void OnRequestCreateTour(TourSuggestionDTO suggestion)
        {
            RequestCreateTour?.Invoke(suggestion);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}