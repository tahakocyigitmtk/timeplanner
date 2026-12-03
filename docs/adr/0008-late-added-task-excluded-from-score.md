# ADR-008: A task added after the day ends does not enter the score

- **Status:** Accepted, to be revisited later
- **Decision:** The task's creation time is stored. A task added after the end of its planned day does not enter the score and is shown separately as "unplanned work".
- **Rationale:** Since there is no lock, this closes the route of planning the past after the fact to inflate the score.
- **Alternative:** The score counts everything (simple, but score reliability drops).
- **Note:** The moment a day ends is defined in ADR-015 (00:00).
