# ADR-016: The plan of a finished day is frozen

- **Status:** Accepted
- **Context:** Because editing is free (ADR-012), the score of a past day could be inflated in three ways: lowering the plan duration, deleting the task, or moving the task to another day.
- **Decision:** Once a day ends (00:00, ADR-015), on that day's tasks the plan duration cannot be changed, the task cannot be deleted and the task cannot be moved to another day. For today's and future days' tasks these stay free.
- **What stays free:** Editing task name and category, and adding/editing/deleting blocks (because the actual time is verifiable data).
- **A task excluded from the score (ADR-008):** A task added after the day ended does not affect the score, so it can be deleted and edited (implementation suggestion, pending approval).
- **Alternatives:** Leave everything free (score reliability drops), keep a change history (needs extra data and a screen), keep the deleted/moved task in the score as "cancelled" (the user cannot clean up a wrong task). Rejected.
- **Consequences:** A task's plan duration, deletion and moving close once the day passes. This does not contradict "no weekly lock" in ADR-002: the lock is not week-based and applies only to the task plan, and it starts at the end of a day, not a week.
- **Risk:** A task entered wrongly on a finished day cannot be corrected (see open questions).
