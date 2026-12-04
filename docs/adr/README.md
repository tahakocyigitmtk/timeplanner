# Architecture Decision Records (ADR)

Product, UI and architecture decisions of the Plan vs Actual app. Each decision is a separate file.

- Scope: Product and UI design (ADR-001 to ADR-018), then architecture (ADR-019 onward).
- Source: Obsidian canvas, Figma draft (MainPanel, WeekPanel) and design and architecture discussions.
- Last updated: 4 December 2026

## Decisions

- [ADR-001: The plan is day-based](0001-plan-is-day-based.md)
- [ADR-002: No weekly lock](0002-no-weekly-lock.md)
- [ADR-003: The main panel is the home screen](0003-main-panel-as-home-screen.md)
- [ADR-004: Analysis is not a separate page](0004-analysis-is-not-a-separate-page.md)
- [ADR-005: No left panel, a dropdown menu instead](0005-dropdown-menu-instead-of-side-panel.md)
- [ADR-006: Score calculation](0006-score-calculation.md)
- [ADR-007: A task done on another day is moved](0007-moved-task-follows-new-day.md)
- [ADR-008: A task added after the day ends does not enter the score](0008-late-added-task-excluded-from-score.md)
- [ADR-009: Task categories and the Categories panel](0009-task-categories-and-panel.md)
- [ADR-010: Single and double click in the month view](0010-single-and-double-click-in-month-view.md)
- [ADR-011: The block start time is informational only](0011-block-start-time-is-informational.md)
- [ADR-012: Editing and deleting blocks and tasks is free](0012-block-and-task-edit-delete.md)
- [ADR-013: Moving a task (picking a date from the calendar and "Move to tomorrow")](0013-task-move-by-calendar-date.md)
- [ADR-014: Weeks crossing the month boundary](0014-weeks-crossing-month-boundary.md)
- [ADR-015: The day ends at 00:00](0015-day-ends-at-midnight.md)
- [ADR-016: The plan of a finished day is frozen](0016-finished-day-plan-is-frozen.md)
- [ADR-017: A block crossing midnight belongs to the day it started](0017-midnight-crossing-block-belongs-to-start-day.md)
- [ADR-018: The week starts on Monday](0018-week-starts-on-monday.md)
- [ADR-019: Solution layout and dependency direction](0019-solution-layout-and-dependency-direction.md)
- [ADR-020: Time storage, blocks and the active timer](0020-time-storage-blocks-and-active-timer.md)
- [ADR-021: Domain model](0021-domain-model.md)
- [ADR-022: Business rules live in the service layer](0022-business-rules-in-service-layer.md)
- [ADR-023: Persistence with EF Core and SQLite](0023-persistence-ef-core-sqlite.md)
- [ADR-024: Stopwatch service and recovery after crash or sleep](0024-stopwatch-service-and-recovery.md)
- [ADR-025: Desktop UI state, panel structure and dependency injection](0025-desktop-ui-state-and-di.md)
- [ADR-026: Testing strategy](0026-testing-strategy.md)
- [ADR-027: Day rules use a static helper instead of IClock](0027-day-rules-use-static-helper-instead-of-iclock.md)

## Open questions

- Will the analysis have charts? Suggestion: numbers and tables in the MVP, charts in v1.1. (The "no charts" decision on the canvas stands, pending approval.)
- Will a custom date range selection be left to v1.1?
- Does the analysis have a category filter in the MVP? (The "By category" breakdown table is in the mockup.)
- How will a task entered wrongly on a finished day be corrected (ADR-016 closed deletion)? Options: never corrected (a block is added instead), can be undone within a short time (e.g. 24 hours after the day ends), or marked as "entered by mistake" and removed from the score. Suggestion: no correction in the MVP, v1.1 if the need arises.
- Is it acceptable that the expanded mode covers the stopwatch and the calendar?
- A task added later on the same day can be given a plan equal to the actual time, which inflates the score. ADR-008 only excludes tasks added after the day ended. Should tasks added today after the fact get a separate marker?
- Can a task excluded from the score (added late, ADR-008) be moved to another day? ADR-013 and ADR-016 only close moving for scored tasks of a finished day.
- When the app name is final, revisit the database folder name (ADR-023) and the `TimePlanner.*` project names.
