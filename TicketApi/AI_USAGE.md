# AI Usage

## Significant Prompt
Asked the AI to help implement idempotent event processing in `TicketService` using `EventId` checks and add an xUnit test with SQLite in-memory so duplicate events do not create duplicate log entries.

## Change / Correction Made
Kept the repository and test setup focused and verified directly rather than accepting every suggestion blindly—for example, moving `.gitignore` to the solution root to properly ignore build artifacts (`bin`, `obj`) across the solution and keeping the test flow straightforward.

## Verification & Production Improvements
Verified the behavior by running the test in Visual Studio (`Test Explorer`) and confirming it passed with duplicate `EventId` calls not creating extra logs. Before production, I would add tests for edge cases (missing/invalid `EventId`, concurrent duplicates, error handling), enforce database uniqueness constraints, and improve logging/monitoring.