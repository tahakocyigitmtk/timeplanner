# ADR-027: Day rules use a static helper instead of IClock

- **Status:** Accepted. Replaces the `IClock` parts of ADR-021, ADR-022, ADR-024 and ADR-026.
- **Context:** ADR-022 introduced an `IClock` abstraction (and a fake clock for tests) so day-dependent rules could be tested. While implementing, the only day question the rules actually ask turned out to be "is this day finished?" (ADR-008, ADR-016). For this one question an interface, a real clock and a fake clock are more code than the MVP needs, and the developer is still learning the codebase.
- **Decision:**
  - `TimePlanner.Core/Services/TimeProcess.IsDayFinished(DateOnly day)` returns `true` when `day` is before today. Today is the user's local date from `DateTime.Now` (ADR-015: the day ends at 00:00 local time). A day equal to today is not finished.
  - This helper is the only place in Core that reads the local date for day rules. Services call it for the finished-day rules (ADR-008, ADR-016) and do not compare dates themselves.
  - Moments stored in UTC (ADR-020) are read with `DateTime.UtcNow`, never `DateTime.Now`. `TaskItem.CreatedAtUtc` is assigned when the object is created (`private set`), so it cannot be set from outside and does not change when the task is moved.
  - There is no `IClock` and no fake clock.
  - Tests of day-dependent rules build their dates relative to today (for example yesterday, today, tomorrow), never from fixed calendar dates, so they keep passing on any day.
- **Alternatives:**
  - Keep `IClock` (ADR-022). Rejected for now: an extra interface, a real clock and a fake clock for a single question.
  - `IsDayFinished(DateOnly day, DateOnly today)` with today passed as a parameter. It keeps the helper testable with fixed dates and needs no interface. Not chosen now; it can be adopted later without changing the rule itself.
- **Consequences:**
  - The exact midnight change and time zone behavior cannot be tested automatically. A test that runs exactly across 00:00 could fail once; this is accepted as rare.
  - The stopwatch service (ADR-024) has no clock abstraction either. Its rules are tested through the values it calculates from `StartUtc`; if this becomes hard, `IClock` can be introduced again with a new ADR.
  - ADR-022 and ADR-026 are updated where they mention `IClock`.
