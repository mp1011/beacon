"""Throwaway prototype of the world heightmap generator. Writes PNG previews.
Y-down: sea level y=0, surface[x] is the y of the topmost ground tile."""
import math, random, struct, sys, zlib


def value_noise_1d(rng_seed, x, wavelength):
    # smooth 1D value noise: random values at lattice points, cosine-interpolated
    i = math.floor(x / wavelength)
    t = x / wavelength - i
    def v(k):
        return random.Random(rng_seed * 1_000_003 + k).uniform(-1, 1)
    a, b = v(i), v(i + 1)
    t = (1 - math.cos(t * math.pi)) / 2
    return a + (b - a) * t


def generate(c):
    rng = random.Random(c["seed"])
    w = c["width"]
    # 1. mountains: smooth bumps raised above the sea floor
    mountains = []
    for _ in range(c["mountainCount"]):
        mountains.append((rng.uniform(0, w),
                          rng.uniform(c["mountainWidthMin"], c["mountainWidthMax"]),
                          rng.uniform(c["mountainHeightMin"], c["mountainHeightMax"])))
    surface = []
    for x in range(w):
        lift = 0.0
        for cx, mw, mh in mountains:
            d = abs(x - cx) / (mw / 2)
            if d < 1:
                bump = (1 + math.cos(d * math.pi)) / 2          # 1 at peak, 0 at foot
                lift = max(lift, mh * bump ** c["peakSharpness"])
        # 2. roughness: octaves of noise
        n, amp, wl = 0.0, c["roughnessAmplitude"], c["roughnessWavelength"]
        for o in range(c["roughnessOctaves"]):
            n += amp * value_noise_1d(c["seed"] + o, x, wl)
            amp *= 0.5; wl /= 2
        y = c["seaFloorY"] - lift + n
        surface.append(round(min(max(y, c["minSurfaceY"]), c["maxSurfaceY"])))
    # 3. walkability: limit the step between neighbouring columns
    s = c["maxStep"]
    if s > 0:
        for _ in range(2):  # forward and back passes
            for x in range(1, w):
                surface[x] = max(min(surface[x], surface[x-1] + s), surface[x-1] - s)
            for x in range(w - 2, -1, -1):
                surface[x] = max(min(surface[x], surface[x+1] + s), surface[x+1] - s)
    return surface


def render(c, surface, path, scale=1):
    top, bottom, w = c["topY"], c["bottomY"], c["width"]
    h = bottom - top
    rows = []
    for y in range(top, bottom):
        row = bytearray([0])
        for x in range(w):
            if y >= surface[x]:
                px = (110, 84, 52)        # ground AA
            elif y >= 0:
                px = (40, 90, 170)        # water AC
            else:
                px = (205, 225, 245)      # empty
            if y == 0 and px[0] == 205: px = (150, 150, 150)
            row += bytes(px)
        rows.append(bytes(row))
    raw = b"".join(rows)
    def chunk(t, d):
        return struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2, 0, 0, 0)) \
        + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    open(path, "wb").write(png)


BASE = dict(seed=1, width=2048, topY=-320, bottomY=128,
            minSurfaceY=-300, maxSurfaceY=96, seaFloorY=60,
            mountainCount=10, mountainWidthMin=80, mountainWidthMax=500,
            mountainHeightMin=40, mountainHeightMax=320, peakSharpness=1.0,
            roughnessAmplitude=10, roughnessWavelength=64, roughnessOctaves=3,
            maxStep=4)

if __name__ == "__main__":
    out = sys.argv[1]
    variants = {
        "a_default": {},
        "b_seed2": dict(seed=2),
        "c_sharp_rough": dict(peakSharpness=2.0, roughnessAmplitude=20),
        "d_no_step_limit": dict(maxStep=0, roughnessAmplitude=20),
    }
    for name, delta in variants.items():
        c = dict(BASE, **delta)
        render(c, generate(c), f"{out}/{name}.png")
        print(name)
