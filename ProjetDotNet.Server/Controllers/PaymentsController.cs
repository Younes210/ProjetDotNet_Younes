using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.DTO.Payments;
using ProjetDotNet.Server.Hubs;
using ProjetDotNet.Server.Models;
using ProjetDotNet.Server.Services.Interfaces;
using System.Security.Claims;

namespace ProjetDotNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<SeatsHub> _seatsHub;
        private readonly IQRCodeService _qrCodeService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            AppDbContext context,
            IHubContext<SeatsHub> seatsHub,
            IQRCodeService qrCodeService,
            ILogger<PaymentsController> logger)
        {
            _context = context;
            _seatsHub = seatsHub;
            _qrCodeService = qrCodeService;
            _logger = logger;
        }

        // POST: /api/payments/process
        // 💳 Traiter un paiement fictif pour une réservation
        [AllowAnonymous]
        [HttpPost("process")]
        public async Task<ActionResult<PaymentResultDto>> ProcessPayment(ProcessPaymentDto dto)
        {
            // Récupération utilisateur
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            // Récupérer la réservation avec les sièges
            var reservation = await _context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.Id == dto.ReservationId && r.UserId == userId);

            if (reservation == null)
            {
                return NotFound("Réservation introuvable.");
            }

            // Vérifier que la réservation est encore valide
            if (reservation.Status != ReservationStatus.EnCours)
            {
                return BadRequest("Cette réservation n'est plus valide.");
            }

            // Vérifier si la réservation a expiré
            if (reservation.IsExpired())
            {
                return BadRequest("Cette réservation a expiré. Veuillez recommencer.");
            }

            // 🎭 SIMULATION DE PAIEMENT
            bool paymentSuccess = SimulatePayment(dto);

            if (!paymentSuccess)
            {
                _logger.LogWarning($"❌ Paiement échoué pour réservation #{reservation.Id}");
                return BadRequest("Le paiement a échoué. Veuillez réessayer.");
            }

            // ✅ Paiement réussi !

            // Créer l'enregistrement de paiement
            var payment = new Payment
            {
                ReservationId = reservation.Id,
                PaymentReference = GeneratePaymentReference(),
                Amount = reservation.TotalPrice,
                Status = PaymentStatus.Valide,
                Method = dto.PaymentMethod,
                CreatedAt = DateTime.UtcNow,
                PaidAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);

            // 🔴 IMPORTANT : Mettre à jour le statut de la réservation
            reservation.Status = ReservationStatus.Payee;
            reservation.ExpiresAt = null; // Plus d'expiration une fois payé

            // Marquer les sièges comme PAYÉS (définitivement réservés)
            var seatIds = new List<int>();
            foreach (var rs in reservation.Seats)
            {
                if (rs.Seat != null)
                {
                    rs.Seat.Status = SeatStatus.Paye;
                    seatIds.Add(rs.Seat.Id);
                }
            }

            // 🆕 GÉNÉRER LE BILLET AUTOMATIQUEMENT
            var ticketNumber = GenerateTicketNumber(reservation);
            var qrCodeBase64 = _qrCodeService.GenerateQRCode(ticketNumber);

            var ticket = new Ticket
            {
                ReservationId = reservation.Id,
                TicketNumber = ticketNumber,
                QRCodeBase64 = qrCodeBase64,
                GeneratedAt = DateTime.UtcNow,
                Status = TicketStatus.Valide
            };

            _context.Tickets.Add(ticket);

            // 🔴 TRÈS IMPORTANT : Sauvegarder TOUTES les modifications
            await _context.SaveChangesAsync();

            // 🔔 Notifier via SignalR que les sièges sont maintenant payés
            await _seatsHub.Clients
                .Group($"event-{reservation.EventId}")
                .SendAsync("SeatsUpdated", new
                {
                    EventId = reservation.EventId,
                    SeatIds = seatIds
                });

            _logger.LogInformation(
                $"💰 Paiement validé - Réservation #{reservation.Id} - Référence: {payment.PaymentReference}");
            _logger.LogInformation(
                $"🎫 Billet généré : {ticketNumber}");
            _logger.LogInformation(
                $"✅ Statut réservation mis à jour : {reservation.Status}");

            var result = new PaymentResultDto
            {
                PaymentId = payment.Id,
                PaymentReference = payment.PaymentReference,
                Amount = payment.Amount,
                Status = payment.Status.ToString(),
                ReservationId = reservation.Id,
                TicketNumber = ticketNumber,
                Message = "Paiement validé avec succès ! Votre billet a été généré."
            };

            return Ok(result);
        }

        // GET: /api/payments/reservation/{reservationId}
        [AllowAnonymous]
        [HttpGet("reservation/{reservationId}")]
        public async Task<ActionResult<Payment>> GetPaymentByReservation(int reservationId)
        {
            int userId = 1;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
            {
                userId = int.Parse(userIdClaim);
            }

            var payment = await _context.Payments
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(p =>
                    p.ReservationId == reservationId &&
                    p.Reservation.UserId == userId);

            if (payment == null)
            {
                return NotFound("Paiement introuvable.");
            }

            return Ok(payment);
        }

        // 🎭 SIMULATION DE PAIEMENT
        private bool SimulatePayment(ProcessPaymentDto dto)
        {
            // Carte avec "0000" = échec
            if (dto.PaymentMethod == PaymentMethod.CarteBancaire)
            {
                if (dto.CardNumber != null && dto.CardNumber.Contains("0000"))
                {
                    return false;
                }
            }

            // Délai de 1 seconde pour simuler le traitement
            Thread.Sleep(1000);
            return true;
        }

        private string GeneratePaymentReference()
        {
            return $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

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