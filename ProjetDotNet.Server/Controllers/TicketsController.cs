using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.Models;
using ProjetDotNet.Server.Services;
using ProjetDotNet.Server.Services.Interfaces;
using System.Security.Claims;

namespace ProjetDotNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IQRCodeService _qrCodeService;
        private readonly ITicketPdfService _pdfService;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(
            AppDbContext context,
            IQRCodeService qrCodeService,
            ITicketPdfService pdfService,
            ILogger<TicketsController> logger)
        {
            _context = context;
            _qrCodeService = qrCodeService;
            _pdfService = pdfService;
            _logger = logger;
        }

        // POST: /api/tickets/generate/{reservationId}
        // 🎫 Générer un billet pour une réservation payée
        [AllowAnonymous]
        [HttpPost("generate/{reservationId}")]
        public async Task<ActionResult<Ticket>> GenerateTicket(int reservationId)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            // Récupérer la réservation avec tous les détails
            var reservation = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Include(r => r.Event)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.Id == reservationId && r.UserId == userId);

            if (reservation == null)
            {
                return NotFound("Réservation introuvable.");
            }

            // Vérifier que la réservation est bien payée
            if (reservation.Status != ReservationStatus.Payee)
            {
                return BadRequest("La réservation n'est pas encore payée.");
            }

            // Vérifier si un billet existe déjà
            var existingTicket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.ReservationId == reservationId);

            if (existingTicket != null)
            {
                return Ok(existingTicket); // Billet déjà généré
            }

            // Générer un numéro de billet unique
            var ticketNumber = GenerateTicketNumber(reservation);

            // Générer le QR code
            var qrCodeBase64 = _qrCodeService.GenerateQRCode(ticketNumber);

            // Créer le billet
            var ticket = new Ticket
            {
                ReservationId = reservationId,
                TicketNumber = ticketNumber,
                QRCodeBase64 = qrCodeBase64,
                GeneratedAt = DateTime.UtcNow,
                Status = TicketStatus.Valide
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"🎫 Billet généré : {ticketNumber} pour réservation #{reservationId}");

            return Ok(ticket);
        }

        // GET: /api/tickets/reservation/{reservationId}
        // 📄 Récupérer le billet d'une réservation
        [AllowAnonymous]
        [HttpGet("reservation/{reservationId}")]
        public async Task<ActionResult<Ticket>> GetTicketByReservation(int reservationId)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var ticket = await _context.Tickets
                .Include(t => t.Reservation)
                .FirstOrDefaultAsync(t =>
                    t.ReservationId == reservationId &&
                    t.Reservation.UserId == userId);

            if (ticket == null)
            {
                return NotFound("Billet introuvable.");
            }

            return Ok(ticket);
        }

        // GET: /api/tickets/download/{reservationId}
        // 📥 Télécharger le billet en PDF
        [AllowAnonymous]
        [HttpGet("download/{reservationId}")]
        public async Task<IActionResult> DownloadTicketPdf(int reservationId)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var ticket = await _context.Tickets
                .Include(t => t.Reservation)
                    .ThenInclude(r => r.Seats)
                        .ThenInclude(rs => rs.Seat)
                .Include(t => t.Reservation.Event)
                .FirstOrDefaultAsync(t =>
                    t.ReservationId == reservationId &&
                    t.Reservation.UserId == userId);

            if (ticket == null)
            {
                return NotFound("Billet introuvable.");
            }

            // Générer le PDF
            var pdfBytes = _pdfService.GenerateTicketPdf(
                ticket,
                ticket.Reservation,
                ticket.Reservation.Event);

            var fileName = $"Billet_{ticket.TicketNumber}.pdf";

            _logger.LogInformation($"📥 Téléchargement du billet PDF : {fileName}");

            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET: /api/tickets/{ticketId}/download-by-id
        // 📥 Télécharger le billet par ID de ticket (sans vérification userId)
        [AllowAnonymous]
        [HttpGet("{ticketId}/download-by-id")]
        public async Task<IActionResult> DownloadTicketByIdOnly(int ticketId)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Reservation)
                    .ThenInclude(r => r.Seats)
                        .ThenInclude(rs => rs.Seat)
                .Include(t => t.Reservation.Event)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                return NotFound("Billet introuvable.");
            }

            var pdfBytes = _pdfService.GenerateTicketPdf(
                ticket,
                ticket.Reservation,
                ticket.Reservation.Event);

            var fileName = $"Billet_{ticket.TicketNumber}.pdf";

            _logger.LogInformation($"📥 Téléchargement du billet PDF : {fileName}");

            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET: /api/tickets/my-tickets
        // 📋 Liste de tous les billets de l'utilisateur
        [AllowAnonymous]
        [HttpGet("my-tickets")]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetMyTickets()
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var tickets = await _context.Tickets
                .Include(t => t.Reservation)
                    .ThenInclude(r => r.Event)
                .Where(t => t.Reservation.UserId == userId)
                .OrderByDescending(t => t.GeneratedAt)
                .ToListAsync();

            return Ok(tickets);
        }

        // POST: /api/tickets/validate/{ticketNumber}
        // ✅ Valider un billet à l'entrée (pour les organisateurs)
        [Authorize(Roles = "Admin,Organisateur")]
        [HttpPost("validate/{ticketNumber}")]
        public async Task<IActionResult> ValidateTicket(string ticketNumber)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Reservation)
                .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);

            if (ticket == null)
            {
                return NotFound("Billet invalide.");
            }

            if (ticket.Status == TicketStatus.Utilise)
            {
                return BadRequest($"Ce billet a déjà été utilisé le {ticket.ScannedAt:dd/MM/yyyy à HH:mm}.");
            }

            if (ticket.Status == TicketStatus.Annule)
            {
                return BadRequest("Ce billet a été annulé.");
            }

            // Marquer le billet comme utilisé
            ticket.Status = TicketStatus.Utilise;
            ticket.ScannedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Billet validé à l'entrée : {ticketNumber}");

            return Ok(new
            {
                message = "Billet validé avec succès !",
                ticket = ticket
            });
        }

        // Générer un numéro de billet unique
        private string GenerateTicketNumber(Reservation reservation)
        {
            var eventId = reservation.EventId.ToString().PadLeft(3, '0');
            var reservationId = reservation.Id.ToString().PadLeft(6, '0');
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);

            return $"TKT-{eventId}-{reservationId}-{timestamp}-{random}";
        }
    }
}