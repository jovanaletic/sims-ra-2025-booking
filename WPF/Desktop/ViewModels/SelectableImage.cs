using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class SelectableImage : INotifyPropertyChanged
    {
        private bool _isSelected;

        public string ImagePath { get; set; }
        public string FileName => Path.GetFileName(ImagePath);

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged();
                OnSelectionChanged?.Invoke(this);
            }
        }

        public Action<SelectableImage> OnSelectionChanged { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}