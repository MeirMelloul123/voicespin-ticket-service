using System.ComponentModel.DataAnnotations;

namespace TicketApi.DTOs
{
    public class TicketEventRequest
    {
        [Required]
        public string EventId { get; set; } = null!;

        [Required]
        public string TicketId { get; set; } = null!;

        [Required]
        public string CustomerId { get; set; } = null!;

        public string Type { get; set; } = null!;

        [Required]
        public string Status { get; set; } = null!;

        public string? Subject { get; set; }

        public DateTime OccurredAt { get; set; }
    }
}