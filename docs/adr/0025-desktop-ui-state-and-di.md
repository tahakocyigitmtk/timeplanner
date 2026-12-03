# ADR-025: Desktop UI state, panel structure and dependency injection

- **Status:** Accepted
- **Context:** The month calendar, the monitoring/analysis panel, the week panel, the Categories panel and the menu all need the same view state (ADR-003, ADR-004, ADR-005, ADR-009, ADR-010). The design has no separate pages: panels open and close inside one main window.
- **Decision:**
  - Two small shared UI-state classes live in `TimePlanner.Desktop`, each with one responsibility:
    - `NavigationState`: selected day, scope (day / week / month / all) and mode (monitoring / analysis). It notifies listeners when a value changes.
    - `PanelState`: which panels are open (week panel, Categories panel, menu, expanded analysis).
  - They hold only UI state. They hold no business data (tasks, blocks), make no database calls and contain no business rules; those stay in the services (ADR-022).
  - The main window ViewModel uses both and shows or hides the panels. There is no separate navigation library; this is reconsidered when menu pages are added.
  - Dependency injection uses `Microsoft.Extensions.DependencyInjection`. Services, repositories, the two state classes and the ViewModels are registered in one place at application start. The state classes are single instances for the whole application. Core and Infrastructure provide their own registration methods (e.g. `AddPersistence()`), so Desktop does not need to know the database details.
- **Principles:** Single responsibility (two small state classes instead of one large manager); dependency inversion (ViewModels receive what they need and do not create it).
- **Alternatives:**
  - One large `PanelManager` holding navigation and panel state. Rejected: two separate concerns in one class would grow and mix over time.
  - Messages between ViewModels. Rejected: the flow of a change is hard to follow and debug.
  - The main ViewModel passing data to every child ViewModel. Rejected: it grows with every new panel.
- **Consequences:** Every panel reads and reacts to the same selected day, scope and mode, so the screen cannot show conflicting states. New panels are added by extending `PanelState`, not by changing the ViewModels of other panels.
