# ADR-020: Time storage, blocks and the active timer

- **Status:** Accepted
- **Context:** The score and the day rules (ADR-015, ADR-016, ADR-017) work on the user's local day, while crash-safe time tracking needs an exact, timezone-independent moment. Unplanned work and the running stopwatch also needed a data-model answer.
- **Decision:**
  - A block stores `StartUtc` (UTC), `Duration` and `LocalDate`. `StartUtc` is the main data. `LocalDate` is the user's local day of `StartUtc`, calculated and frozen when the block is written; it is the day the block belongs to (ADR-017). A later timezone change does not move old blocks to another day.
  - Every block belongs to a task (`TaskId` is required). There is no taskless block. Work outside the plan is entered as an ordinary task (e.g. "Other") with a category (ADR-009). Its plan duration is mandatory like every task (ADR-001); open-ended tasks do not exist.
  - The running stopwatch is a separate single-row record, `ActiveTimer` (`TaskId`, `StartUtc`, `LocalDate`). It is written the moment the stopwatch starts. On stop, in one transaction, a block is created (`Duration` = stop moment - `StartUtc`) and the `ActiveTimer` row is deleted.
  - Crash recovery: if an `ActiveTimer` row exists at startup, the user chooses "Continue", "End now" or "End at a chosen time". The duration is always calculated from `StartUtc`, never from an in-memory counter.
- **Rationale:** UTC keeps the exact moment unambiguous. The frozen `LocalDate` keeps the day rules stable. A separate `ActiveTimer` means blocks are always complete and valid, so the score never has to filter out unfinished blocks, and "one active session" is guaranteed by the table having one row.
- **Alternatives:**
  - An unfinished block (empty duration) instead of `ActiveTimer`. Rejected: every query and the score would have to exclude unfinished blocks, the single-active rule needs extra code or a filtered index, and the duration could not be required.
  - UTC only, local day derived on the fly. Rejected: the day of an old block would change if the timezone changes.
  - A taskless block for unplanned work. Rejected: the user enters such work as a task instead, which keeps one rule for every block.
- **Consequences:**
  - ADR-006 and ADR-011 are updated: "unplanned work" in the score display now means only tasks excluded by ADR-008.
  - Manual blocks: the user enters the start time in local time, it is converted to UTC when saved.
  - `Duration` is stored in whole seconds (ADR-021).
