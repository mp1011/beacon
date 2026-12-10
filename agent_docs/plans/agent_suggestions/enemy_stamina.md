---
status: Not Started
---

# Enemy stamina

The behavior state machine only gates entry on `StaminaCost` (see `agent_docs/deep_dives/enemy_behavior.md`). Spending, recovery, native maximum and the tile's Stamina Limit are not implemented; see `agent_docs/documentation/design_documents/monster_difficulty_scaling/stamina_mechanic.md`.

Open questions: is stamina spent on entering a state or while in it, and what each state costs.
