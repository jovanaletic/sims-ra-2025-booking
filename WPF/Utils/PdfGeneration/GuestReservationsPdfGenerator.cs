using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using BookingApp.Services.DTO;

namespace BookingApp.WPF.Utils.PdfGeneration
{
    public class GuestReservationsPdfGenerator
    {
        private readonly Font _titleFont;
        private readonly Font _headerFont;
        private readonly Font _regularFont;
        private readonly Font _boldFont;

        public GuestReservationsPdfGenerator()
        {
            _titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
            _headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, new BaseColor(190, 24, 93));
            _regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
            _boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);
        }

        public static void GenerateScheduledReservationsPdf(UserDTO guest, List<AccommodationReservationDTO> activeReservations, List<AccommodationReservationDTO> finishedReservations)
        {
            var generator = new GuestReservationsPdfGenerator();
            var allScheduled = new List<AccommodationReservationDTO>();
            allScheduled.AddRange(activeReservations);
            allScheduled.AddRange(finishedReservations);

            var scheduled = allScheduled.OrderBy(r => r.StartDate).ToList();
            generator.GeneratePdfReport(scheduled, "IZVESTAJ O ZAKAZANIM REZERVACIJAMA", "zakazane_rezervacije", guest, false);
        }

        public static void GenerateCancelledReservationsPdf(UserDTO guest)
        {
            var generator = new GuestReservationsPdfGenerator();
            var cancelledRepo = new BookingApp.Repository.CancelledReservationRepository();
            var cancelledList = cancelledRepo.GetByGuestId(guest.Id);

            var cancelledDTOs = cancelledList.Select(c => new CancelledReservationDTO(c)).ToList();
            generator.GenerateCancelledPdfReport(cancelledDTOs, "IZVESTAJ O OTKAZANIM REZERVACIJAMA", "otkazane_rezervacije", guest);
        }

        private void GeneratePdfReport(List<AccommodationReservationDTO> reservations, string title, string filename, UserDTO guest, bool isCancelled)
        {
            try
            {
                string safeFileName = SanitizeFileName(filename);
                string fileName = $"{safeFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                using (var document = new Document(PageSize.A4, 50, 50, 50, 50))
                using (var writer = PdfWriter.GetInstance(document, new FileStream(tempPath, FileMode.Create)))
                {
                    document.Open();

                    AddHeader(document, title, guest);
                    AddReservationsTable(document, reservations);
                    AddStatisticsSummary(document, reservations);
                    AddFooter(document);

                    document.Close();
                }

                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF fajlovi (*.pdf)|*.pdf",
                    FileName = fileName,
                    DefaultExt = ".pdf",
                    Title = "Sacuvaj PDF izvestaj"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.Copy(tempPath, saveDialog.FileName, true);
                    File.Delete(tempPath);

                    System.Windows.MessageBox.Show($"PDF izvestaj je uspesno kreiran!\n\nFajl je sacuvan kao:\n{saveDialog.FileName}",
                        "Uspesno kreiran PDF", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception) { }
                }
                else
                {
                    File.Delete(tempPath);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greska pri kreiranju PDF-a:\n{ex.Message}",
                    "Greska", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void GenerateCancelledPdfReport(List<CancelledReservationDTO> cancelledReservations, string title, string filename, UserDTO guest)
        {
            try
            {
                string safeFileName = SanitizeFileName(filename);
                string fileName = $"{safeFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                using (var document = new Document(PageSize.A4, 50, 50, 50, 50))
                using (var writer = PdfWriter.GetInstance(document, new FileStream(tempPath, FileMode.Create)))
                {
                    document.Open();

                    AddHeader(document, title, guest);
                    AddCancelledReservationsTable(document, cancelledReservations);
                    AddCancelledStatisticsSummary(document, cancelledReservations);
                    AddFooter(document);

                    document.Close();
                }

                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF fajlovi (*.pdf)|*.pdf",
                    FileName = fileName,
                    DefaultExt = ".pdf",
                    Title = "Sacuvaj PDF izvestaj"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.Copy(tempPath, saveDialog.FileName, true);
                    File.Delete(tempPath);

                    System.Windows.MessageBox.Show($"PDF izvestaj je uspesno kreiran!\n\nFajl je sacuvan kao:\n{saveDialog.FileName}",
                        "Uspesno kreiran PDF", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception) { }
                }
                else
                {
                    File.Delete(tempPath);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greska pri kreiranju PDF-a:\n{ex.Message}",
                    "Greska", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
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

            return sanitized.Replace(" ", "_").Replace("__", "_").Trim('_');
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

        private void AddHeader(Document document, string title, UserDTO guest)
        {
            var titleParagraph = new Paragraph(ConvertToSafeText(title), _titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(titleParagraph);

            var userInfo = new Paragraph($"Korisnik: {ConvertToSafeText(guest.Username)}", _headerFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(userInfo);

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

        private void AddReservationsTable(Document document, List<AccommodationReservationDTO> reservations)
        {
            if (!reservations.Any())
            {
                var noData = new Paragraph("Nema rezervacija za prikaz", _regularFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(noData);
                return;
            }

            var table = new PdfPTable(6)
            {
                WidthPercentage = 100,
                SpacingAfter = 20
            };

            table.SetWidths(new float[] { 8f, 25f, 20f, 15f, 15f, 10f });

            AddTableHeader(table, "Br.");
            AddTableHeader(table, "Naziv smestaja");
            AddTableHeader(table, "Lokacija");
            AddTableHeader(table, "Pocetak");
            AddTableHeader(table, "Kraj");
            AddTableHeader(table, "Gosti");

            for (int i = 0; i < reservations.Count; i++)
            {
                var reservation = reservations[i];

                AddTableCell(table, (i + 1).ToString());
                AddTableCell(table, reservation.Accommodation?.Name ?? "N/A");
                AddTableCell(table, GetLocationText(reservation.Accommodation?.Location));
                AddTableCell(table, reservation.StartDate?.ToString("dd.MM.yyyy") ?? "N/A");
                AddTableCell(table, reservation.EndDate?.ToString("dd.MM.yyyy") ?? "N/A");
                AddTableCell(table, reservation.GuestsNumber.ToString());
            }

            document.Add(table);
        }

        private void AddCancelledReservationsTable(Document document, List<CancelledReservationDTO> cancelledReservations)
        {
            if (!cancelledReservations.Any())
            {
                var noData = new Paragraph("Nema otkazanih rezervacija za prikaz", _regularFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(noData);
                return;
            }

            var table = new PdfPTable(7)
            {
                WidthPercentage = 100,
                SpacingAfter = 20
            };

            table.SetWidths(new float[] { 6f, 20f, 18f, 12f, 12f, 12f, 20f });

            AddTableHeader(table, "Br.");
            AddTableHeader(table, "Naziv smestaja");
            AddTableHeader(table, "Lokacija");
            AddTableHeader(table, "Pocetak");
            AddTableHeader(table, "Kraj");
            AddTableHeader(table, "Otkazano");
            AddTableHeader(table, "Razlog");

            for (int i = 0; i < cancelledReservations.Count; i++)
            {
                var cancelled = cancelledReservations[i];

                AddTableCell(table, (i + 1).ToString());
                AddTableCell(table, cancelled.Accommodation?.Name ?? "N/A");
                AddTableCell(table, GetLocationText(cancelled.Accommodation?.Location));
                AddTableCell(table, cancelled.StartDate?.ToString("dd.MM.yyyy") ?? "N/A");
                AddTableCell(table, cancelled.EndDate?.ToString("dd.MM.yyyy") ?? "N/A");
                AddTableCell(table, cancelled.CancellationDate.ToString("dd.MM.yyyy"));
                AddTableCell(table, cancelled.CancellationReason ?? "N/A");
            }

            document.Add(table);
        }

        private string GetLocationText(LocationDTO location)
        {
            if (location == null) return "N/A";
            return ConvertToSafeText($"{location.City ?? "N/A"}, {location.Country ?? "N/A"}");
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
            var cell = new PdfPCell(new Phrase(ConvertToSafeText(text ?? "N/A"), _regularFont))
            {
                Padding = 6,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE
            };
            table.AddCell(cell);
        }

        private void AddStatisticsSummary(Document document, List<AccommodationReservationDTO> reservations)
        {
            if (!reservations.Any()) return;

            var sectionTitle = new Paragraph("SAZETAK", _headerFont)
            {
                SpacingBefore = 20,
                SpacingAfter = 15
            };
            document.Add(sectionTitle);

            var totalReservations = reservations.Count;
            var totalGuests = reservations.Sum(r => r.GuestsNumber);

            var summary = new Paragraph()
            {
                SpacingAfter = 20
            };

            summary.Add(new Chunk("Ukupno rezervacija: ", _boldFont));
            summary.Add(new Chunk(totalReservations.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            summary.Add(new Chunk("Ukupno gostiju: ", _boldFont));
            summary.Add(new Chunk(totalGuests.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            if (reservations.Any(r => r.StartDate.HasValue && r.EndDate.HasValue))
            {
                var firstDate = reservations.Where(r => r.StartDate.HasValue).Min(r => r.StartDate.Value);
                var lastDate = reservations.Where(r => r.EndDate.HasValue).Max(r => r.EndDate.Value);

                summary.Add(new Chunk("Period: ", _boldFont));
                summary.Add(new Chunk($"{firstDate:dd.MM.yyyy} - {lastDate:dd.MM.yyyy}", _regularFont));
                summary.Add(new Chunk("\n"));

                var avgDays = reservations
                    .Where(r => r.StartDate.HasValue && r.EndDate.HasValue)
                    .Average(r => (r.EndDate.Value - r.StartDate.Value).TotalDays + 1);

                summary.Add(new Chunk("Prosecan broj dana boravka: ", _boldFont));
                summary.Add(new Chunk($"{avgDays:F1}", _regularFont));
                summary.Add(new Chunk("\n"));
            }

            var topDestinations = reservations
                .Where(r => r.Accommodation?.Location?.City != null)
                .GroupBy(r => r.Accommodation.Location.City)
                .OrderByDescending(g => g.Count())
                .Take(3);

            if (topDestinations.Any())
            {
                var destText = string.Join(", ", topDestinations.Select(g => $"{g.Key} ({g.Count()})"));
                summary.Add(new Chunk("Najcesece destinacije: ", _boldFont));
                summary.Add(new Chunk(ConvertToSafeText(destText), _regularFont));
            }

            document.Add(summary);
        }

        private void AddCancelledStatisticsSummary(Document document, List<CancelledReservationDTO> cancelledReservations)
        {
            var sectionTitle = new Paragraph("SAZETAK", _headerFont)
            {
                SpacingBefore = 20,
                SpacingAfter = 15
            };
            document.Add(sectionTitle);

            var summary = new Paragraph()
            {
                SpacingAfter = 20
            };

            summary.Add(new Chunk("Ukupno otkazanih rezervacija: ", _boldFont));
            summary.Add(new Chunk(cancelledReservations.Count.ToString(), _regularFont));
            summary.Add(new Chunk("\n"));

            if (cancelledReservations.Any())
            {
                var totalGuests = cancelledReservations.Sum(r => r.GuestsNumber);
                summary.Add(new Chunk("Ukupno otkazanih gostiju: ", _boldFont));
                summary.Add(new Chunk(totalGuests.ToString(), _regularFont));
                summary.Add(new Chunk("\n"));

                var firstCancellation = cancelledReservations.Min(r => r.CancellationDate);
                var lastCancellation = cancelledReservations.Max(r => r.CancellationDate);

                summary.Add(new Chunk("Period otkazivanja: ", _boldFont));
                summary.Add(new Chunk($"{firstCancellation:dd.MM.yyyy} - {lastCancellation:dd.MM.yyyy}", _regularFont));
                summary.Add(new Chunk("\n"));

                var topReasons = cancelledReservations
                    .Where(r => !string.IsNullOrEmpty(r.CancellationReason))
                    .GroupBy(r => r.CancellationReason)
                    .OrderByDescending(g => g.Count())
                    .Take(3);

                if (topReasons.Any())
                {
                    var reasonsText = string.Join(", ", topReasons.Select(g => $"{ConvertToSafeText(g.Key)} ({g.Count()})"));
                    summary.Add(new Chunk("Najcesci razlozi otkazivanja: ", _boldFont));
                    summary.Add(new Chunk(reasonsText, _regularFont));
                }
            }
            else
            {
                summary.Add(new Chunk("Nema otkazanih rezervacija za prikaz.", _regularFont));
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