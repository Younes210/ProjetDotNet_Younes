namespace ProjetDotNet.Server.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string CustomerName { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        // 🆕 Date d'expiration pour les réservations temporaires (15 minutes par défaut)
        public DateTime? ExpiresAt { get; set; }

        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.EnCours;

        public ICollection<ReservationSeat> Seats { get; set; } = new List<ReservationSeat>();

        // 🆕 Relation vers le paiement
        public Payment? Payment { get; set; }

        // 🆕 Méthode pour vérifier si la réservation a expiré
        public bool IsExpired()
        {
            if (Status != ReservationStatus.EnCours) return false;
            if (!ExpiresAt.HasValue) return false;
            return DateTime.UtcNow > ExpiresAt.Value;
        }
    }


    public class ReservationSeat
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public int SeatId { get; set; }

        public Reservation? Reservation { get; set; }
        public Seat? Seat { get; set; }
    }
}