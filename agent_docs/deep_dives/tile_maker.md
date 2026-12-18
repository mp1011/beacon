# Tile Maker

Run `dotnet run --project tools/Beacon.TileMaker` on Windows. Enter a description, choose the tile counts, and click Generate. Copy puts the current single megatile on the clipboard at native size.

The app runs a signed-in local Codex CLI in a per-request temporary directory. It looks for codex.exe on PATH, then in the Codex Desktop daemon releases. Set BEACON_CODEX_EXE to the full native executable path to select another installation. Codex needs image generation enabled and must deliver source.png to that directory.

PixelSnap samples the entire source on a grid of 16 × Tiles X by 16 × Tiles Y pixels, then quantizes the palette once. The continuous image has no internal separators. The previews share the last successfully validated bitmap and repeat it edge to edge. Inspect the repeated preview to judge how well the generated edges match.
