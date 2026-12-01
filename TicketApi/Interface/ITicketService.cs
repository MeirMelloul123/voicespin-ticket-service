using TicketApi.Dto;
using TicketApi.Models;

namespace TicketApi.Interface
{
    public interface ITicketService
    {
        Task<TicketEventResponse> ProcessEventAsync(TicketEventRequest request);
        Task<Ticket?> GetTicketByIdAsync(string ticketId);
    }
}
