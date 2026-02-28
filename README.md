# SIMS RA 2025 Booking

## SRP (Srpski)

- Grupni studentski projekat iz predmeta **Specifikacija i modeliranje softvera**.
- Desktop booking aplikacija za upravljanje:
- smestajem,
- turistickim turama,
- rezervacijama, ocenama, forumima i notifikacijama.
- Implementirana je sa vise korisnickih uloga i odvojenim tokovima rada:
- **Vlasnik**: upravlja smestajima, zahtevima, forumima i statistikama.
- **Gost**: pretrazuje smestaj, rezervise, ocenjuje, salje izmene/otkazivanja i prati notifikacije.
- **Vodic**: kreira i vodi ture, obradjuje zahteve za ture i prati statistiku.
- **Turista**: pregleda ture i rezervise mesta.
- Tehnologije i arhitektura:
- **Jezik**: C#
- **Framework**: .NET 8 (`net8.0-windows`)
- **UI**: WPF (XAML), MVVM pristup (View/ViewModel slojevi)
- **Skladistenje podataka**: CSV fajlovi (bez klasicne baze podataka)
- **Biblioteke**: iTextSharp (PDF izvestaji), OxyPlot.Wpf (grafici/statistika)

## ENG (English)

- Group student project for the **Software Specification and Modeling** course.
- Desktop booking application for managing:
- accommodations,
- tourist tours,
- reservations, ratings, forums, and notifications.
- The system is organized around multiple roles with separate workflows:
- **Owner**: manages accommodations, requests, forums, and statistics.
- **Guest**: searches accommodations, books, rates, sends change/cancellation requests, and tracks notifications.
- **Guide**: creates and runs tours, processes tour requests, and monitors statistics.
- **Tourist**: browses tours and reserves seats.
- Technology and architecture:
- **Language**: C#
- **Framework**: .NET 8 (`net8.0-windows`)
- **UI**: WPF (XAML), MVVM-style structure (View/ViewModel layers)
- **Data storage**: CSV files (no traditional database)
- **Libraries**: iTextSharp (PDF reports), OxyPlot.Wpf (charts/statistics)
