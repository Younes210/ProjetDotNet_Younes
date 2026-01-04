using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Services.Interfaces
{
    public interface ITicketPdfService
    {
        byte[] GenerateTicketPdf(Ticket ticket, Reservation reservation, Event eventData);
    }
}