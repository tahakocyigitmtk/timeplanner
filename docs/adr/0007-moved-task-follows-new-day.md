# ADR-007: A task done on another day is moved

- **Status:** Accepted, to be revisited later
- **Decision:** The task is moved to the other day and no plan is left on the old day. Each move increments the task's postpone counter. The score is calculated by the task's current day. The postpone count is shown separately in the analysis.
- **Alternative:** The task stays on its planned day, and when a block is entered on another day it gets a "make-up" badge (the old day's score drops).
- **Note:** The way to move a task is defined in ADR-013.
