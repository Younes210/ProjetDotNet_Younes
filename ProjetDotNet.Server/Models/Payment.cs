namespace ProjetDotNet.Server.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = null!;

        // Référence de paiement unique
        public string PaymentReference { get; set; } = string.Empty;

        // Montant du paiement
        public decimal Amount { get; set; }

        // Statut du paiement
        public PaymentStatus Status { get; set; } = PaymentStatus.EnAttente;

        // Méthode de paiement (Carte, QR Code fictif, etc.)
        public PaymentMethod Method { get; set; }

        // Date de création du paiement
        public DateTime CreatedAt { get; set; }

        // Date de validation du paiement
        public DateTime? PaidAt { get; set; }
    }

    public enum PaymentStatus
    {
        EnAttente = 0,    // En attente de paiement
        Valide = 1,       // Paiement validé
        Echoue = 2,       // Paiement échoué
        Annule = 3        // Paiement annulé
    }

    public enum PaymentMethod
    {
        CarteBancaire = 0,
        QRCode = 1,
        Paypal = 2,
        Virement = 3
    }
}