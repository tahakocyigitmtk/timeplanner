# ADR-015: The day ends at 00:00

- **Status:** Accepted
- **Decision:** A day ends at 00:00 by the user's local time. "A task added after the day ended" in ADR-008 is determined by this moment.
- **Alternative:** A configurable end-of-day time (e.g. 04:00). Rejected (MVP): it adds complexity, and can be reconsidered in v1.1.
- **Consequences:** Dates and times are stored on the local-day basis, not the UTC day.
