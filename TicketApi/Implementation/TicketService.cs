using Microsoft.EntityFrameworkCore;
using TicketApi.Dto;
using TicketApi.Interface;
using TicketApi.Models;

namespace TicketApi.Implementation
{
    public class TicketService : ITicketService
    {
        private readonly TicketDbContext _dbContext;
        private readonly ILogger<TicketService> _logger;

        public TicketService(TicketDbContext dbContext, ILogger<TicketService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Ticket?> GetTicketByIdAsync(string ticketId)
        {
            return await _dbContext.Tickets
                .FirstOrDefaultAsync(t => t.TicketId == ticketId);
        }

        public async Task<TicketEventResponse> ProcessEventAsync(TicketEventRequest request)
        {
            var duplicateResponse = await GetExistingDuplicateResponseAsync(request);
            if (duplicateResponse != null)
            {
                return duplicateResponse;
            }

            var utcNow = DateTime.UtcNow;
            var ticket = await UpsertTicketAsync(request, utcNow);
            AddEventLog(request, utcNow);

            try
            {
                await _dbContext.SaveChangesAsync();

                return new TicketEventResponse
                {
                    EventId = request.EventId,
                    IsEventIdDuplicate = false,
                    Ticket = ticket
                };
            }
            catch (DbUpdateException ex)
            {
                _dbContext.ChangeTracker.Clear();

                var duplicateAfterConflict = await GetExistingDuplicateResponseAsync(request);
                if (duplicateAfterConflict != null)
                {
                    return duplicateAfterConflict;
                }

                _logger.LogError(
                    ex,
                    "An error occurred while saving changes for event {EventId} and ticket {TicketId}",
                    request.EventId,
                    request.TicketId);

                throw;
            }
        }

        private async Task<TicketEventResponse?> GetExistingDuplicateResponseAsync(TicketEventRequest request)
        {
            var ticketEventLogExists = await _dbContext.TicketEventLogs
                .AnyAsync(e => e.EventId == request.EventId);

            if (!ticketEventLogExists)
            {
                return null;
            }

            var existingTicket = await _dbContext.Tickets
                .FirstOrDefaultAsync(t => t.TicketId == request.TicketId);

            if (existingTicket == null)
            {
                return null;
            }

            _logger.LogInformation(
                "Duplicate event {EventId} ignored for ticket {TicketId}",
                request.EventId,
                request.TicketId);

            return new TicketEventResponse
            {
                EventId = request.EventId,
                IsEventIdDuplicate = true,
                Ticket = existingTicket
            };
        }

        private async Task<Ticket> UpsertTicketAsync(TicketEventRequest request, DateTime utcNow)
        {
            var ticket = await _dbContext.Tickets
                .FirstOrDefaultAsync(t => t.TicketId == request.TicketId);

            if (ticket == null)
            {
                ticket = new Ticket
                {
                    TicketId = request.TicketId,
                    CustomerId = request.CustomerId,
                    Status = request.Status,
                    Subject = request.Subject,
                    CreatedDate = utcNow,
                    UpdatedDate = utcNow
                };

                _dbContext.Tickets.Add(ticket);
                return ticket;
            }

            ticket.Status = request.Status;

            if (!string.IsNullOrWhiteSpace(request.Subject))
            {
                ticket.Subject = request.Subject;
            }

            ticket.UpdatedDate = request.OccurredAt != default ? request.OccurredAt : utcNow;
            return ticket;
        }

        private void AddEventLog(TicketEventRequest request, DateTime utcNow)
        {
            var eventLog = new TicketEventLog
            {
                EventId = request.EventId,
                TicketId = request.TicketId,
                Type = request.Type,
                Status = request.Status,
                CreatedDate = request.OccurredAt != default ? request.OccurredAt : utcNow
            };

            _dbContext.TicketEventLogs.Add(eventLog);
        }
    }
}