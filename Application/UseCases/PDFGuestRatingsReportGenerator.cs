using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using BookingApp.DTO;
using Microsoft.Win32;

namespace BookingApp.Application.UseCases
{
    public class PDFGuestRatingsReportGenerator
    {
        public void GenerateAndSavePdf(List<GuestRatingReportDTO> ratings, string period, string logoPath)
        {
            // Create a new PDF document
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Izveštaj o ocenama gostiju";

            // Create an empty page
            PdfPage page = document.AddPage();

            // Get an XGraphics object for drawing
            XGraphics gfx = XGraphics.FromPdfPage(page);

            string backgroundPath = @"C:\Users\shomi\Downloads\background (1).png";
            XImage background = XImage.FromFile(backgroundPath);
            gfx.DrawImage(background, 0, 0, page.Width, page.Height);

            // Draw the logo image in the upper left corner
            if (File.Exists(logoPath))
            {
                XImage logo = XImage.FromFile(logoPath);
                gfx.DrawImage(logo, 10, 10, 70, 70);
            }

            // Create fonts
            XFont titleFont = new XFont("Times New Roman", 20, XFontStyleEx.Bold);
            XFont regularFont = new XFont("Times New Roman", 12, XFontStyleEx.Regular);
            XFont boldFont = new XFont("Times New Roman", 12, XFontStyleEx.Bold);

            // Draw the title text centered
            gfx.DrawString("Izveštaj o ocenama gostiju", titleFont, XBrushes.Black,
                new XRect(0, 80, page.Width, 40),
                XStringFormats.Center);

            // Draw the period
            gfx.DrawString("Vremenski period:", boldFont, XBrushes.Black,
                new XPoint(10, 130), XStringFormats.TopLeft);
            gfx.DrawString(period, regularFont, XBrushes.Black,
                new XPoint(150, 130), XStringFormats.TopLeft);

            // Draw a horizontal line
            gfx.DrawLine(new XPen(XColors.Black, 4), new XPoint(10, 150), new XPoint(page.Width - 10, 150));

            // Set initial yOffset for rating details
            int yOffset = 160;

            // Iterate through ratings
            foreach (var rating in ratings)
            {
                if (yOffset + 200 > page.Height) // Check if there is enough space on the current page
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    gfx.DrawImage(background, 0, 0, page.Width, page.Height);
                    yOffset = 20;
                }

                gfx.DrawString($"Ime gosta: {rating.GuestName}", boldFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Naziv smeštaja: {rating.AccommodationName}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Lokacija smeštaja: {rating.AccommodationLocation}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Tip smeštaja: {rating.AccommodationType}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Ime vlasnika smeštaja: {rating.OwnerName}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Period boravka: {rating.StartDate:dd.MM.yyyy} - {rating.EndDate:dd.MM.yyyy}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Ocena za čistoću: {rating.CleanlinessRating}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Ocena za poštovanje pravila: {rating.RulesRespectRating}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString("Komentar:", boldFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString(rating.Comment, regularFont, XBrushes.Black,
                    new XRect(10, yOffset, page.Width - 20, page.Height - yOffset - 20),
                    XStringFormats.TopLeft);
                yOffset += 40;

                // Draw a horizontal line between ratings
                gfx.DrawLine(new XPen(XColors.Black, 2), new XPoint(10, yOffset), new XPoint(page.Width - 10, yOffset));
                yOffset += 20;
            }

            // Save the document
            SavePdfDocument(document);
        }

        private void SavePdfDocument(PdfDocument document)
        {
            // Open a file dialog to specify where to save the PDF file
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save PDF Report",
                FileName = "izvestajOCenamaGostiju.pdf"
            };

            // Show the dialog and check if the user selected a file
            if (saveFileDialog.ShowDialog() == true)
            {
                string filename = saveFileDialog.FileName;

                // Save the PDF document to the specified file
                document.Save(filename);

                // Open the PDF document in the default viewer
                Process.Start(new ProcessStartInfo(filename) { UseShellExecute = true });
            }
        }
    }
}
