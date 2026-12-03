# ADR-009: Task categories and the Categories panel

- **Status:** Accepted
- **Context:** A category concept was needed to group tasks and to see them by category in the analysis. We also had to decide where the management screen lives.
- **Decision:**
  - A category belongs to a task: each task has at most one category, and a task without one counts as "Uncategorized". A category consists of a name and a color.
  - The "Categories" item in the menu opens a panel from the left. The panel does not push the content and closes with Esc or the close button.
  - The panel lists existing categories with color, name and task count. Tapping a category opens name and color editing and delete. The panel also has add new category.
  - Category names are unique (case-insensitive).
  - When a category is deleted its tasks are not deleted; they become "Uncategorized". Before deleting, the number of affected tasks is shown and confirmation is requested.
  - A category is chosen when adding a task. The category appears in color in the calendar, the day panel and the analysis. The analysis has a "By category" breakdown.
- **Alternative:** Category at block level. Rejected: the score is task-based, so the category should live on the task.
- **Consequences:** The data model has Category (name, color) and Task.CategoryId (nullable).
- **Open:** Whether the analysis gets a category filter in the MVP (see open questions).
