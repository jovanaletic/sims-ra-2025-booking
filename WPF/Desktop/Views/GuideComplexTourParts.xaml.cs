using System.Windows.Controls;
using BookingApp.WPF.Desktop.ViewModels;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.WPF.Desktop.Views
{
    public partial class GuideComplexTourParts : UserControl
    {
        public GuideComplexTourParts()
        {
            InitializeComponent();
        }

        public GuideComplexTourParts(ComplexTourRequestService complexTourRequestService, UserDTO currentGuide) : this()
        {
            DataContext = new GuideComplexTourPartsViewModel(complexTourRequestService, currentGuide);
        }

        // Property za lakše postavljanje konteksta naknadno
        public void SetupViewModel(ComplexTourRequestService complexTourRequestService, UserDTO currentGuide)
        {
            DataContext = new GuideComplexTourPartsViewModel(complexTourRequestService, currentGuide);
        }
    }
}