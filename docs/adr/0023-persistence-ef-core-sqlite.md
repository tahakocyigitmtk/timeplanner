# ADR-023: Persistence with EF Core and SQLite

- **Status:** Accepted
- **Context:** Core must not depend on any database package (ADR-019), but the services of ADR-022 need to read and write data.
- **Decision:**
  - Core defines thin repository interfaces, one per area, each with only the operations the services really need (e.g. tasks of a day, blocks of a task, the active timer). Core also defines a small `IUnitOfWork` (save, and a transaction for operations that change several records together, such as stopping the stopwatch, ADR-020).
  - Infrastructure implements these interfaces with EF Core and SQLite. The table definitions live in Infrastructure: entity configurations (the mapping of the plain entities of ADR-021 to tables) and EF Core migrations, both versioned in the repository.
  - The database is a single SQLite file in the user's local application data folder (`%LocalAppData%`, app folder, `.db` file). It is not stored in the repository and not in a cloud-synced folder, because file sync can corrupt a SQLite file that is being written.
  - The app applies pending migrations automatically at startup.
  - Score and analysis queries read tasks and blocks for a date range through the repositories and pass them to the pure calculator (ADR-022). No raw SQL in the MVP.
- **Principles:** Thin, area-specific interfaces (interface segregation); Core defines the interfaces and Infrastructure implements them (dependency inversion).
- **Alternatives:**
  - One large repository for everything. Rejected: it grows into a catch-all and every service depends on operations it does not use.
  - Services using the EF Core context directly. Rejected: Core would depend on EF Core (ADR-019).
  - A database file inside the documents/OneDrive folder. Rejected: sync conflicts and corruption risk.
- **Consequences:** Each new repository method is added only when a service needs it. Services can be tested with fake repositories. Moving to PostgreSQL in Phase 3 changes only Infrastructure.
- **Details left to implementation:** mapping of `DateOnly` and UTC moments to SQLite columns, a unique index on the category name (case-insensitive), the exact folder name (the app name is still a working title).
