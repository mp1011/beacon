import json
import struct
import tempfile
import unittest
import zlib
from pathlib import Path

import generate_tile_json as g


def write_png(path, w, h):
    def chunk(t, d):
        c = struct.pack(">I", len(d)) + t + d
        return c + struct.pack(">I", zlib.crc32(t + d))
    raw = b"".join(b"\x00" + b"\x00\x00\x00\x00" * w for _ in range(h))
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
                     + chunk(b"IDAT", zlib.compress(raw)) + chunk(b"IEND", b""))


class Tests(unittest.TestCase):
    def setUp(self):
        self.d = Path(tempfile.mkdtemp())

    def test_all_cells(self):
        p = self.d / "t.pixels.png"
        write_png(p, 48, 32)
        out = g.generate(p)
        self.assertEqual(out.name, "t.pixels.json")
        data = json.loads(out.read_text())
        self.assertEqual(list(data), ["AA", "AB", "AC", "BA", "BB", "BC"])
        for v in data.values():
            self.assertEqual(v, {"tags": [], "type": "solid"})

    def test_preserves_existing(self):
        p = self.d / "t.png"
        write_png(p, 48, 32)
        (self.d / "t.json").write_text(json.dumps({"AB": {"tags": ["lava"], "type": "solid"}}))
        data = json.loads(g.generate(p).read_text())
        self.assertEqual(data["AB"]["tags"], ["lava"])
        self.assertEqual(len(data), 6)

    def test_rejects_bad_size(self):
        p = self.d / "t.png"
        write_png(p, 50, 32)
        with self.assertRaisesRegex(ValueError, "multiple of 16"):
            g.generate(p)


if __name__ == "__main__":
    unittest.main()
