using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using Microsoft.Win32;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using BookingApp.DTO;
using BookingApp.Domain.Model;
using System.IO;

namespace BookingApp.Application.UseCases
{
    public class PDFScheduledToursReportGenerator
    {
        public void GenerateAndSavePdf(List<TourReportDTO> tours, string period, string logoPath)
        {
            // Create a new PDF document
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Izveštaj o zakazanim turama";

            // Create an empty page
            PdfPage page = document.AddPage();

            // Get an XGraphics object for drawing
            XGraphics gfx = XGraphics.FromPdfPage(page);

            // Draw the background image
            string backgroundPath = @"C:\Users\Korisnik\Desktop\III_godina\6. semestar\SIMS\project\sims-ra-2024-group-5-team-b\Resources\Images\Guide\background.png";
            XImage background = XImage.FromFile(backgroundPath);
            gfx.DrawImage(background, 0, 0, page.Width, page.Height);

            // Draw the logo image slightly lower
            if (File.Exists(logoPath))
            {
                XImage logo = XImage.FromFile(logoPath);
                gfx.DrawImage(logo, 10, page.Height * 0.15 - 35, 70, 70);
            }

            // Create fonts
            XFont titleFont = new XFont("Times New Roman", 20, XFontStyleEx.Bold);
            XFont regularFont = new XFont("Times New Roman", 12, XFontStyleEx.Regular);
            XFont boldFont = new XFont("Times New Roman", 12, XFontStyleEx.Bold);

            // Draw the title text centered, below the header area
            gfx.DrawString("Izveštaj o zakazanim turama", titleFont, XBrushes.Black,
                new XRect(0, page.Height * 0.15, page.Width, 40),
                XStringFormats.Center);

            // Draw the period, below the header area
            gfx.DrawString("Vremenski period:", boldFont, XBrushes.Black,
                new XPoint(10, page.Height * 0.15 + 50), XStringFormats.TopLeft);
            gfx.DrawString(period, regularFont, XBrushes.Black,
                new XPoint(150, page.Height * 0.15 + 50), XStringFormats.TopLeft);

            // Draw a horizontal line
            gfx.DrawLine(new XPen(XColors.Black, 4), new XPoint(10, page.Height * 0.15 + 70), new XPoint(page.Width - 10, page.Height * 0.15 + 70));

            // Set initial yOffset for tour details, below the header area
            int yOffset = (int)(page.Height * 0.15 + 80);

            // Iterate through tours
            foreach (var tour in tours)
            {
                if (yOffset + 200 > page.Height * 0.85) // Check if there is enough space on the current page
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    yOffset = (int)(page.Height * 0.15 + 20);

                    gfx.DrawImage(background, 0, 0, page.Width, page.Height);
                }

                gfx.DrawString($"Naziv ture: {tour.Name}", boldFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Opis ture: {tour.Description}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Lokacija: {tour.Location}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Jezik: {tour.Language}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Maksimalni kapacitet: {tour.MaximumCapacity}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString($"Trajanje u satima: {tour.DurationHours}", regularFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                gfx.DrawString("Checkpointi:", boldFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                foreach (var checkpoint in tour.Checkpoints)
                {
                    gfx.DrawString($" - {checkpoint.Name}", regularFont, XBrushes.Black,
                        new XPoint(30, yOffset), XStringFormats.TopLeft);
                    yOffset += 20;
                }

                gfx.DrawString("Gosti:", boldFont, XBrushes.Black,
                    new XPoint(10, yOffset), XStringFormats.TopLeft);
                yOffset += 20;

                foreach (var guest in tour.Guests)
                {
                    gfx.DrawString($" - {guest.Name}, {guest.Age} godina", regularFont, XBrushes.Black,
                        new XPoint(30, yOffset), XStringFormats.TopLeft);
                    yOffset += 20;
                }

                yOffset += 20; // Add some space before the next tour

                // Draw a horizontal line between tours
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
                FileName = "izvestajZakazaneTure.pdf"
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
