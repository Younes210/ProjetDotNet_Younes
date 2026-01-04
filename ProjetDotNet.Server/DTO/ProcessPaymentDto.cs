using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.DTO.Payments  // ← IMPORTANT : Ajouter .Payments
{
    public class ProcessPaymentDto
    {
        public int ReservationId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? CardNumber { get; set; }
        public string? CardHolder { get; set; }
        public string? ExpiryDate { get; set; }
        public string? Cvv { get; set; }  // ✅ APRÈS
    }

        public class PaymentResultDto
    {
        public int PaymentId { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ReservationId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? TicketNumber { get; set; }
    }
}