using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketApi.Models
{
    [Table("TicketEventLogs")]
    public class TicketEventLog
    {
        [Key]
        [Required]
        [Column("event_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string EventId { get; set; } = null!;

        [Column("ticket_id")]
        [Required]
        public string TicketId { get; set; } = null!;
        [Column("type")]
        public string? Type { get; set; }

        [Column("status")]
        [Required]
        public string Status { get; set; } = null!;

        [Column("created_date")]
        public DateTime CreatedDate { get; set; }
        [ForeignKey(nameof(TicketId))]
        public Ticket? Ticket { get; set; } = null!;
    }
}