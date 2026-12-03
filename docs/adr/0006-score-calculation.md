# ADR-006: Score calculation

- **Status:** Accepted
- **Decision:**
  ```
  task contribution = min(actual, plan)       (minutes)
  day score         = Σ min(actual, plan) / Σ plan
  month score       = same formula over all tasks in the month
  ```
- **Rules:**
  - Partial completion is proportional (1 hour on a 2-hour task = half the contribution).
  - Overtime does not raise the score and does not cover another task's shortfall. Extra time is shown with an icon.
  - Tasks of different lengths contribute with weight proportional to their duration.
  - Multiple blocks linked to the same task are summed. Every block belongs to a task (ADR-020). Work done outside the plan is entered as a task (e.g. "Other") with a category. "Unplanned work" in the score display means only tasks excluded by ADR-008.
  - Days with no plan, and future days, have no score (neutral). Today's score is marked "provisional".
  - The score is shown as a percentage.
  - The block start time is not part of the calculation (ADR-011).
- **Example:** 4 tasks × 2 hours, 3 fully done (or more), 1 not done at all → 75%.
