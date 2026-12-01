using Microsoft.EntityFrameworkCore;
using TicketApi.Models;

namespace TicketApi
{
    public class TicketDbContext:DbContext
    {
        public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options)
        {
        }
        public DbSet<Ticket> Tickets { get; set; } = null!;
        public DbSet<TicketEventLog> TicketEventLogs { get; set; } = null!;
    }
}
