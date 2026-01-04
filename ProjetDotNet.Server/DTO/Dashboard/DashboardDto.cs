using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.DTO.Dashboard
{
    // Statistiques globales pour l'admin
    public class GlobalStatsDto
    {
        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int TotalReservations { get; set; }
        public int PaidReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTickets { get; set; }
        public int ValidatedTickets { get; set; }
        public int TotalUsers { get; set; }
    }

    // Statistiques pour un événement spécifique
    public class EventStatsDto
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = string.Empty;

        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public int ReservedSeats { get; set; }
        public int PaidSeats { get; set; }

        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int PaidReservations { get; set; }
        public int CancelledReservations { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal PotentialRevenue { get; set; }

        public int TicketsGenerated { get; set; }
        public int TicketsValidated { get; set; }

        public List<ReservationDetailDto> RecentReservations { get; set; } = new();
    }

    // Détail d'une réservation pour le dashboard
    public class ReservationDetailDto
    {
        public int ReservationId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public int SeatsCount { get; set; }
        public List<string> Seats { get; set; } = new();
        public string? TicketNumber { get; set; }
    }

    // Données pour les graphiques
    public class ReservationChartDto
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
        public decimal Revenue { get; set; }
    }

    // Résultat de scan de billet
    public class ScanResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? TicketNumber { get; set; }
        public string? EventName { get; set; }
        public string? CustomerName { get; set; }
        public List<string>? Seats { get; set; }
        public DateTime? ScannedAt { get; set; }
    }

    // DTO pour créer/modifier un événement
    public class CreateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public int Rows { get; set; } = 5;
        public int SeatsPerRow { get; set; } = 10;
        public decimal DefaultPrice { get; set; } = 50;
    }

    public class UpdateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string VenueName { get; set; } = string.Empty;
    }

    // AJOUTER À LA FIN DE DTO/Dashboard/DashboardDtos.cs (AVANT LA DERNIÈRE ACCOLADE DU NAMESPACE)

    public class UpdateZonesByRowDto
    {
        public int RowStart { get; set; }
        public int RowEnd { get; set; }
        public string Zone { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}