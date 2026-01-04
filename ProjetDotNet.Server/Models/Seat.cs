using System.ComponentModel.DataAnnotations;

namespace ProjetDotNet.Server.Models
{
    public enum SeatStatus
    {
        Libre = 0,
        Temporaire = 1,
        Paye = 2
    }

    public class Seat
    {
        public int Id { get; set; }
        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }
        [Required]
        public int Row { get; set; }
        [Required]
        public int Number { get; set; }
        [Required]
        public SeatStatus Status { get; set; } = SeatStatus.Libre;
        [Required]
        [Range(0, 10000)]
        public decimal Price { get; set; }
        [Required]
        [MaxLength(20)]
        public string Zone { get; set; } = "Standard";

        public ICollection<ReservationSeat> Reservations { get; set; } = new List<ReservationSeat>();
    }

    // 🆕 AJOUTER CETTE CLASSE ICI
    public class SeatWithZoneDto
    {
        public int Id { get; set; }
        public int Row { get; set; }
        public int Number { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string ZoneColor { get; set; } = string.Empty;
    }
}