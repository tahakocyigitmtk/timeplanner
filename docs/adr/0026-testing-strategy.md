# ADR-026: Testing strategy

- **Status:** Accepted (the fake `IClock` part is replaced by ADR-027)
- **Context:** Several rules depend on the current day (ADR-008, ADR-016) and cannot be checked by hand without changing the system clock or waiting for midnight. The value of the app is the correctness of the score (ADR-006). The project is built by one developer who is new to automated testing, so the setup must stay small.
- **Decision:**
  - One test project for now: `TimePlanner.Core.Tests`, using xUnit and the plain xUnit assertions. No extra assertion library at first.
  - Only the Core rules are tested automatically: score calculation (ADR-006), the finished-day rules (ADR-008, ADR-016), and the stopwatch stop validation (ADR-024). Day-dependent rules are tested with dates relative to today, not fixed dates (ADR-027).
  - No automated tests for the UI and for the database in the MVP. They are checked by hand.
  - Test names and code are in English, comments in Turkish.
  - Test cases are first written as plain "input -> expected result" tables derived from the ADRs, then turned into tests.
- **Alternatives:**
  - No test project. Rejected: the day-dependent rules cannot be checked by hand in a reasonable way.
  - Also `Infrastructure.Tests` (in-memory SQLite) from the start. Rejected for now: extra setup; added when a persistence problem appears.
  - An assertion library (FluentAssertions or Shouldly). Rejected for now: one more thing to learn; can be added later.
- **Consequences:** A small number of tests protects the most important logic. The test project is added to the CI workflow (GitHub Actions) when the CI is set up.
