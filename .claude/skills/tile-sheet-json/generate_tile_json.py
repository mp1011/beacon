#!/usr/bin/env python3
"""Generate/update the sibling .json tile description for a pixel graphic.

Usage: generate_tile_json.py <image.png>
Writes <name>.json next to the image (tiles.pixels.png -> tiles.pixels.json),
one entry per 16px cell keyed by letter coordinates (AA, AB, ..., BA, ...).
Existing entries are preserved; only missing cells are added.
"""
import json
import struct
import sys
from pathlib import Path

TILE = 16
DEFAULT = {"tags": [], "type": "solid"}


def png_size(path):
    with open(path, "rb") as f:
        head = f.read(24)
    if head[:8] != b"\x89PNG\r\n\x1a\n" or head[12:16] != b"IHDR":
        raise ValueError(f"{path} is not a PNG file")
    return struct.unpack(">II", head[16:24])


def cell_key(row, col):
    return chr(ord("A") + row) + chr(ord("A") + col)


def generate(image_path):
    image_path = Path(image_path)
    width, height = png_size(image_path)
    if width % TILE or height % TILE or width == 0 or height == 0:
        raise ValueError(
            f"{image_path.name} is {width}x{height}; both sides must be a non-zero multiple of {TILE}")
    cols, rows = width // TILE, height // TILE
    if cols > 26 or rows > 26:
        raise ValueError(f"{cols}x{rows} cells exceeds the 26x26 limit of letter coordinates")
    out = image_path.with_suffix(".json")
    existing = json.loads(out.read_text(encoding="utf-8")) if out.exists() else {}
    result = dict(existing)
    for r in range(rows):
        for c in range(cols):
            result.setdefault(cell_key(r, c), {"tags": [], "type": "solid"})
    result = dict(sorted(result.items(), key=lambda kv: (len(kv[0]), kv[0])))
    out.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    return out


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit("usage: generate_tile_json.py <image.png>")
    try:
        print(generate(sys.argv[1]))
    except ValueError as e:
        sys.exit(f"error: {e}")
