# ADR-010: Single and double click in the month view

- **Status:** Accepted
- **Context:** Clicking a day cell was used both to select the day and to go to the details, which caused confusion.
- **Decision:**
  - A single click selects the day. The monitoring panel below switches to the selected day; the screen does not change.
  - A double click opens the week panel with that day selected.
  - A single click on the week label (like W49) opens the week panel.
  - Keyboard and mouse-free use: Enter opens the week panel. An "Open day" button in the monitoring panel does the same.
  - A short hint is shown in the calendar header.
- **Alternative:** A single click goes straight to the week panel. Rejected: selecting to glance at a day and going into the details are kept separate.
- **Consequences:** A double click is hard to discover, so a visible alternative (button, hint) is mandatory. A touch adaptation may need a long press or a button instead of a double click.
