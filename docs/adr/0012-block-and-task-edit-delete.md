# ADR-012: Editing and deleting blocks and tasks is free

- **Status:** Accepted
- **Context:** Since there is no weekly lock (ADR-002), it had to be made clear whether past and future records can be changed.
- **Decision:** The user can edit or delete the tasks and blocks of any day. Scores are recalculated live.
- **Rationale:** Consistent with the no-lock decision. Correcting a wrong entry is no burden on the user, and the rule stays simple.
- **Alternative:** Limit editing on past days (e.g. only today and the future). Rejected: it contradicts the no-lock decision.
- **Details (implementation suggestion, pending approval):** When a task is deleted its blocks are deleted too, and confirmation is requested. Deleting a block is a single step.
- **Limit:** On a task of a finished day, the plan duration cannot be changed, the task cannot be deleted and it cannot be moved to another day (ADR-016). Task name, category, and adding/editing/deleting blocks stay free.
