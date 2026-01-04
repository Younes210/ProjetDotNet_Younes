using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.Models;
using ProjetDotNet.Server.Hubs;

namespace ProjetDotNet.Server.Services.Implementations
{
    /// <summary>
    /// Service en arrière-plan qui vérifie toutes les 30 secondes 
    /// s'il y a des réservations temporaires expirées à libérer
    /// </summary>
    public class ReservationCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReservationCleanupService> _logger;

        public ReservationCleanupService(
            IServiceProvider serviceProvider,
            ILogger<ReservationCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 Service de nettoyage des réservations démarré");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupExpiredReservations();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Erreur lors du nettoyage des réservations");
                }

                // Vérifier toutes les 30 secondes
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private async Task CleanupExpiredReservations()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<SeatsHub>>();

            var now = DateTime.UtcNow;

            // Trouver toutes les réservations expirées
            var expiredReservations = await context.Reservations
                .Include(r => r.Seats)
                    .ThenInclude(rs => rs.Seat)
                .Where(r =>
                    r.Status == ReservationStatus.EnCours &&
                    r.ExpiresAt.HasValue &&
                    r.ExpiresAt.Value < now)
                .ToListAsync();

            if (expiredReservations.Any())
            {
                _logger.LogInformation($"🧹 Libération de {expiredReservations.Count} réservation(s) expirée(s)");

                foreach (var reservation in expiredReservations)
                {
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

                    await context.SaveChangesAsync();

                    // 🔔 Notifier via SignalR que les sièges sont à nouveau libres
                    await hubContext.Clients
                        .Group($"event-{reservation.EventId}")
                        .SendAsync("SeatsReleased", new SeatsUpdate
                        {
                            EventId = reservation.EventId,
                            SeatIds = seatIds
                        });

                    _logger.LogInformation(
                        $"✅ Réservation #{reservation.Id} annulée - {seatIds.Count} siège(s) libéré(s)");
                }
            }
        }
    }
}