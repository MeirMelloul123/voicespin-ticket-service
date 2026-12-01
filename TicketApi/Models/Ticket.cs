using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketApi.Models
{
    [Table("Tickets")]
    public class Ticket
    {
        [Key]
        [Required]
        [Column("ticket_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string TicketId { get; set; } = null!;
        [Column("customer_id")]
        [Required]
        public string CustomerId { get; set; } = null!;
        [Column("status")]
        [Required]
        public string Status { get; set; } = null!;
        [Column("subject")]
        public string? Subject { get; set; }
        [Column("created_date")]
        public DateTime CreatedDate { get; set; }
        [Column("updated_date")]
        public DateTime UpdatedDate { get; set; }
        public ICollection<TicketEventLog> EventLogs { get; set; } = new List<TicketEventLog>();

    }
}
