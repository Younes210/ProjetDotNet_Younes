using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeatsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeatsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/seats/event/{eventId}
        // Liste des sièges d'un événement avec zones et couleurs
        [AllowAnonymous]
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<SeatWithZoneDto>>> GetSeatsByEvent(int eventId)
        {
            var seats = await _context.Seats
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.Row)
                .ThenBy(s => s.Number)
                .ToListAsync();

            // Mapper vers DTO avec couleurs
            var seatsDto = seats.Select(s => new SeatWithZoneDto
            {
                Id = s.Id,
                Row = s.Row,
                Number = s.Number,
                Status = s.Status.ToString(),
                Price = s.Price,
                Zone = s.Zone,
                ZoneColor = GetZoneColor(s.Zone)
            }).ToList();

            return Ok(seatsDto);
        }

        // 🎨 Renvoie la couleur selon la zone
        private string GetZoneColor(string zone)
        {
            return zone switch
            {
                "VIP" => "#e74c3c",      // Rouge
                "Premium" => "#f39c12",   // Orange
                "Standard" => "#27ae60",  // Vert
                _ => "#95a5a6"            // Gris par défaut
            };
        }

        // GET: /api/seats/zones-info/{eventId}
        // 🆕 Informations sur les zones tarifaires
        [AllowAnonymous]
        [HttpGet("zones-info/{eventId}")]
        public async Task<ActionResult> GetZonesInfo(int eventId)
        {
            var zones = await _context.Seats
                .Where(s => s.EventId == eventId)
                .GroupBy(s => s.Zone)
                .Select(g => new
                {
                    Zone = g.Key,
                    Price = g.First().Price,
                    Color = GetZoneColor(g.Key),
                    TotalSeats = g.Count(),
                    AvailableSeats = g.Count(s => s.Status == SeatStatus.Libre),
                    ReservedSeats = g.Count(s => s.Status == SeatStatus.Temporaire),
                    PaidSeats = g.Count(s => s.Status == SeatStatus.Paye)
                })
                .OrderByDescending(z => z.Price)
                .ToListAsync();

            return Ok(zones);
        }
    }
}