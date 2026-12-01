using TicketApi.Models;

namespace TicketApi.Dto
{
    public class TicketEventResponse
    {
        public string EventId { get; set; } = string.Empty;
        public bool IsEventIdDuplicate { get; set; }
        public Ticket Ticket { get; set; } = null!;
    }
}
