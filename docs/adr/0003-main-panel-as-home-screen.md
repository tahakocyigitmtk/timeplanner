# ADR-003: The main panel is the home screen

- **Status:** Accepted
- **Decision:** The app opens on the main panel (the calendar of the active month). The top-left of each day cell shows the day score and a color, plus a small icon (▲) if there was overtime. Weeks are distinguished by color tone. Clicking a week opens the week panel, which has a "Back to month" button. (See ADR-010 for day cell interaction.)
- **Rationale:** The user sees the month's performance, at least partly, as soon as the app opens.
- **Accessibility:** Color must not be the only signal. It is backed by the score number and the shape of the icon.
