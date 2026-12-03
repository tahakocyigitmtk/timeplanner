# ADR-013: Moving a task (picking a date from the calendar and "Move to tomorrow")

- **Status:** Accepted
- **Decision:** A task can be moved directly to a day picked from the calendar. The "Move to tomorrow" button stays as a quick shortcut.
- **Rules:** Moving follows ADR-007: no plan is left on the old day, the postpone counter increases, and the score is calculated by the task's current day.
- **Rationale:** Most postponements go to the next day (one click), but a user who wants to go to a different day stays in the same flow.
- **Limit:** There is no moving to a past day (before today). Past days cannot be selected as a target in the calendar. For this reason the postpone counter only increases on forward moves.
- **Limit:** A task of a finished day cannot be moved to another day (ADR-016). Moving and "Move to tomorrow" exist only on tasks of today and future days. For a task not done on a finished day, the option is to add a block to that day (ADR-001).
