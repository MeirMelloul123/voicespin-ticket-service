using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TicketApi.Dto;
using TicketApi.Implementation;

namespace TicketApi.Tests
{
    public class TicketServiceTests
    {
        // Helper method to create an in-memory database context for testing
        private static TicketDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

            var context = new TicketDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();
            return context;
        }
        [Fact]
        public async Task ProcessEventAsync_DuplicateEventId_DoesNotCreateDuplicateLog()
        {
            using var context = CreateDbContext();
            var service = new TicketService(context, NullLogger<TicketService>.Instance);

            var request = new TicketEventRequest
            {
                EventId = "evt-1",
                TicketId = "tkt-1",
                CustomerId = "cust-1",
                Type = "TicketCreated",
                Status = "Open",
                Subject = "Initial subject"
            };
            //first call to process the event
            var firstResult = await service.ProcessEventAsync(request);
            //second call to process the same event, should be treated as duplicate
            var secondResult = await service.ProcessEventAsync(request);
            // Assert that the first call was successful and the second call was identified as a duplicate
            Assert.False(firstResult.IsEventIdDuplicate);
            Assert.True(secondResult.IsEventIdDuplicate);
            Assert.Equal(1, await context.TicketEventLogs.CountAsync());
            Assert.Equal(1, await context.Tickets.CountAsync());
        }
    }
}