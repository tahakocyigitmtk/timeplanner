# ADR-022: Business rules live in the service layer

- **Status:** Accepted (the `IClock` part is replaced by ADR-027)
- **Context:** Rules such as the frozen plan of a finished day (ADR-016), the late-added task rule (ADR-008) and the single active timer (ADR-020) must be enforced in one place and be easy to test.
- **Decision:**
  - Entities (ADR-021) are plain data classes. Business rules are enforced by services in `TimePlanner.Core/Services` (e.g. `TaskService.ChangePlan`, `TaskService.Move`).
  - ViewModels only call services. They never touch repositories or the database context directly.
  - The current day is read in one place, `TimeProcess.IsDayFinished` in Core; moments are read with `DateTime.UtcNow` (ADR-027, which replaces the earlier `IClock` abstraction).
  - Score and analysis are calculated by a pure calculator in Core (input: tasks and blocks, a date range; output: a score model). Day, week and month use the same code with a different range (ADR-004).
  - A rule violation that the user can cause (e.g. "this day's plan is frozen") is returned as a `Result` value with an error reason, not thrown as an exception. Exceptions are kept for truly unexpected failures.
- **Alternatives:**
  - Rules inside the entities (`task.ChangePlan(...)`). Rejected for the MVP: entities would stop being plain data and EF Core mapping needs more care. The rule cannot be bypassed in that design, which is the cost of choosing services instead.
  - Exceptions for rule violations. Rejected: these are expected situations, not errors.
- **Consequences:** Code that edits entities directly would bypass the rules. This risk is handled by the ViewModel rule above and by testing each rule through its service method.
