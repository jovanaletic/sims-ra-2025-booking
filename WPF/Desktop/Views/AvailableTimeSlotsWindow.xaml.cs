using System.Collections.Generic;
using System.Windows;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.WPF.Desktop.ViewModels;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class AvailableTimeSlotsWindow : Window
    {
        private AvailableTimeSlotsViewModel _viewModel;

        public AvailableTimeSlotsWindow(
            List<AvailableTimeSlotDTO> availableSlots,
            ComplexTourPartDTO tourPart,
            ComplexTourRequestService complexTourRequestService,
            int guideId)
        {
            InitializeComponent();

            _viewModel = new AvailableTimeSlotsViewModel(
                availableSlots, tourPart, complexTourRequestService, guideId);

            
            _viewModel.RequestClose += OnRequestClose;

            DataContext = _viewModel;
        }

        private void OnRequestClose(object sender, bool dialogResult)
        {
            DialogResult = dialogResult;
            Close();
        }

      
        private void Window_Closed(object sender, System.EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.RequestClose -= OnRequestClose;
            }
        }
    }
}