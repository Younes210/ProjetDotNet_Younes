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
    [Authorize(Roles = "Admin")]
    public class EventsManagementController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EventsManagementController> _logger;

        public EventsManagementController(AppDbContext context, ILogger<EventsManagementController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // POST: /api/eventsmanagement
        // ➕ Créer un nouvel événement avec ses sièges
        // REMPLACER LA MÉTHODE CreateEvent DANS EventsManagementController.cs

        [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent(CreateEventDto dto)
        {
            // Créer l'événement
            var newEvent = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                Date = dto.Date,
                VenueName = dto.VenueName
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            // 🆕 CRÉER LES SIÈGES AVEC ZONES AUTOMATIQUES
            var seats = new List<Seat>();

            for (int row = 1; row <= dto.Rows; row++)
            {
                // 🎨 DÉTERMINER LA ZONE ET LE PRIX SELON LA RANGÉE
                string zone;
                decimal price;

                if (row <= 2)
                {
                    zone = "VIP";
                    price = 150.00m; // VIP = 150€
                }
                else if (row <= 4)
                {
                    zone = "Premium";
                    price = 100.00m; // Premium = 100€
                }
                else
                {
                    zone = "Standard";
                    price = 50.00m; // Standard = 50€
                }

                // Créer les sièges de cette rangée
                for (int number = 1; number <= dto.SeatsPerRow; number++)
                {
                    seats.Add(new Seat
                    {
                        EventId = newEvent.Id,
                        Row = row,
                        Number = number,
                        Status = SeatStatus.Libre,
                        Price = price,
                        Zone = zone
                    });
                }
            }

            _context.Seats.AddRange(seats);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Événement créé : {newEvent.Name} avec {seats.Count} sièges");
            _logger.LogInformation($"   - VIP: {seats.Count(s => s.Zone == "VIP")} sièges à 150€");
            _logger.LogInformation($"   - Premium: {seats.Count(s => s.Zone == "Premium")} sièges à 100€");
            _logger.LogInformation($"   - Standard: {seats.Count(s => s.Zone == "Standard")} sièges à 50€");

            return CreatedAtAction(nameof(GetEventById), new { id = newEvent.Id }, newEvent);
        }

        // GET: /api/eventsmanagement/{id}
        // 📄 Récupérer un événement par ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEventById(int id)
        {
            var eventData = await _context.Events.FindAsync(id);

            if (eventData == null)
            {
                return NotFound("Événement introuvable.");
            }

            return Ok(eventData);
        }

        // PUT: /api/eventsmanagement/{id}
        // ✏️ Modifier un événement
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto dto)
        {
            var eventData = await _context.Events.FindAsync(id);

            if (eventData == null)
            {
                return NotFound("Événement introuvable.");
            }

            // Ne permettre la modification que si l'événement n'a pas encore eu lieu
            // et qu'il n'y a pas de réservations payées
            var hasPaidReservations = await _context.Reservations
                .AnyAsync(r => r.EventId == id && r.Status == ReservationStatus.Payee);

            if (hasPaidReservations)
            {
                return BadRequest("Impossible de modifier un événement avec des réservations payées.");
            }

            eventData.Name = dto.Name;
            eventData.Description = dto.Description;
            eventData.Date = dto.Date;
            eventData.VenueName = dto.VenueName;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"✏️ Événement modifié : {eventData.Name}");

            return Ok(eventData);
        }

        // DELETE: /api/eventsmanagement/{id}
        // 🗑️ Supprimer un événement
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var eventData = await _context.Events.FindAsync(id);

            if (eventData == null)
            {
                return NotFound("Événement introuvable.");
            }

            // Ne permettre la suppression que si aucune réservation payée
            var hasPaidReservations = await _context.Reservations
                .AnyAsync(r => r.EventId == id && r.Status == ReservationStatus.Payee);

            if (hasPaidReservations)
            {
                return BadRequest("Impossible de supprimer un événement avec des réservations payées.");
            }

            // Supprimer d'abord les sièges
            var seats = await _context.Seats.Where(s => s.EventId == id).ToListAsync();
            _context.Seats.RemoveRange(seats);

            // Supprimer les réservations non payées
            var reservations = await _context.Reservations
                .Include(r => r.Seats)
                .Where(r => r.EventId == id)
                .ToListAsync();

            foreach (var reservation in reservations)
            {
                _context.ReservationSeats.RemoveRange(reservation.Seats);
            }

            _context.Reservations.RemoveRange(reservations);

            // Supprimer l'événement
            _context.Events.Remove(eventData);

            await _context.SaveChangesAsync();

            _logger.LogInformation($"🗑️ Événement supprimé : {eventData.Name}");

            return Ok(new { message = "Événement supprimé avec succès." });
        }

        // GET: /api/eventsmanagement/all-with-stats
        // 📊 Liste de tous les événements avec statistiques
        [HttpGet("all-with-stats")]
        public async Task<ActionResult> GetAllEventsWithStats()
        {
            var events = await _context.Events
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            var result = new List<object>();

            foreach (var ev in events)
            {
                var totalSeats = await _context.Seats.CountAsync(s => s.EventId == ev.Id);
                var soldSeats = await _context.Seats.CountAsync(s => s.EventId == ev.Id && s.Status == SeatStatus.Paye);
                var revenue = await _context.Reservations
                    .Where(r => r.EventId == ev.Id && r.Status == ReservationStatus.Payee)
                    .SumAsync(r => r.TotalPrice);

                result.Add(new
                {
                    ev.Id,
                    ev.Name,
                    ev.Description,
                    ev.Date,
                    ev.VenueName,
                    TotalSeats = totalSeats,
                    SoldSeats = soldSeats,
                    AvailableSeats = totalSeats - soldSeats,
                    Revenue = revenue,
                    OccupancyRate = totalSeats > 0 ? (double)soldSeats / totalSeats * 100 : 0
                });
            }

            return Ok(result);
        }


        // AJOUTER À LA FIN DE EventsManagementController.cs (AVANT LA DERNIÈRE ACCOLADE)

        // PUT: /api/eventsmanagement/{eventId}/update-zones
        // ✏️ Modifier les zones et prix d'un événement
        [HttpPut("{eventId}/update-zones")]
        public async Task<IActionResult> UpdateSeatsZones(int eventId, UpdateZonesByRowDto dto)
        {
            var eventData = await _context.Events.FindAsync(eventId);
            if (eventData == null)
            {
                return NotFound("Événement introuvable.");
            }

            // Ne permettre la modification que si pas de réservations payées
            var hasPaidReservations = await _context.Reservations
                .AnyAsync(r => r.EventId == eventId && r.Status == ReservationStatus.Payee);

            if (hasPaidReservations)
            {
                return BadRequest("Impossible de modifier les zones d'un événement avec des réservations payées.");
            }

            // Mettre à jour les sièges de la plage de rangées
            var seatsToUpdate = await _context.Seats
                .Where(s => s.EventId == eventId && s.Row >= dto.RowStart && s.Row <= dto.RowEnd)
                .ToListAsync();

            foreach (var seat in seatsToUpdate)
            {
                seat.Zone = dto.Zone;
                seat.Price = dto.Price;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                $"✏️ Zones mises à jour pour événement {eventId} : Rangées {dto.RowStart}-{dto.RowEnd} → {dto.Zone} ({dto.Price}€)");

            return Ok(new
            {
                message = $"{seatsToUpdate.Count} sièges mis à jour",
                updatedSeats = seatsToUpdate.Count
            });
        }

        // GET: /api/eventsmanagement/{eventId}/zones-summary
        // 📊 Résumé des zones d'un événement
        [HttpGet("{eventId}/zones-summary")]
        public async Task<ActionResult> GetZonesSummary(int eventId)
        {
            var zones = await _context.Seats
                .Where(s => s.EventId == eventId)
                .GroupBy(s => new { s.Zone, s.Price })
                .Select(g => new
                {
                    Zone = g.Key.Zone,
                    Price = g.Key.Price,
                    Rows = g.Select(s => s.Row).Distinct().OrderBy(r => r).ToList(),
                    TotalSeats = g.Count()
                })
                .OrderByDescending(z => z.Price)
                .ToListAsync();

            return Ok(zones);
        }
    }
}