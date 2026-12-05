"""Create original short UI/gameplay sounds using only Python's standard library."""
import math
import random
import struct
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Audio"
ROOT.mkdir(parents=True, exist_ok=True)
RATE = 22050


def save(name, seconds, sample):
    rng = random.Random(2026)
    frames = []
    count = int(seconds * RATE)
    for index in range(count):
        time = index / RATE
        value = max(-1, min(1, sample(time, seconds, rng)))
        frames.append(struct.pack("<h", int(value * 19000)))
    with wave.open(str(ROOT / (name + ".wav")), "wb") as sound:
        sound.setnchannels(1)
        sound.setsampwidth(2)
        sound.setframerate(RATE)
        sound.writeframes(b"".join(frames))


def envelope(time, seconds, attack=0.01):
    return min(1, time / attack) * max(0, 1 - time / seconds) ** 1.7


save("knife", .19, lambda t, d, r: envelope(t, d, .003) * (.35 * math.sin(2 * math.pi * (960 - 600 * t / d) * t) + .27 * r.uniform(-1, 1)))
save("blender", .55, lambda t, d, r: envelope(t, d, .035) * (.34 * math.sin(2 * math.pi * (84 + 60 * t / d) * t) + .2 * math.sin(2 * math.pi * 210 * t) + .1 * r.uniform(-1, 1)))
save("torch", .44, lambda t, d, r: envelope(t, d, .022) * (.2 * math.sin(2 * math.pi * 180 * t) + .32 * r.uniform(-1, 1)))
save("battery", .3, lambda t, d, r: envelope(t, d, .005) * (.24 * math.sin(2 * math.pi * (350 + 780 * t / d) * t) + .12 * math.sin(2 * math.pi * 60 * t)))
save("discovered", .75, lambda t, d, r: envelope(t, d, .015) * sum(.18 * math.sin(2 * math.pi * frequency * t) for frequency in (523, 659, 784, 1047)))
