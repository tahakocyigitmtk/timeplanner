# ADR-011: The block start time is informational only

- **Status:** Accepted
- **Decision:** In addition to its duration, a block stores a start time. This time is only shown to the user on the task row as "what time I started the task". It does not enter the score, the duration total, sorting or the analysis.
- **Details:**
  - When the stopwatch starts, the time is taken automatically; when adding a block manually, the user enters it (the default for today is the current time).
  - Blocks of tasks excluded from the score (ADR-008) also carry a start time.
  - The start time is stored in UTC (ADR-020).
  - The duration is not calculated from an end time. Even if the start time changes, the duration and the score stay the same.
- **Rationale:** The only input of the score is duration (ADR-006). Adding the time would bring overlap and validation problems.
- **Consequences:** The data model has Block.StartTime. If a timeline view is wanted later, this field will be reconsidered.
