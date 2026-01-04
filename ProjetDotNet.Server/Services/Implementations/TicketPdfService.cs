using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using iText.IO.Image;
using ProjetDotNet.Server.Models;
using ProjetDotNet.Server.Services.Interfaces;

namespace ProjetDotNet.Server.Services.Implementations
{
    public class TicketPdfService : ITicketPdfService
    {
        private readonly IQRCodeService _qrCodeService;

        public TicketPdfService(IQRCodeService qrCodeService)
        {
            _qrCodeService = qrCodeService;
        }

        public byte[] GenerateTicketPdf(Ticket ticket, Reservation reservation, Event eventData)
        {
            using var memoryStream = new MemoryStream();
            using var writer = new PdfWriter(memoryStream);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf);

            // Polices
            var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Configuration des marges
            document.SetMargins(40, 40, 40, 40);

            // ===================================
            // HEADER - Titre du billet
            // ===================================
            var title = new Paragraph("BILLET ELECTRONIQUE")
                .SetFont(boldFont)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(24)
                .SetFontColor(ColorConstants.RED)
                .SetMarginBottom(10);
            document.Add(title);

            var subtitle = new Paragraph(eventData.Name)
                .SetFont(boldFont)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18)
                .SetMarginBottom(20);
            document.Add(subtitle);

            // Ligne de séparation
            document.Add(new Paragraph("=======================================")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontColor(ColorConstants.GRAY));

            // ===================================
            // INFORMATIONS ÉVÉNEMENT
            // ===================================
            document.Add(new Paragraph("INFORMATIONS EVENEMENT")
                .SetFont(boldFont)
                .SetFontSize(14)
                .SetMarginTop(20)
                .SetMarginBottom(10));

            AddInfoLine(document, normalFont, boldFont, "Date", eventData.Date.ToString("dddd dd MMMM yyyy - HH:mm"));
            AddInfoLine(document, normalFont, boldFont, "Lieu", eventData.VenueName);
            AddInfoLine(document, normalFont, boldFont, "Description", eventData.Description);

            // ===================================
            // INFORMATIONS RÉSERVATION
            // ===================================
            document.Add(new Paragraph("INFORMATIONS RESERVATION")
                .SetFont(boldFont)
                .SetFontSize(14)
                .SetMarginTop(20)
                .SetMarginBottom(10));

            AddInfoLine(document, normalFont, boldFont, "Numero de billet", ticket.TicketNumber);
            AddInfoLine(document, normalFont, boldFont, "Titulaire", reservation.CustomerName);
            AddInfoLine(document, normalFont, boldFont, "Montant paye", $"{reservation.TotalPrice:F2} EUR");

            // Places réservées
            var seatsText = string.Join(", ",
                reservation.Seats.Select(rs => $"Rangee {rs.Seat?.Row} - Place {rs.Seat?.Number}"));
            AddInfoLine(document, normalFont, boldFont, "Places", seatsText);

            // ===================================
            // QR CODE
            // ===================================
            document.Add(new Paragraph("PRESENTER CE QR CODE A L'ENTREE")
                .SetFont(boldFont)
                .SetFontSize(14)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginTop(30)
                .SetMarginBottom(15));

            // Générer le QR code
            var qrCodeBytes = _qrCodeService.GenerateQRCodeBytes(ticket.TicketNumber);
            var qrImage = new Image(ImageDataFactory.Create(qrCodeBytes))
                .SetWidth(200)
                .SetHeight(200)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER);
            document.Add(qrImage);

            // Numéro de billet sous le QR code
            document.Add(new Paragraph(ticket.TicketNumber)
                .SetFont(normalFont)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(10)
                .SetFontColor(ColorConstants.GRAY)
                .SetMarginTop(10));

            // ===================================
            // FOOTER - Mentions légales
            // ===================================
            document.Add(new Paragraph("---------------------------------------")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontColor(ColorConstants.GRAY)
                .SetMarginTop(30));

            document.Add(new Paragraph("Ce billet est personnel et non remboursable.")
                .SetFont(normalFont)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(9)
                .SetFontColor(ColorConstants.GRAY)
                .SetMarginTop(10));

            document.Add(new Paragraph($"Genere le {ticket.GeneratedAt:dd/MM/yyyy a HH:mm}")
                .SetFont(normalFont)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(8)
                .SetFontColor(ColorConstants.GRAY)
                .SetMarginTop(5));

            document.Close();
            return memoryStream.ToArray();
        }

        private void AddInfoLine(Document document, PdfFont normalFont, PdfFont boldFont, string label, string value)
        {
            var paragraph = new Paragraph()
                .SetMarginBottom(5);

            var labelText = new Text(label + ": ")
                .SetFont(boldFont)
                .SetFontSize(11);

            var valueText = new Text(value)
                .SetFont(normalFont)
                .SetFontSize(11);

            paragraph.Add(labelText);
            paragraph.Add(valueText);

            document.Add(paragraph);
        }
    }
}