using BookingApp.WPF.Desktop.ViewModels;
using BookingApp.WPF.Utils.Commands;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class ImagePickerViewModel : INotifyPropertyChanged
    {
        private readonly TourFormViewModel _mainViewModel;

        public event Action RequestClose;
        public event PropertyChangedEventHandler PropertyChanged;

        private ObservableCollection<SelectableImage> _availableImages = new ObservableCollection<SelectableImage>();
        public ObservableCollection<SelectableImage> AvailableImages
        {
            get => _availableImages;
            set
            {
                _availableImages = value;
                OnPropertyChanged();
            }
        }

        public ICommand FinishCommand { get; }
        public ICommand CancelPickerCommand { get; }

        public ImagePickerViewModel(TourFormViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;

            LoadAvailableImages();

            _mainViewModel.OnImageSelectionChanged += RefreshImageSelection;

            FinishCommand = new RelayCommand<object>(_ => FinishSelection());
            CancelPickerCommand = new RelayCommand<object>(_ => RequestClose?.Invoke());
        }

        private void RefreshImageSelection()
        {
            foreach (var image in AvailableImages)
            {
                bool shouldBeSelected = _mainViewModel.SelectedImagePaths.Contains(image.ImagePath);
                if (image.IsSelected != shouldBeSelected)
                {
                    image.OnSelectionChanged = null;
                    image.IsSelected = shouldBeSelected;
                    image.OnSelectionChanged = HandleImageSelectionChanged;
                }
            }
        }

        private void LoadAvailableImages()
        {
            string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");

            if (Directory.Exists(imageDir))
            {
                var imageFiles = Directory.GetFiles(imageDir, "*.*")
                    .Where(file => file.ToLower().EndsWith(".jpg") ||
                                  file.ToLower().EndsWith(".jpeg") ||
                                  file.ToLower().EndsWith(".png"))
                    .Select(file => $"Resources/Images/{Path.GetFileName(file)}")
                    .ToList();

                AvailableImages.Clear();
                foreach (var imagePath in imageFiles)
                {
                    var selectableImage = new SelectableImage
                    {
                        ImagePath = imagePath,
                        IsSelected = _mainViewModel.SelectedImagePaths.Contains(imagePath)
                    };

                    selectableImage.OnSelectionChanged = HandleImageSelectionChanged;
                    AvailableImages.Add(selectableImage);
                }
            }
        }

        private void HandleImageSelectionChanged(SelectableImage image)
        {
            if (image.IsSelected)
            {
                
                if (!_mainViewModel.SelectedImagePaths.Contains(image.ImagePath))
                {
                    _mainViewModel.SelectedImagePaths.Add(image.ImagePath);
                }
            }
            else
            {
               
                if (_mainViewModel.SelectedImagePaths.Contains(image.ImagePath))
                {
                    _mainViewModel.SelectedImagePaths.Remove(image.ImagePath);
                }
            }
        }

        private void FinishSelection()
        {
            
            _mainViewModel.OnImageSelectionChanged -= RefreshImageSelection;
            RequestClose?.Invoke();
        }

       
        public void Cleanup()
        {
            _mainViewModel.OnImageSelectionChanged -= RefreshImageSelection;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}