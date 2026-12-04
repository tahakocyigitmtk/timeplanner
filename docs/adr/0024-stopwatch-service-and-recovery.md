# ADR-024: Stopwatch service and recovery after crash or sleep

- **Status:** Accepted
- **Context:** ADR-020 defines the `ActiveTimer` record and the crash recovery choices. This ADR defines who does what, and what happens when the computer sleeps.
- **Decision:**
  - Core has a `TimerService` with only three kinds of operations: start (on a task of today only, ADR-021), stop (optionally at a given end moment), and get the active timer. Core does not tick. It never produces a "running seconds" value by itself.
  - The running time shown on screen is produced by the Desktop project: a UI timer refreshes the display every second and computes `now - StartUtc` from the raw `ActiveTimer` data read through Core. No in-memory counter is the source of truth (ADR-020).
  - Stopping at a given end moment is validated in Core: the end moment must not be before `StartUtc` and not after now.
  - Crash and sleep use the same recovery flow. At startup, or when the computer wakes up from sleep while the timer is running, the user is asked: "Continue", "End now" or "End at a chosen time". The question is always asked; the sleep time is never counted silently.
  - Sleep is detected in Desktop by a gap between two UI ticks that is much longer than one second (cross-platform, no OS-specific power events). Desktop remembers the last tick moment and offers it as the suggested end time.
- **Alternatives:**
  - A ticking `TimerService` in Core. Rejected: refreshing the screen is a UI concern, and Core would need a timer and a clock loop.
  - Counting sleep time silently. Rejected: it could add hours of non-work to a block.
  - Detecting sleep through OS power events. Rejected for the MVP: not cross-platform; the tick gap is enough.
- **Consequences:** Core stays free of timing loops and is easy to test (how time is read: ADR-027). The recovery dialog is one shared piece of UI used for crash, sleep and manual restarts.
- **Also decided:** starting a stopwatch while another is active stops the active one first (creating its block) and starts the new one, in a single transaction (ADR-023).
