# Plan vs Actual (working title: timeplanner)

A desktop app that compares what you planned to do each day with what you actually did, and shows how closely you stick to your plan.

> **Status: design phase.** No code yet. Product and UI decisions are written down as ADRs; implementation starts after the core data model is settled.

## Why

I plan my days, but I never measure how much of the plan really happens. Calendars and to-do lists don't track actual time. Time trackers show where the hours went, but not against a plan. This project connects the two.

It is also my first project of this kind: I build it in public, record every design decision, and use the app to track my own work.

## Core idea

- You plan tasks per day, each with a target time.
- A stopwatch (or manual entry) records work blocks against tasks.
- A day, week and month score shows plan vs. actual. Extra work never raises the score.
- The scoring rule is defined in [ADR-006](docs/adr/0006-score-calculation.md).

## Planned features (MVP)

- Monthly calendar as the home screen, with a score and color per day
- Week and day panels for tasks and work blocks
- Task categories with colors
- Stopwatch with crash-safe time tracking
- Monitoring / analysis panel that follows the selected scope (day, week, month)
- Local data only (SQLite)

## Planned tech stack

C# / .NET 10, Avalonia UI 12, CommunityToolkit.Mvvm, EF Core + SQLite. A shared core library with no UI or database dependencies, so other clients can reuse it later.

## Design decisions

All product and UI decisions live in [`docs/adr`](docs/adr/README.md).

## License

[MIT](LICENSE)
