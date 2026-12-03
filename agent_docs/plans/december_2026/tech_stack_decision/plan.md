---
status: Ready for Review
---

# GOAL
Decide a tech stack for this game.

# Context
- agent_docs\documentation\tech_stack\readme.md
- agent_docs\documentation\design_documents

# Outcome (2026-12-02, user interview)
Decisions recorded in `agent_docs/documentation/tech_stack/readme.md`:
- Web (WASM) first, desktop later; .NET 10 LTS; Raylib-cs as the thin platform layer.
- Raylib-free `Beacon.Core` + host projects; xUnit; GitHub Actions.
- Custom collision; hybrid light (CPU authoritative, GPU visual shading); light changes only on events.
- Procedural world + hand edits; baseline is a mid-range laptop on Chrome/Firefox/Safari with WebGL2.

Follow-up: `agent_docs/plans/agent_suggestions/raylib_wasm_spike.md` checks that the toolchain works.
