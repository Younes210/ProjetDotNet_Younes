using Microsoft.AspNetCore.SignalR;
using ProjetDotNet.Server.Data;
using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Hubs
{
    // 🆕 HUB SIGNALR POUR DASHBOARD EN TEMPS RÉEL
    public class DashboardHub : Hub
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DashboardHub> _logger;

        public DashboardHub(AppDbContext context, ILogger<DashboardHub> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Rejoindre le groupe dashboard
        public async Task JoinDashboard()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "dashboard");
            _logger.LogInformation($"📊 Client connecté au dashboard: {Context.ConnectionId}");
        }

        // Quitter le groupe dashboard
        public async Task LeaveDashboard()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "dashboard");
            _logger.LogInformation($"👋 Client déconnecté du dashboard: {Context.ConnectionId}");
        }

        // Rejoindre le groupe d'un événement spécifique
        public async Task JoinEventDashboard(int eventId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"event-dashboard-{eventId}");
            _logger.LogInformation($"📊 Client connecté au dashboard événement {eventId}");
        }

        // Quitter le groupe d'un événement
        public async Task LeaveEventDashboard(int eventId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"event-dashboard-{eventId}");
        }
    }

    // 🆕 EXTENSION POUR ENVOYER DES NOTIFICATIONS AU DASHBOARD
    public static class DashboardHubExtensions
    {
        // Notifier nouvelle réservation
        public static async Task NotifyNewReservation(
            this IHubContext<DashboardHub> hubContext,
            int eventId,
            int reservationId,
            decimal amount)
        {
            await hubContext.Clients.Group("dashboard").SendAsync("NewReservation", new
            {
                EventId = eventId,
                ReservationId = reservationId,
                Amount = amount,
                Timestamp = DateTime.UtcNow
            });

            await hubContext.Clients.Group($"event-dashboard-{eventId}").SendAsync("NewReservation", new
            {
                ReservationId = reservationId,
                Amount = amount,
                Timestamp = DateTime.UtcNow
            });
        }

        // Notifier paiement réussi
        public static async Task NotifyPaymentSuccess(
            this IHubContext<DashboardHub> hubContext,
            int eventId,
            int reservationId,
            decimal revenue)
        {
            await hubContext.Clients.Group("dashboard").SendAsync("PaymentSuccess", new
            {
                EventId = eventId,
                ReservationId = reservationId,
                Revenue = revenue,
                Timestamp = DateTime.UtcNow
            });

            await hubContext.Clients.Group($"event-dashboard-{eventId}").SendAsync("PaymentSuccess", new
            {
                ReservationId = reservationId,
                Revenue = revenue,
                Timestamp = DateTime.UtcNow
            });
        }

        // Notifier réservation annulée
        public static async Task NotifyCancellation(
            this IHubContext<DashboardHub> hubContext,
            int eventId,
            int reservationId)
        {
            await hubContext.Clients.Group("dashboard").SendAsync("ReservationCancelled", new
            {
                EventId = eventId,
                ReservationId = reservationId,
                Timestamp = DateTime.UtcNow
            });

            await hubContext.Clients.Group($"event-dashboard-{eventId}").SendAsync("ReservationCancelled", new
            {
                ReservationId = reservationId,
                Timestamp = DateTime.UtcNow
            });
        }

        // Mettre à jour les stats en temps réel
        public static async Task UpdateStats(
            this IHubContext<DashboardHub> hubContext,
            int eventId,
            object stats)
        {
            await hubContext.Clients.Group($"event-dashboard-{eventId}").SendAsync("StatsUpdated", stats);
        }
    }
}