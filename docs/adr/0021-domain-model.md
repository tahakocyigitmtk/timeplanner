# ADR-021: Domain model

- **Status:** Accepted
- **Context:** The first version of the data model, built on the day-based plan (ADR-001), the score rules (ADR-006, ADR-008, ADR-016) and the time storage rules (ADR-020).
- **Decision:** Four entities. Ids are `int`. Dates are `DateOnly` (the user's local day), moments are UTC.

  | Entity | Fields | Notes |
  |---|---|---|
  | Category | Id, Name, ColorHex | Name is unique, case-insensitive (ADR-009). Deleting a category makes its tasks uncategorized. |
  | TaskItem | Id, Date, Title, PlannedMinutes, CategoryId?, CreatedAtUtc, PostponeCount, IsLateAdded | `PlannedMinutes > 0` is required. `Date` is the planned day and changes when the task is moved (ADR-007). |
  | Block | Id, TaskId, StartUtc, DurationSeconds, LocalDate | `TaskId` is required (ADR-020). Deleting a task deletes its blocks (ADR-012). |
  | ActiveTimer | TaskId, StartUtc, LocalDate | Single row (ADR-020). |

- **Rules:**
  - The plan is entered in minutes. Blocks are stored in seconds. The score calculator converts the plan (`PlannedMinutes * 60`) and works in seconds. The conversion happens in one place in Core.
  - `IsLateAdded` is calculated once when the task is created and then frozen: it is true if the task is created after the end of its planned day (ADR-008, ADR-015). A frozen value does not change if the user's timezone changes.
  - "Day is finished" is not stored. It is derived by comparing `Date` with today, using an `IClock` abstraction in Core so that ADR-016 can be tested.
  - The score uses `TaskItem.Date` (ADR-006, ADR-007), not `Block.LocalDate`. `Block.LocalDate` is informational: it records the day the work was actually done and is used to show the actual work time of a day.
  - The stopwatch can only be started on a task of today. Work on past days is added as a manual block (ADR-001). Because a block belongs to its start day (ADR-017), a stopwatch that runs past midnight needs no special rule.
- **Deferred (Phase 3, sync):** `Guid` ids, `UpdatedAt` and soft delete. The MVP is local-only and uses `int` ids with hard delete. Moving to `Guid` later will need a data migration; this cost is accepted knowingly.
- **Alternatives:**
  - `Guid` ids and sync fields from the start. Rejected for the MVP: not needed for a local-only app, and it adds code to every entity.
  - Removing `Block.LocalDate` and taking the day from the task only. Rejected: when a task is postponed, the information about the day the work was done would be lost.
- **Consequences:** Entities are plain classes in `TimePlanner.Core/Domain` with no database attributes; EF Core mapping lives in Infrastructure (ADR-019).
