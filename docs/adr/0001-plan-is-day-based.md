# ADR-001: The plan is day-based

- **Status:** Accepted
- **Context:** We had to choose between a weekly goal (hours per category) and a day-based task plan.
- **Decision:** The user enters tasks and a target time per day. The target time is mandatory; there are no open-ended tasks. There is no weekly goal: the week total is derived from the days. Blocks and tasks can be added to past days.
- **Rationale:** Smaller pieces are easier to follow, and the gap between plan and actual is visible every day.
- **Consequences:** No weekly plan screen or weekly goal entry is needed. The data model contains tasks, a daily target time, and a task-block relationship.
