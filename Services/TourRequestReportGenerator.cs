using BookingApp.Domain.Model;
using BookingApp.Repository;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Collections.Generic;
using System.IO;
using System;
using System.Linq;
namespace BookingApp.Services
{
    public class TourRequestReportGenerator
    {
        private static readonly BaseColor DarkPink = new BaseColor(199, 21, 133);
        public void GeneratePDFReport(string outputPath = "Statistika_Zahteva_Za_Ture.pdf")
        {
            var tourRequestRepository = new TourRequestRepository();
            var tourRequests = tourRequestRepository.GetAll();
            var statistics = CalculateStatistics(tourRequests);
            CreatePDF(statistics, tourRequests, outputPath);
            Console.WriteLine($"PDF izveštaj kreiran: {outputPath}");
        }
        private TourRequestStatistics CalculateStatistics(List<TourRequest> requests)
        {
            int total = requests.Count;
            int accepted = requests.Count(r => r.Status == TourRequest.TourRequestStatus.Accepted);
            int pending = requests.Count(r => r.Status == TourRequest.TourRequestStatus.Pending);
            int invalid = requests.Count(r => r.Status == TourRequest.TourRequestStatus.Invalid);
            return new TourRequestStatistics
            {
                Total = total,
                Accepted = accepted,
                Pending = pending,
                Invalid = invalid,
                AcceptedPercentage = CalculatePercentage(accepted, total),
                PendingPercentage = CalculatePercentage(pending, total),
                InvalidPercentage = CalculatePercentage(invalid, total)
            };
        }
        private double CalculatePercentage(int count, int total) =>
            total > 0 ? (double)count / total * 100 : 0;
        private void CreatePDF(TourRequestStatistics stats, List<TourRequest> requests, string outputPath)
        {
            using (var fileStream = new FileStream(outputPath, FileMode.Create))
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, fileStream);
                try
                {
                    document.Open();
                    AddHeader(document, stats);
                    CreateStatisticsTable(document, stats);
                    document.Add(new Paragraph(" "));
                    CreateDetailedTable(document, requests);
                }
                finally
                {
                    if (document.IsOpen()) document.Close();
                }
            }
        }
        private void AddHeader(Document document, TourRequestStatistics stats)
        {
            Font titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD, DarkPink);
            Paragraph title = new Paragraph("STATISTIKA ZAHTEVA ZA TURE", titleFont) { Alignment = Element.ALIGN_CENTER };
            document.Add(title);
            Font dateFont = FontFactory.GetFont("Arial", 10);
            Paragraph date = new Paragraph($"Kreiran: {DateTime.Now:dd.MM.yyyy HH:mm}", dateFont) { Alignment = Element.ALIGN_RIGHT };
            document.Add(date);
            document.Add(new Paragraph(" "));
            Font textFont = FontFactory.GetFont("Arial", 12);
            document.Add(new Paragraph($"Ukupan broj zahteva: {stats.Total}", textFont));
            document.Add(new Paragraph($"Prihvaceno: {stats.Accepted} ({stats.AcceptedPercentage:F1}%)", textFont));
            document.Add(new Paragraph($"Na cekanju: {stats.Pending} ({stats.PendingPercentage:F1}%)", textFont));
            document.Add(new Paragraph($"Neispravno: {stats.Invalid} ({stats.InvalidPercentage:F1}%)", textFont));
            document.Add(new Paragraph(" "));
        }
        private void CreateStatisticsTable(Document document, TourRequestStatistics stats)
        {
            PdfPTable table = new PdfPTable(3) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 40f, 30f, 30f });
            AddTableHeaders(table, new[] { "Status", "Broj zahteva", "Procenat" });
            AddStatisticsRows(table, stats);
            document.Add(table);
        }
        private void AddTableHeaders(PdfPTable table, string[] headers)
        {
            Font headerFont = FontFactory.GetFont("Arial", 12, Font.BOLD);
            foreach (string header in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = DarkPink,
                    Padding = 8f,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                table.AddCell(cell);
            }
        }
        private void AddStatisticsRows(PdfPTable table, TourRequestStatistics stats)
        {
            Font cellFont = FontFactory.GetFont("Arial", 11);
            AddRow(table, cellFont, "Prihvaceno", stats.Accepted.ToString(), $"{stats.AcceptedPercentage:F1}%");
            AddRow(table, cellFont, "Na cekanju", stats.Pending.ToString(), $"{stats.PendingPercentage:F1}%");
            AddRow(table, cellFont, "Neispravno", stats.Invalid.ToString(), $"{stats.InvalidPercentage:F1}%");
        }
        private void AddRow(PdfPTable table, Font font, params string[] values)
        {
            foreach (string value in values)table.AddCell(new Phrase(value, font));
        }
        private void CreateDetailedTable(Document document, List<TourRequest> requests)
        {
            Font subtitleFont = FontFactory.GetFont("Arial", 14, Font.BOLD, DarkPink);
            document.Add(new Paragraph("DETALJAN PREGLED ZAHTEVA", subtitleFont));
            document.Add(new Paragraph(" "));
            PdfPTable detailTable = new PdfPTable(6) { WidthPercentage = 100 };
            detailTable.SetWidths(new float[] { 10f, 25f, 15f, 15f, 20f, 15f });
            Font headerFont = FontFactory.GetFont("Arial", 10, Font.BOLD);
            AddTableHeaders(detailTable, new[] { "ID", "Opis", "Jezik", "Br. ljudi", "Kreiran", "Status" });
            Font cellFont = FontFactory.GetFont("Arial", 9);
            foreach (var request in requests.OrderBy(r => r.Id))
            {
                AddRow(detailTable, cellFont,
                    request.Id.ToString(),
                    request.Description ?? "",
                    request.Language ?? "",
                    request.NumberOfPeople.ToString(),
                    request.CreatedAt.ToString("dd.MM.yyyy"),
                    GetStatusText(request.Status));
            }
            document.Add(detailTable);
        }
        private string GetStatusText(TourRequest.TourRequestStatus status) => status switch
        {
            TourRequest.TourRequestStatus.Pending => "Na cekanju",
            TourRequest.TourRequestStatus.Accepted => "Prihvaceno",
            TourRequest.TourRequestStatus.Invalid => "Neispravno",
            _ => "Nepoznato"
        };
    }
    public class TourRequestStatistics
    {
        public int Total { get; set; }
        public int Accepted { get; set; }
        public int Pending { get; set; }
        public int Invalid { get; set; }
        public double AcceptedPercentage { get; set; }
        public double PendingPercentage { get; set; }
        public double InvalidPercentage { get; set; }
    }
}