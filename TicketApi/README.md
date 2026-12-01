# TicketApi

## What Was Completed
- Implemented idempotent event processing in `TicketService` (`ProcessEventAsync`) by checking `EventId` logs so duplicate events do not create duplicate log or ticket records.
- Added an xUnit test project (`TicketApi.Tests`) with a test verifying duplicate `EventId` handling.
- Cleaned up repository layout by placing `.gitignore` at the solution root.

## How to Run
1. Restore dependencies and build the solution from the root folder:
   ```bash
   dotnet restore
   dotnet build