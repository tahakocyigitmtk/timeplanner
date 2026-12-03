# ADR-004: Analysis is not a separate page

- **Status:** Accepted
- **Decision:** A Monitoring | Analysis switch sits above the overall status monitoring panel. The analysis scope follows the selected context: the month if the month calendar is open, the week if the week panel is open, the day if a day is selected.
- **Details:**
  - The panel title always states the scope (e.g. "December 2026 analysis").
  - Next to the title there is a scope selector: Day | Week | Month | All.
  - The selected mode (monitoring/analysis) is kept while navigating.
  - The panel has an "expand" button.
- **Rationale:** Navigating month → week → day is already zooming. One shell, one analysis component (with a date range parameter).
