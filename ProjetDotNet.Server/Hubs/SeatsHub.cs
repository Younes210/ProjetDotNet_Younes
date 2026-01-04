using Microsoft.AspNetCore.SignalR;

namespace ProjetDotNet.Server.Hubs
{
    public class SeatsUpdate
    {
        public int EventId { get; set; }
        public List<int> SeatIds { get; set; } = new();
    }

    public class SeatsHub : Hub
    {
        private readonly ILogger<SeatsHub> _logger;

        public SeatsHub(ILogger<SeatsHub> logger)
        {
            _logger = logger;
        }

        // On met chaque connexion dans un "groupe" par gala
        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var eventIdStr = httpContext?.Request.Query["eventId"];

            if (int.TryParse(eventIdStr, out var eventId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"event-{eventId}");
                _logger.LogInformation($"🔌 Client {Context.ConnectionId} connecté au gala {eventId}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation($"🔌 Client {Context.ConnectionId} déconnecté");
            await base.OnDisconnectedAsync(exception);
        }

        // 🆕 Méthode appelée quand des sièges sont libérés
        // Le frontend peut écouter "SeatsReleased" pour mettre à jour l'affichage
        public async Task NotifySeatsReleased(int eventId, List<int> seatIds)
        {
            await Clients.Group($"event-{eventId}")
                .SendAsync("SeatsReleased", new SeatsUpdate
                {
                    EventId = eventId,
                    SeatIds = seatIds
                });
        }
    }
}