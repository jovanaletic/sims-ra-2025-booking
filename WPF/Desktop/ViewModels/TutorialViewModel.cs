using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.WPF.Utils.Commands;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TutorialViewModel : INotifyPropertyChanged
    {
        private MediaElement _mediaElement;
        private bool _isPlaying;
        private bool _isPaused;
        private double _volume = 0.5;
        private string _statusMessage;
        private string _statusColor = "Red";

        public bool IsPlaying
        {
            get => _isPlaying;
            set { _isPlaying = value; OnPropertyChanged(); }
        }

        public bool IsPaused
        {
            get => _isPaused;
            set { _isPaused = value; OnPropertyChanged(); }
        }

        public double Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Max(0, Math.Min(1, value));
                OnPropertyChanged();
                if (_mediaElement != null)
                    _mediaElement.Volume = _volume;
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasStatus));
            }
        }

        public string StatusColor
        {
            get => _statusColor;
            set
            {
                _statusColor = value;
                OnPropertyChanged();
            }
        }

        public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

        public ICommand PlayCommand { get; }
        public ICommand PauseCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand RewindCommand { get; }
        public ICommand VolumeUpCommand { get; }
        public ICommand VolumeDownCommand { get; }
        public ICommand ReloadVideoCommand { get; }
        public ICommand CloseCommand { get; }

        public TutorialViewModel()
        {
            PlayCommand = new RelayCommand<object>(_ => Play());
            PauseCommand = new RelayCommand<object>(_ => Pause());
            StopCommand = new RelayCommand<object>(_ => Stop());
            RewindCommand = new RelayCommand<object>(_ => Rewind());
            VolumeUpCommand = new RelayCommand<object>(_ => VolumeUp());
            VolumeDownCommand = new RelayCommand<object>(_ => VolumeDown());
            ReloadVideoCommand = new RelayCommand<object>(_ => ReloadVideo()); 
            CloseCommand = new RelayCommand<Window>(CloseWindow);
        }

        public void SetMediaElement(MediaElement mediaElement)
        {
            _mediaElement = mediaElement;
            if (_mediaElement != null)
            {
                _mediaElement.Volume = Volume;

              
                _mediaElement.MediaOpened += (s, e) =>
                {
                    StatusMessage = "";
                    StatusColor = "Green";
                };

                _mediaElement.MediaFailed += (s, e) =>
                {
                    StatusMessage = $"Greška pri učitavanju video-a: {e.ErrorException.Message}";
                    StatusColor = "Red";
                };

               
                ReloadVideo();
            }
        }

        private void Play()
        {
            try
            {
                _mediaElement?.Play();
                IsPlaying = true;
                IsPaused = false;
                StatusMessage = "";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri reprodukciji: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void Pause()
        {
            try
            {
                _mediaElement?.Pause();
                IsPlaying = false;
                IsPaused = true;
                StatusMessage = "Video pauziran";
                StatusColor = "Orange";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri pauziranju: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void Stop()
        {
            try
            {
                _mediaElement?.Stop();
                IsPlaying = false;
                IsPaused = false;
                StatusMessage = "Video zaustavljen";
                StatusColor = "Gray";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri zaustavljanju: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void Rewind()
        {
            try
            {
                if (_mediaElement != null)
                {
                    _mediaElement.Position = TimeSpan.Zero;
                    StatusMessage = "Video vraćen na početak";
                    StatusColor = "Blue";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri vraćanju: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void VolumeUp()
        {
            Volume += 0.1;
            StatusMessage = $"Volume: {(Volume * 100):F0}%";
            StatusColor = "Blue";
        }

        private void VolumeDown()
        {
            Volume -= 0.1;
            StatusMessage = $"Volume: {(Volume * 100):F0}%";
            StatusColor = "Blue";
        }

        private void ReloadVideo()
        {
            try
            {
                StatusMessage = "Učitavanje video-a...";
                StatusColor = "Blue";

                if (_mediaElement != null)
                {
                   
                    string appPath = AppDomain.CurrentDomain.BaseDirectory;

                    var possiblePaths = new[]
                    {
                        
                        System.IO.Path.Combine(appPath, "Resources", "Videos", "tutorial.mp4"),
                        System.IO.Path.Combine(appPath, "Resources", "tutorial.mp4"),
                        System.IO.Path.Combine(appPath, "Videos", "tutorial.mp4"),
                        System.IO.Path.Combine(appPath, "tutorial.mp4")
                    };

                    bool loaded = false;
                    string lastError = "";

                    foreach (var path in possiblePaths)
                    {
                        try
                        {
                            if (System.IO.File.Exists(path))
                            {
                                _mediaElement.Source = new Uri(path, UriKind.Absolute);
                                loaded = true;
                                StatusMessage = $"Video učitan: {System.IO.Path.GetFileName(path)}";
                                StatusColor = "Green";
                                break;
                            }
                            else
                            {
                                lastError = $"Fajl ne postoji: {path}";
                            }
                        }
                        catch (Exception ex)
                        {
                            lastError = ex.Message;
                            continue;
                        }
                    }

                    if (!loaded)
                    {
                        StatusMessage = $"Video fajl nije pronađen. Poslednja greška: {lastError}";
                        StatusColor = "Red";
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void CloseWindow(Window window)
        {
            try
            {
                Stop();
                window?.Close();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri zatvaranju: {ex.Message}";
                StatusColor = "Red";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}