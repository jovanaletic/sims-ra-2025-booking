using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services.DTO;
using BookingApp.Services;
using BookingApp.Repository;
using BookingApp.WPF.Utils.Commands;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Windows;

namespace BookingApp.WPF.Desktop.ViewModels
{
    public class TourReviewViewModel : INotifyPropertyChanged
    {
        private readonly TourSessionDTO _tourSession;
        private readonly TourDTO _tour;
        private readonly TourRatingService _ratingService;
        private ObservableCollection<TourRatingDTO> _ratings;

        public ObservableCollection<TourRatingDTO> Ratings
        {
            get => _ratings;
            set { _ratings = value; OnPropertyChanged(); }
        }

        public ICommand MarkInvalidCommand { get; }
        public ICommand BackCommand { get; }

       
        public event Action RequestBack;

        public TourReviewViewModel(TourSessionDTO session, TourDTO tour)
        {
            _tourSession = session;
            _tour = tour;
            _ratingService = new TourRatingService(new TourRatingRepository());

            LoadRatings();

         
           MarkInvalidCommand = new RelayCommand<TourRatingDTO>(rating =>
           {
               if (rating == null) return;

               rating.IsValid = !rating.IsValid;
               _ratingService.Update(rating);

               string message = rating.IsValid ? "VALIDNA" : "NEVALIDNA";
               System.Windows.MessageBox.Show($"Ocena je označena kao {message}", "Promena statusa");

               LoadRatings(); 
           });
            BackCommand = new RelayCommand<object>(_ => RequestBack?.Invoke());
        }

        private void LoadRatings()
        {
            var ratings = _ratingService.GetByTourSessionId(_tourSession.Id);
            var guestRepo = new TourGuestRepository();
            var touristRepo = new TouristRepository();

            Console.WriteLine($"Loaded {ratings.Count} ratings from service");

            foreach (var r in ratings)
            {
                Console.WriteLine($"Rating {r.Id}: Images count = {r.Images?.Count ?? 0}");
                if (r.Images != null)
                {
                    foreach (var img in r.Images)
                    {
                        Console.WriteLine($"  Image ID: {img.Id}, Path: '{img.Path}', PackUri: '{img.PackUri}'");
                    }
                }

                r.JoinedAtKeyPointId = _tourSession.TouristJoinedAtKeyPointId.ContainsKey(r.TouristId)
                    ? _tourSession.TouristJoinedAtKeyPointId[r.TouristId]
                    : (int?)null;
                r.JoinedAtKeyPointName = r.JoinedAtKeyPointId.HasValue
                    ? _tour.KeyPoints.FirstOrDefault(kp => kp.Id == r.JoinedAtKeyPointId.Value)?.Name ?? "Nije dosao/la"
                    : "Nije dosao/la";

                var guest = guestRepo.GetById(r.TouristId);
                if (guest != null)
                    r.TouristName = $"{guest.Name} {guest.Surname}";
                else
                {
                    var tourist = touristRepo.GetById(r.TouristId);
                    r.TouristName = tourist != null ? $"{tourist.Name} {tourist.Surname}" : $"Nepoznati ID #{r.TouristId}";
                }
            }

            Ratings = new ObservableCollection<TourRatingDTO>(ratings);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
