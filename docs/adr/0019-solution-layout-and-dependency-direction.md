# ADR-019: Solution layout and dependency direction

- **Status:** Accepted
- **Context:** The core rules (score, frozen day plan, stopwatch) must be testable and reusable by future clients (web/Android), independent of UI and database.
- **Decision:** Four projects:
  - `TimePlanner.Core`: domain models, business rules, services, repository interfaces. Folders: `Domain/`, `Services/`, `Abstractions/`. No UI or database package references.
  - `TimePlanner.Infrastructure`: EF Core, SQLite, repository implementations, migrations.
  - `TimePlanner.Desktop`: Avalonia views, ViewModels, DI setup.
  - `TimePlanner.Core.Tests`: unit tests for Core.
- **Dependency direction:** Desktop -> Core <- Infrastructure. Core depends on nothing.
- **Alternatives:**
  - Separate Domain and Application projects. Rejected for the MVP (too much ceremony for a solo project). Can be split later if Core grows or a second client arrives.
  - ViewModels using DbContext directly. Rejected: business rules (e.g. ADR-016) would leak into the UI and become hard to test and reuse.
- **Consequences:** Business rules are enforced in Core, never in ViewModels. Repository interfaces live in Core; their implementations live in Infrastructure.
