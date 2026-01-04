using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.DTO.Dashboard;
using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Organisateur")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(AppDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /api/dashboard/global-stats
        // 📊 Statistiques globales (Admin uniquement)
        [Authorize(Roles = "Admin")]
        [HttpGet("global-stats")]
        public async Task<ActionResult<GlobalStatsDto>> GetGlobalStats()
        {
            var totalEvents = await _context.Events.CountAsync();
            var activeEvents = await _context.Events.CountAsync(e => e.Date > DateTime.Now);

            var totalReservations = await _context.Reservations.CountAsync();
            var paidReservations = await _context.Reservations
                .CountAsync(r => r.Status == ReservationStatus.Payee);

            var totalRevenue = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Valide)
                .SumAsync(p => p.Amount);

            var totalTickets = await _context.Tickets.CountAsync();
            var validatedTickets = await _context.Tickets
                .CountAsync(t => t.Status == TicketStatus.Utilise);

            var totalUsers = await _context.Users.CountAsync();

            var stats = new GlobalStatsDto
            {
                TotalEvents = totalEvents,
                ActiveEvents = activeEvents,
                TotalReservations = totalReservations,
                PaidReservations = paidReservations,
                TotalRevenue = totalRevenue,
                TotalTickets = totalTickets,
                ValidatedTickets = validatedTickets,
                TotalUsers = totalUsers
            };

            return Ok(stats);
        }

        // GET: /api/dashboard/event-stats/{eventId}
        // 📈 Statistiques détaillées pour un événement
        [HttpGet("event-stats/{eventId}")]
        public async Task<ActionResult<EventStatsDto>> GetEventStats(int eventId)
        {
            var eventData = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (eventData == null)
            {
                return NotFound("Événement introuvable.");
            }

            // Statistiques des sièges
            var totalSeats = await _context.Seats.CountAsync(s => s.EventId == eventId);
            var availableSeats = await _context.Seats
                .CountAsync(s => s.EventId == eventId && s.Status == SeatStatus.Libre);
            var reservedSeats = await _context.Seats
                .CountAsync(s => s.EventId == eventId && s.Status == SeatStatus.Temporaire);
            var paidSeats = await _context.Seats
                .CountAsync(s => s.EventId == eventId && s.Status == SeatStatus.Paye);

            // Statistiques des réservations
            var totalReservations = await _context.Reservations
                .CountAsync(r => r.EventId == eventId);
            var pendingReservations = await _context.Reservations
                .CountAsync(r => r.EventId == eventId && r.Status == ReservationStatus.EnCours);
            var paidReservations = await _context.Reservations
                .CountAsync(r => r.EventId == eventId && r.Status == ReservationStatus.Payee);
            var cancelledReservations = await _context.Reservations
                .CountAsync(r => r.EventId == eventId && r.Status == ReservationStatus.Annulee);

            // Revenus
            var totalRevenue = await _context.Reservations
                .Where(r => r.EventId == eventId && r.Status == ReservationStatus.Payee)
                .SumAsync(r => r.TotalPrice);

            var potentialRevenue = await _context.Seats
                .Where(s => s.EventId == eventId)
                .SumAsync(s => s.Price);

            // Billets
            var ticketsGenerated = await _context.Tickets
                .Include(t => t.Reservation)
                .CountAsync(t => t.Reservation.EventId == eventId);

            var ticketsValidated = await _context.Tickets
                .Include(t => t.Reservation)
                .CountAsync(t => t.Reservation.EventId == eventId && t.Status == TicketStatus.Utilise);

            // Réservations récentes
            var recentReservations = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Include(r => r.Payment)
                .Where(r => r.EventId == eventId)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .Select(r => new ReservationDetailDto
                {
                    ReservationId = r.Id,
                    CustomerName = r.CustomerName,
                    CreatedAt = r.CreatedAt,
                    Status = r.Status.ToString(),
                    TotalPrice = r.TotalPrice,
                    SeatsCount = r.Seats.Count,
                    Seats = r.Seats
                        .Where(rs => rs.Seat != null)
                        .Select(rs => $"R{rs.Seat!.Row}-P{rs.Seat!.Number}")
                        .ToList(),
                    TicketNumber = _context.Tickets
                        .Where(t => t.ReservationId == r.Id)
                        .Select(t => t.TicketNumber)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var stats = new EventStatsDto
            {
                EventId = eventId,
                EventName = eventData.Name,
                EventDate = eventData.Date,
                VenueName = eventData.VenueName,
                TotalSeats = totalSeats,
                AvailableSeats = availableSeats,
                ReservedSeats = reservedSeats,
                PaidSeats = paidSeats,
                TotalReservations = totalReservations,
                PendingReservations = pendingReservations,
                PaidReservations = paidReservations,
                CancelledReservations = cancelledReservations,
                TotalRevenue = totalRevenue,
                PotentialRevenue = potentialRevenue,
                TicketsGenerated = ticketsGenerated,
                TicketsValidated = ticketsValidated,
                RecentReservations = recentReservations
            };

            return Ok(stats);
        }

        // GET: /api/dashboard/reservations-chart/{eventId}
        // 📊 Données pour graphique des réservations
        [HttpGet("reservations-chart/{eventId}")]
        public async Task<ActionResult<List<ReservationChartDto>>> GetReservationsChart(int eventId, [FromQuery] int days = 7)
        {
            var startDate = DateTime.Now.AddDays(-days);

            var data = await _context.Reservations
                .Where(r => r.EventId == eventId && r.CreatedAt >= startDate)
                .GroupBy(r => r.CreatedAt.Date)
                .Select(g => new ReservationChartDto
                {
                    Date = g.Key,
                    Count = g.Count(),
                    Revenue = g.Where(r => r.Status == ReservationStatus.Payee).Sum(r => r.TotalPrice)
                })
                .OrderBy(d => d.Date)
                .ToListAsync();

            return Ok(data);
        }

        // GET: /api/dashboard/all-reservations/{eventId}
        // 📋 Liste complète des réservations d'un événement
        [HttpGet("all-reservations/{eventId}")]
        public async Task<ActionResult<List<ReservationDetailDto>>> GetAllReservations(int eventId)
        {
            var reservations = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Where(r => r.EventId == eventId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReservationDetailDto
                {
                    ReservationId = r.Id,
                    CustomerName = r.CustomerName,
                    CreatedAt = r.CreatedAt,
                    Status = r.Status.ToString(),
                    TotalPrice = r.TotalPrice,
                    SeatsCount = r.Seats.Count,
                    Seats = r.Seats
                        .Where(rs => rs.Seat != null)
                        .Select(rs => $"Rangée {rs.Seat!.Row} - Place {rs.Seat!.Number}")
                        .ToList(),
                    TicketNumber = _context.Tickets
                        .Where(t => t.ReservationId == r.Id)
                        .Select(t => t.TicketNumber)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(reservations);
        }
    }
}