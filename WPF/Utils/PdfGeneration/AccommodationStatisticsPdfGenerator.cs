using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using BookingApp.Services.DTO;

namespace BookingApp.WPF.Utils.PdfGeneration
{
    public class AccommodationStatisticsPdfGenerator
    {
        private readonly Font _titleFont;
        private readonly Font _headerFont;
        private readonly Font _regularFont;
        private readonly Font _boldFont;

        public AccommodationStatisticsPdfGenerator()
        {
            // Koristi standardne fontove bez encoding problema
            _titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
            _headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, new BaseColor(190, 24, 93));
            _regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
            _boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);
        }

        public void GeneratePdf(string accommodationName,
                               IEnumerable<AccommodationStatisticsDTO> statistics,
                               AccommodationStatisticsDTO mostOccupiedPeriod,
                               bool isYearView)
        {
            try
            {
                // Kreiranje jedinstvenog imena fajla
                string safeFileName = SanitizeFileName(accommodationName);
                string fileName = $"Statistika_{safeFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                // Kreiranje PDF dokumenta
                using (var document = new Document(PageSize.A4, 50, 50, 50, 50))
                using (var writer = PdfWriter.GetInstance(document, new FileStream(tempPath, FileMode.Create)))
                {
                    document.Open();

                    // Dodavanje sadržaja
                    AddHeader(document, accommodationName, isYearView);
                    AddMostOccupiedPeriod(document, mostOccupiedPeriod);
                    AddStatisticsTable(document, statistics, isYearView);
                    AddSummary(document, statistics);
                    AddFooter(document);

                    document.Close();
                }

                // Save As dialog
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF fajlovi (*.pdf)|*.pdf",
                    FileName = fileName,
                    DefaultExt = ".pdf",
                    Title = "Sacuvaj PDF izvestaj"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Kopiranje fajla na izabranu lokaciju
                    File.Copy(tempPath, saveDialog.FileName, true);
                    File.Delete(tempPath);

                    System.Windows.MessageBox.Show($"PDF izvestaj je uspesno kreiran!\n\nFajl je sacuvan kao:\n{saveDialog.FileName}",
                        "Uspesno kreiran PDF", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                    // Automatsko otvaranje PDF-a
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception)
                    {
                        // Ako ne može da otvori automatski, nije greška
                    }
                }
                else
                {
                    // Obriši temp fajl ako korisnik otkaže
                    File.Delete(tempPath);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greska pri generisanju PDF-a:\n{ex.Message}",
                    "Greska", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        // Zadržava originalnu metodu za kompatibilnost
        public string GeneratePdfReturnPath(string accommodationName,
                                           IEnumerable<AccommodationStatisticsDTO> statistics,
                                           AccommodationStatisticsDTO mostOccupiedPeriod,
                                           bool isYearView)
        {
            try
            {
                // Kreiranje jedinstvenog imena fajla
                string safeFileName = SanitizeFileName(accommodationName);
                string fileName = $"Statistika_{safeFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                // Kreiranje PDF dokumenta
                using (var document = new Document(PageSize.A4, 50, 50, 50, 50))
                using (var writer = PdfWriter.GetInstance(document, new FileStream(tempPath, FileMode.Create)))
                {
                    document.Open();

                    // Dodavanje sadržaja
                    AddHeader(document, accommodationName, isYearView);
                    AddMostOccupiedPeriod(document, mostOccupiedPeriod);
                    AddStatisticsTable(document, statistics, isYearView);
                    AddSummary(document, statistics);
                    AddFooter(document);

                    document.Close();
                }

                return tempPath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Greska pri generisanju PDF-a: {ex.Message}", ex);
            }
        }

        private string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "Nepoznat";

            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = fileName;

            foreach (var c in invalidChars)
            {
                sanitized = sanitized.Replace(c, '_');
            }

            sanitized = sanitized.Replace(" ", "_");

            while (sanitized.Contains("__"))
            {
                sanitized = sanitized.Replace("__", "_");
            }

            return sanitized.Trim('_');
        }

        private string ConvertToSafeText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            return text
                .Replace("č", "c").Replace("Č", "C")
                .Replace("ć", "c").Replace("Ć", "C")
                .Replace("š", "s").Replace("Š", "S")
                .Replace("ž", "z").Replace("Ž", "Z")
                .Replace("đ", "dj").Replace("Đ", "Dj");
        }

        private void AddHeader(Document document, string accommodationName, bool isYearView)
        {
            var title = new Paragraph("STATISTIKA SMESTAJA", _titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(title);

            var accommodationTitle = new Paragraph(ConvertToSafeText(accommodationName), _headerFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(accommodationTitle);

            var statisticsType = new Paragraph(
                isYearView ? "Statistika po godinama" : "Statistika po mesecima",
                _boldFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(statisticsType);

            var dateGenerated = new Paragraph($"Generisano: {DateTime.Now:dd.MM.yyyy HH:mm}", _regularFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(dateGenerated);

            var line = new Paragraph("_".PadRight(80, '_'), _regularFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 15
            };
            document.Add(line);
        }

        private void AddMostOccupiedPeriod(Document document, AccommodationStatisticsDTO mostOccupied)
        {
            var sectionTitle = new Paragraph("NAJZAUZETIJI PERIOD", _headerFont)
            {
                SpacingBefore = 10,
                SpacingAfter = 10
            };
            document.Add(sectionTitle);

            if (mostOccupied != null)
            {
                var periodInfo = new Paragraph()
                {
                    SpacingAfter = 15
                };

                periodInfo.Add(new Chunk("Period: ", _boldFont));
                periodInfo.Add(new Chunk(ConvertToSafeText(mostOccupied.PeriodName ?? ""), _regularFont));
                periodInfo.Add(new Chunk("\n"));

                periodInfo.Add(new Chunk("Stopa zauzetosti: ", _boldFont));
                periodInfo.Add(new Chunk(mostOccupied.OccupancyRateFormatted ?? "0%", _regularFont));
                periodInfo.Add(new Chunk("\n"));

                periodInfo.Add(new Chunk("Broj rezervacija: ", _boldFont));
                periodInfo.Add(new Chunk(mostOccupied.ReservationsCount.ToString(), _regularFont));
                periodInfo.Add(new Chunk("\n"));

                periodInfo.Add(new Chunk("Broj otkazivanja: ", _boldFont));
                periodInfo.Add(new Chunk(mostOccupied.CancellationsCount.ToString(), _regularFont));
                periodInfo.Add(new Chunk("\n"));

                periodInfo.Add(new Chunk("Broj promena: ", _boldFont));
                periodInfo.Add(new Chunk(mostOccupied.ChangesCount.ToString(), _regularFont));

                document.Add(periodInfo);
            }
            else
            {
                var noData = new Paragraph("Nema dostupnih podataka", _regularFont)
                {
                    SpacingAfter = 15
                };
                document.Add(noData);
            }
        }

        private void AddStatisticsTable(Document document, IEnumerable<AccommodationStatisticsDTO> statistics, bool isYearView)
        {
            var sectionTitle = new Paragraph(
                isYearView ? "DETALJNE STATISTIKE PO GODINAMA" : "DETALJNE STATISTIKE PO MESECIMA",
                _headerFont)
            {
                SpacingBefore = 20,
                SpacingAfter = 15
            };
            document.Add(sectionTitle);

            if (!statistics.Any())
            {
                var noData = new Paragraph("Nema dostupnih podataka za prikaz", _regularFont)
                {
                    SpacingAfter = 20
                };
                document.Add(noData);
                return;
            }

            var table = new PdfPTable(5)
            {
                WidthPercentage = 100,
                SpacingAfter = 20
            };

            table.SetWidths(new float[] { 20f, 20f, 20f, 20f, 20f });

            AddTableHeader(table, "Period");
            AddTableHeader(table, "Zauzetost");
            AddTableHeader(table, "Rezervacije");
            AddTableHeader(table, "Otkazivanja");
            AddTableHeader(table, "Promene");

            foreach (var stat in statistics.OrderBy(s => s.Period))
            {
                AddTableCell(table, ConvertToSafeText(stat.PeriodName ?? ""));
                AddTableCell(table, stat.OccupancyRateFormatted ?? "0%");
                AddTableCell(table, stat.ReservationsCount.ToString());
                AddTableCell(table, stat.CancellationsCount.ToString());
                AddTableCell(table, stat.ChangesCount.ToString());
            }

            document.Add(table);
        }

        private void AddTableHeader(PdfPTable table, string text)
        {
            var cell = new PdfPCell(new Phrase(ConvertToSafeText(text), _boldFont))
            {
                BackgroundColor = new BaseColor(252, 231, 243),
                Padding = 8,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE
            };
            table.AddCell(cell);
        }

        private void AddTableCell(PdfPTable table, string text)
        {
            var cell = new PdfPCell(new Phrase(ConvertToSafeText(text), _regularFont))
            {
                Padding = 6,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE
            };
            table.AddCell(cell);
        }

        private void AddSummary(Document document, IEnumerable<AccommodationStatisticsDTO> statistics)
        {
            if (!statistics.Any()) return;

            var sectionTitle = new Paragraph("SAZETAK", _headerFont)
            {
                SpacingBefore = 20,
                SpacingAfter = 15
            };
            document.Add(sectionTitle);

            var totalReservations = statistics.Sum(s => s.ReservationsCount);
            var totalCancellations = statistics.Sum(s => s.CancellationsCount);
            var totalChanges = statistics.Sum(s => s.ChangesCount);
            var averageOccupancy = statistics.Average(s => s.OccupancyRate);

            var summary = new Paragraph()
            {
                SpacingAfter = 20
            };

            summary.Add(new Chunk("Ukupan broj rezervacija: ", _boldFont));
            summary.Add(new Chunk(totalReservations.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            summary.Add(new Chunk("Ukupan broj otkazivanja: ", _boldFont));
            summary.Add(new Chunk(totalCancellations.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            summary.Add(new Chunk("Ukupan broj promena: ", _boldFont));
            summary.Add(new Chunk(totalChanges.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            summary.Add(new Chunk("Prosecna zauzetost: ", _boldFont));
            summary.Add(new Chunk($"{averageOccupancy:F1}%", _regularFont));
            summary.Add(new Chunk("\n"));

            if (totalReservations > 0)
            {
                var cancellationRate = (double)totalCancellations / totalReservations * 100;
                summary.Add(new Chunk("Stopa otkazivanja: ", _boldFont));
                summary.Add(new Chunk($"{cancellationRate:F1}%", _regularFont));
            }

            document.Add(summary);
        }

        private void AddFooter(Document document)
        {
            var footer = new Paragraph($"Izvestaj generisan iz BookingApp aplikacije - {DateTime.Now:dd.MM.yyyy}",
                FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8, BaseColor.GRAY))
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingBefore = 30
            };
            document.Add(footer);
        }
    }
}