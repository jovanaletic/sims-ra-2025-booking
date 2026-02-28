using System;

namespace BookingApp.Services.DTO
{
    public class TourSuggestionDTO
    {
        public string SuggestedLocation { get; set; }
        public int LocationRequestCount { get; set; }
        public string SuggestedLanguage { get; set; }
        public int LanguageRequestCount { get; set; }
        public DateTime BasedOnRequestsFrom { get; set; }
        public DateTime BasedOnRequestsTo { get; set; }

        // Pomoćne property za prikaz
        public string LocationSuggestionText =>
            $"Najtraženija lokacija: {SuggestedLocation} ({LocationRequestCount} zahteva)";

        public string LanguageSuggestionText =>
            $"Najtraženiji jezik: {SuggestedLanguage} ({LanguageRequestCount} zahteva)";

        public string PeriodText =>
            $"Na osnovu zahteva od {BasedOnRequestsFrom:dd.MM.yyyy} do {BasedOnRequestsTo:dd.MM.yyyy}";
    }
}