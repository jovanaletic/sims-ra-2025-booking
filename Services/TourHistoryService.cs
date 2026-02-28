using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourHistoryService
    {
        private readonly ITourSessionRepository _tourSessionRepo;
        private readonly ITourRepository _tourRepo;

        public TourHistoryService(ITourSessionRepository tourSessionRepo, ITourRepository tourRepo)
        {
            _tourSessionRepo = tourSessionRepo;
            _tourRepo = tourRepo;
        }

        public List<object> GetFinishedToursForGuide(int guideId)
        {
            var finishedSessions = _tourSessionRepo.GetAll()
                                    .Where(s => s.GuideId == guideId && s.EndedAt != null)
                                    .Select(s => new TourSessionDTO(s))
                                    .ToList();

            // Debug
            System.Diagnostics.Debug.WriteLine($"Finished sessions count: {finishedSessions.Count}");

            // Dobij sve ture sa detaljima (uključujući slike)
            var allToursWithDetails = _tourRepo.GetAllWithDetails();

            var displayList = finishedSessions.Select(s =>
            {
                // Uzmi turu sa svim detaljima umesto GetById
                var tourEntity = allToursWithDetails.FirstOrDefault(t => t.Id == s.TourId);
                var tourDTO = tourEntity != null ? new TourDTO(tourEntity) : null;

                return new FinishedTourDisplay
                {
                    TourName = tourDTO?.Name ?? $"Tura #{s.TourId}",
                    StartedAt = s.StartedAt.ToString("dd.MM.yyyy HH:mm"),
                    EndedAt = s.EndedAt?.ToString("dd.MM.yyyy HH:mm") ?? "Nepoznato",
                    TourSession = s,
                    TourDTO = tourDTO,
                    FirstImagePath = tourEntity?.Images?.FirstOrDefault()?.PackUri ?? "",
                    HasImages = tourEntity?.Images?.Any() == true,
                    Location = GetLocationString(tourEntity),
                    Language = tourEntity?.Language ?? "Nepoznato",
                    MaxPeople = tourEntity?.MaxTourists ?? 0,
                    Duration = tourEntity?.DurationHours ?? 0
                };
            }).ToList();

            return displayList.Cast<object>().ToList();
        }

        private string GetLocationString(Tour tourEntity)
        {
            if (tourEntity?.Location == null)
                return "Nepoznato";

            var city = string.IsNullOrEmpty(tourEntity.Location.City) ? "Nepoznato" : tourEntity.Location.City;
            var country = string.IsNullOrEmpty(tourEntity.Location.Country) ? "Nepoznato" : tourEntity.Location.Country;
            return $"{city}, {country}";
        }
    }

    public class FinishedTourDisplay
    {
        public string TourName { get; set; }
        public string StartedAt { get; set; }
        public string EndedAt { get; set; }
        public TourSessionDTO TourSession { get; set; }
        public TourDTO TourDTO { get; set; }
        public string FirstImagePath { get; set; }
        public bool HasImages { get; set; }
        public string Location { get; set; }
        public string Language { get; set; }
        public int MaxPeople { get; set; }
        public double Duration { get; set; }
    }
}