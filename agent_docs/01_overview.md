# OVERVIEW

Beacon is a 2D platformer with one interconnected, transition-free world, where difficulty rises with distance from a lit Beacon. The player defeats bosses to earn Light Charges and spends them lighting more Beacons, which makes more of the world safe. Progression is gated by skill only. It is written in C# on .NET 10 with Raylib-cs, shipping to the web (WASM) first.

The main idea to hold in your head: game logic lives in `Beacon.Core`, which has no raylib reference. It is split into stateful **Models**, stateless **Commands** with a single `Execute` method, and **Interfaces** (see `03_coding_guidelines.md`), and it simulates at a fixed 60 Hz. `Beacon.Web` is a thin host that supplies input and frame time, then draws.

**Current state:** an animated hero sprite (idle, walk, jump, attack, crouch, crouch attack, turn) and a placeholder test NPC that walk and jump on solid placeholder tiles loaded from an ASCII or 16-colour bitmap map, seen through a follow camera at 320x180 scaled to the window. The first level also has parallax layers behind and in front, and the third is a long hallway for testing light distance. Each level has one Beacon whose reflecting light is traced once at load and shades every tile; one orc enemy runs a behavior state machine whose swing costs stamina, capped by how far its tile is from the Beacon's light.
