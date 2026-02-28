using BookingApp.WPF.Android.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace BookingApp.WPF.Android.Views
{
    public partial class ImagePickerPage : Page
    {
        private readonly AccommodationFormViewModel _viewModel;
        private readonly AccommodationFormPage _parentPage;
        private List<SelectableImage> _images;

        public ImagePickerPage(AccommodationFormViewModel viewModel, AccommodationFormPage parentPage)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _parentPage = parentPage;
            LoadImages();
        }

        private void LoadImages()
        {
            string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
            if (!Directory.Exists(imageDir)) return;

            _images = Directory.GetFiles(imageDir)
                .Select(path => new SelectableImage
                {
                    FileName = Path.GetFileName(path),
                    AbsolutePath = path,
                    IsSelected = false
                })
                .ToList();

            ImageListControl.ItemsSource = _images;
        }

        private void Add_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            foreach (var img in _images.Where(i => i.IsSelected))
            {
                string relativePath = $"Resources/Images/{img.FileName}";
                if (!_viewModel.SelectedImagePaths.Contains(relativePath))
                    _viewModel.SelectedImagePaths.Add(relativePath);
            }

            _parentPage.CloseImagePicker();
        }

        private void Cancel_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _parentPage.CloseImagePicker();
        }
    }
}
