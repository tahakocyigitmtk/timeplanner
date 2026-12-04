# CLAUDE.md

Guidance for Claude Code when working in this repository.

## Project

"Plan vs Actual" (working title: timeplanner): a desktop app that compares the tasks the user plans each day with the time actually worked (stopwatch or manual blocks) and shows a day, week and month score.

- Stack: C# / .NET 10, Avalonia UI 12, CommunityToolkit.Mvvm, EF Core + SQLite. Local only in the MVP. Later phases: ASP.NET Core API + PostgreSQL, then Blazor or Android.
- Status: design and architecture are done (ADR-001 to ADR-026). Implementation starts with the solution setup and CI.

## Source of truth

All decisions are in `docs/adr` (index: `docs/adr/README.md`). Read the relevant ADRs before changing behavior; do not re-decide what an ADR already settles. Key ones:

- Product and score: ADR-001 (day-based plan), ADR-006 (score formula), ADR-008 (late-added tasks), ADR-015/016/017 (day end, frozen plan, midnight blocks).
- Layout: ADR-019. Projects: `TimePlanner.Core`, `TimePlanner.Infrastructure`, `TimePlanner.Desktop`, `TimePlanner.Core.Tests`. Dependency direction: Desktop -> Core <- Infrastructure. Core must not reference any UI or database package.
- Data and time: ADR-020 (UTC start, frozen `LocalDate`, `ActiveTimer`), ADR-021 (entities, `int` ids, minutes for plan and seconds for blocks).
- Rules and services: ADR-022 (rules live in Core services, `Result` for expected failures, pure score calculator), ADR-027 (day rules use `TimeProcess.IsDayFinished`, no `IClock`).
- Persistence: ADR-023 (thin repository interfaces in Core, EF Core in Infrastructure, SQLite file in `%LocalAppData%`, auto-migrate at startup).
- Stopwatch: ADR-024. Desktop state and DI: ADR-025 (`NavigationState`, `PanelState`, ViewModels only call services). Tests: ADR-026.

Open questions are listed at the end of `docs/adr/README.md`.

## How to work with the developer

- The developer writes the code himself. Act as architect and mentor: explain, review, suggest, and show at most a short signature or pseudo-code. Do not write full implementations unless he explicitly asks for them.
- For a decision, give 2 to 3 options with pros and cons and one clear recommendation. When a decision is settled, propose an ADR.
- Reply to the developer in Turkish, short and in bullet points. He is new to GitHub and to automated testing, so explain simply and avoid jargon.
- Do not commit or push unless asked. Remind him when a commit is due: small commits, Conventional Commits (`feat:`, `fix:`, `docs:`, `refactor:`, `test:`), one commit per ADR or feature.
- Running `dotnet build` and `dotnet test` is fine.

## Conventions

- Everything in the repository is English: code, identifiers, commit messages, ADRs, docs. Code comments are in Turkish.
- `README.md` (English) and `README.tr.md` (Turkish) must always be updated together.
- New ADRs go to `docs/adr/00NN-short-title.md` (next number: 0028) and must be added to the index in `docs/adr/README.md`. Tell the developer when an ADR is added, because he keeps a Turkish summary outside the repository.
- Entities are plain data classes in `TimePlanner.Core/Domain`. Business rules are enforced in Core services, never in ViewModels or Infrastructure.
- In Core, `DateTime.Now` is read only in `TimeProcess` (day rules, ADR-027); stored moments use `DateTime.UtcNow`. No `IClock`.
- Tests: xUnit with plain assertions, Core rules only, in `TimePlanner.Core.Tests`.
