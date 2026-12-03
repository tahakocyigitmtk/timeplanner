# ADR-017: A block crossing midnight belongs to the day it started

- **Status:** Accepted
- **Decision:** A block is written to the day of its start moment. A block that starts at 23:30 and ends at 00:30 belongs entirely to the day it started and is not split across two days.
- **Rationale:** The block start time is already stored (ADR-011), no split rule is needed, and the duration stays whole.
- **Consequences:** If the stopwatch runs past midnight, the block is written to the day it started. In that case the start day may already be finished; adding blocks is not affected by ADR-016 (blocks are free).
