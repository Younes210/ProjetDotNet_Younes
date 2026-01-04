    using System.ComponentModel.DataAnnotations;

namespace ProjetDotNet.Server.DTO.Reservations
{
    public class CreateReservationDto
    {
        public int EventId { get; set; }
        public List<int> SeatIds { get; set; } = new();
    }

    public class ReservationResultDto
    {
        public int ReservationId { get; set; }
        public decimal TotalPrice { get; set; }
        public List<int> SeatIds { get; set; } = new();

        // 🆕 Date d'expiration de la réservation temporaire
        public DateTime? ExpiresAt { get; set; }
    }

    public class ReservationSummaryDto
    {
        public int ReservationId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public List<string> Seats { get; set; } = new();

        // 🆕 Statut et expiration
        public string Status { get; set; } = string.Empty;
        public DateTime? ExpiresAt { get; set; }
    }
}