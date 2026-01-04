namespace ProjetDotNet.Server.Models
{
    /// <summary>
    /// Représente un billet électronique généré après paiement
    /// </summary>
    public class Ticket
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;

        // Numéro de billet unique (pour le QR code)
        public string TicketNumber { get; set; } = string.Empty;

        // QR Code en base64
        public string QRCodeBase64 { get; set; } = string.Empty;

        // Date de génération du billet
        public DateTime GeneratedAt { get; set; }

        // Statut du billet
        public TicketStatus Status { get; set; } = TicketStatus.Valide;

        // Date de scan (si utilisé à l'entrée)
        public DateTime? ScannedAt { get; set; }
    }

    public enum TicketStatus
    {
        Valide = 0,      // Billet valide, non utilisé
        Utilise = 1,     // Billet scanné à l'entrée
        Annule = 2       // Billet annulé
    }
}