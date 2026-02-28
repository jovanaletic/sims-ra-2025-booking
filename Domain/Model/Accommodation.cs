using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public enum AccommodationType { Apartment, House, Cottage }

    public class Accommodation : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public AccommodationType Type { get; set; }
        public int MaxGuests { get; set; }
        public int MinReservationDays { get; set; }
        public int CancellationDeadlineDays { get; set; } = 1;
        public List<Image> Images { get; set; } = new List<Image>();
        public User Owner { get; set; }

        private int _currentImageIndex = 0;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (_currentImageIndex != value)
                {
                    _currentImageIndex = value;
                    OnPropertyChanged(nameof(CurrentImage));
                }
            }
        }

        public Image CurrentImage => GetCurrentImage();

        private Image GetCurrentImage()
        {
            if (Images == null || Images.Count == 0) return null;
            if (CurrentImageIndex < 0) CurrentImageIndex = 0;
            if (CurrentImageIndex >= Images.Count) CurrentImageIndex = Images.Count - 1;
            return Images[CurrentImageIndex];
        }

        public Accommodation() { }

        public Accommodation(int id, string name, Location location, AccommodationType type, int maxGuests, int minReservationDays, int cancellationDeadlineDays, List<Image> images, User owner)
        {
            Id = id;
            Name = name;
            Location = location;
            Type = type;
            MaxGuests = maxGuests;
            MinReservationDays = minReservationDays;
            CancellationDeadlineDays = cancellationDeadlineDays;
            Images = images ?? new List<Image>();
            Owner = owner;
            CurrentImageIndex = 0;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                Location.Id.ToString(),
                Type.ToString(),
                MaxGuests.ToString(),
                MinReservationDays.ToString(),
                CancellationDeadlineDays.ToString(),
                SerializeImages(),
                Owner.Id.ToString()
            };
        }

        private string SerializeImages()
        {
            return (Images != null && Images.Count > 0)
                ? string.Join(";", Images.ConvertAll(i => i.Id.ToString()))
                : "";
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            Location = new Location { Id = int.Parse(values[2]) };
            Type = Enum.Parse<AccommodationType>(values[3]);
            MaxGuests = int.Parse(values[4]);
            MinReservationDays = int.Parse(values[5]);
            CancellationDeadlineDays = int.Parse(values[6]);
            Images = DeserializeImages(values[7]);
            Owner = new User { Id = int.Parse(values[8]) };
            CurrentImageIndex = 0;
        }

        private List<Image> DeserializeImages(string serialized)
        {
            var images = new List<Image>();
            if (!string.IsNullOrEmpty(serialized))
            {
                var imageRepo = new ImageRepository();
                foreach (var idStr in serialized.Split(';'))
                {
                    if (int.TryParse(idStr, out int imgId))
                    {
                        var img = imageRepo.GetById(imgId);
                        if (img != null) images.Add(img);
                    }
                }
            }
            return images;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
