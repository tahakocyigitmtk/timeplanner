# ADR-014: Weeks crossing the month boundary

- **Status:** Accepted
- **Decision:** The month calendar shows full week rows. Days belonging to the neighboring month appear faded and count toward the score in their own month. The week panel shows all 7 days for a week that crosses the month boundary.
- **Consequences:** The month score is calculated only from days belonging to that month. The week score is calculated from the 7 days of the week, independent of the month boundary.
- **Note:** The week starts on Monday (ADR-018).
