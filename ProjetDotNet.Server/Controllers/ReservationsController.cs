using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.DTO.Reservations;
using ProjetDotNet.Server.Hubs;
using ProjetDotNet.Server.Models;
using System.Security.Claims;

namespace ProjetDotNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<SeatsHub> _seatsHub;
        private readonly ILogger<ReservationsController> _logger;

        // Durée de réservation temporaire : 15 minutes
        private const int RESERVATION_TIMEOUT_MINUTES = 15;

        public ReservationsController(
            AppDbContext context,
            IHubContext<SeatsHub> seatsHub,
            ILogger<ReservationsController> logger)
        {
            _context = context;
            _seatsHub = seatsHub;
            _logger = logger;
        }

        // POST: /api/reservations
        // 🆕 Crée une réservation TEMPORAIRE (EnCours) avec expiration
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<ReservationResultDto>> CreateReservation(CreateReservationDto dto)
        {
            // Récupération utilisateur (dev mode : userId = 1 par défaut)
            int userId = 1;
            string userEmail = "demo@boxe.local";

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
                userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? userEmail;
            }

            var ev = await _context.Events.FindAsync(dto.EventId);
            if (ev == null)
            {
                return BadRequest("Gala introuvable.");
            }

            var seats = await _context.Seats
                .Where(s => dto.SeatIds.Contains(s.Id) && s.EventId == dto.EventId)
                .ToListAsync();

            if (seats.Count != dto.SeatIds.Count)
            {
                return BadRequest("Certains sièges n'existent pas pour ce gala.");
            }

            // Vérif : sièges doivent être LIBRES
            if (seats.Any(s => s.Status != SeatStatus.Libre))
            {
                return BadRequest("Un ou plusieurs sièges sont déjà réservés ou en cours de réservation.");
            }

            var totalPrice = seats.Sum(s => s.Price);

            // 🆕 Créer une réservation TEMPORAIRE (EnCours)
            var reservation = new Reservation
            {
                EventId = dto.EventId,
                UserId = userId,
                CustomerName = userEmail,
                CreatedAt = DateTime.Now,  
                ExpiresAt = DateTime.Now.AddMinutes(RESERVATION_TIMEOUT_MINUTES), 
                TotalPrice = totalPrice,
                Status = ReservationStatus.EnCours
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // 🆕 Marquer les sièges comme TEMPORAIREMENT réservés
            foreach (var seat in seats)
            {
                seat.Status = SeatStatus.Temporaire; // 🟡 Temporaire pendant 15 min

                _context.ReservationSeats.Add(new ReservationSeat
                {
                    ReservationId = reservation.Id,
                    SeatId = seat.Id
                });
            }

            await _context.SaveChangesAsync();

            var reservedSeatIds = seats.Select(s => s.Id).ToList();

            // SignalR : notifier que ces sièges sont maintenant temporairement réservés
            await _seatsHub.Clients
                .Group($"event-{dto.EventId}")
                .SendAsync("SeatsUpdated", new SeatsUpdate
                {
                    EventId = dto.EventId,
                    SeatIds = reservedSeatIds
                });

            _logger.LogInformation(
                $"✅ Réservation temporaire #{reservation.Id} créée - Expire à {reservation.ExpiresAt:HH:mm:ss}");

            var result = new ReservationResultDto
            {
                ReservationId = reservation.Id,
                TotalPrice = totalPrice,
                SeatIds = reservedSeatIds,
                ExpiresAt = reservation.ExpiresAt // 🆕 Renvoyer la date d'expiration au frontend
            };

            return Ok(result);
        }

        // GET: /api/reservations/me
        // Liste des réservations de l'utilisateur connecté
        [AllowAnonymous]
        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<ReservationSummaryDto>>> GetMyReservations()
        {
            int userId = 1;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var reservations = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Include(r => r.Payment) // 🆕 Inclure le paiement
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var eventIds = reservations.Select(r => r.EventId).Distinct().ToList();

            var events = await _context.Events
                .Where(e => eventIds.Contains(e.Id))
                .ToListAsync();

            var result = reservations.Select(r =>
            {
                var ev = events.FirstOrDefault(e => e.Id == r.EventId);

                return new ReservationSummaryDto
                {
                    ReservationId = r.Id,
                    EventName = ev?.Name ?? "Gala inconnu",
                    EventDate = ev?.Date ?? DateTime.MinValue,
                    VenueName = ev?.VenueName ?? "",
                    TotalPrice = r.TotalPrice,
                    Status = r.Status.ToString(),
                    ExpiresAt = r.ExpiresAt,
                    Seats = r.Seats
                        .Where(rs => rs.Seat != null)
                        .Select(rs => $"Rangée {rs.Seat!.Row} - Place {rs.Seat!.Number}")
                        .ToList()
                };
            }).ToList();

            return Ok(result);
        }

        // 🆕 DELETE: /api/reservations/{id}/cancel
        // Annuler une réservation (avant paiement uniquement)
        [HttpDelete("{id}/cancel")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var reservation = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
            {
                return NotFound("Réservation introuvable.");
            }

            // On ne peut annuler que les réservations en cours (non payées)
            if (reservation.Status != ReservationStatus.EnCours)
            {
                return BadRequest("Impossible d'annuler une réservation déjà payée ou annulée.");
            }

            // Annuler la réservation
            reservation.Status = ReservationStatus.Annulee;

            // Libérer les sièges
            var seatIds = new List<int>();
            foreach (var rs in reservation.Seats)
            {
                if (rs.Seat != null)
                {
                    rs.Seat.Status = SeatStatus.Libre;
                    seatIds.Add(rs.Seat.Id);
                }
            }

            await _context.SaveChangesAsync();

            // Notifier SignalR
            await _seatsHub.Clients
                .Group($"event-{reservation.EventId}")
                .SendAsync("SeatsReleased", new SeatsUpdate
                {
                    EventId = reservation.EventId,
                    SeatIds = seatIds
                });

            _logger.LogInformation($"🗑️ Réservation #{id} annulée par l'utilisateur");

            return Ok(new { message = "Réservation annulée avec succès." });
        }


        // GET: /api/reservations/{id}
        // Récupérer une réservation spécifique par ID
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationSummaryDto>> GetReservationById(int id)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var reservation = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
            {
                return NotFound("Réservation introuvable.");
            }

            var result = new ReservationSummaryDto
            {
                ReservationId = reservation.Id,
                EventName = reservation.Event?.Name ?? "Événement inconnu",
                EventDate = reservation.Event?.Date ?? DateTime.MinValue,
                VenueName = reservation.Event?.VenueName ?? "",
                TotalPrice = reservation.TotalPrice,
                Status = reservation.Status.ToString(),
                ExpiresAt = reservation.ExpiresAt,
                Seats = reservation.Seats
                    .Where(rs => rs.Seat != null)
                    .Select(rs => $"Rangée {rs.Seat!.Row} - Place {rs.Seat!.Number}")
                    .ToList()
            };

            return Ok(result);
        }
    }
}