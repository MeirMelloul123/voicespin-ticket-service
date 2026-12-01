# Answers

1. **Architecture and Reliability**
When the API receives an event from the CRM, it saves it to a work queue table (`EventJobQueue`) with status `Pending` and returns an acknowledgment, and then publishes them to a queue in RabbitMQ.
A scheduled background job (Job) pulls `Pending` records and passes them to a Producer that publishes them to a queue in RabbitMQ.
If publishing fails, the status remains `Pending` for a retry, thus preventing data loss between saving and publishing.
The Consumer (Worker) consumes the message from the queue, checks if `EventId` already exists to prevent duplicates, and performs `INSERT` or `UPDATE` in the `Events` and `Tickets` tables.
Only after the DB update succeeds does the status in the `EventJobQueue` table update to `Published`, and if it fails – it remains `Pending`.
For fast troubleshooting, every step and error is logged in a logs table (`EventLogs`) containing `EventId`, `TicketId`, step, error message, and timestamp.

2. **Query and Indexing**
`SELECT * FROM Tickets WHERE CustomerId = :customerId ORDER BY UpdatedAt DESC FETCH FIRST 10 ROWS ONLY;`
Fetching the 10 most recently updated tickets for a given customer.

I would index `(CustomerId, UpdatedAt DESC)` because the query filters by customer and sorts by last update date, making fetching and sorting faster.

3. **Risks and Mitigations**
- **Race Condition and duplicates in `EventId`:** Checking `AnyAsync` and then `SaveChangesAsync` is not an atomic operation. If two identical requests arrive in parallel, both can pass the condition together, which will lead to a duplicate or an exception when saving.
  **Handling:** Define a uniqueness constraint (`UNIQUE`) on `EventId` in the database, and wrap the save in `try / catch` to catch a duplicate exception and ignore the duplicate request safely.
- **Inconsistency between the DB and the Bus:** Saving to the DB and calling `PublishAsync` to the Bus do not happen in the same transaction. If `SaveChangesAsync` succeeds but `PublishAsync` fails, the event is saved in the DB but not sent to the Bus and no retry happens.
  **Handling:** Insert the data (including `EventId`, ticket/event details, and `Pending` status) into a work table (`EventJobQueue`) in the same DB transaction (in the same `SaveChangesAsync`) and run a background service (`BackgroundService` / `Job`) that reads the pending records, publishes to the Bus, and updates the status (for example `Published`) only after success.