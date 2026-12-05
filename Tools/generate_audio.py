"""Membuat efek suara dan musik santai Back to Atoms lewat sintesis kode (bukan AI).

Jalankan: python Tools/generate_audio.py
Hasilnya ditulis ke Assets/Audio. File lama (knife, torch, blender, battery, discovered) tidak ditimpa.
"""
import wave
from pathlib import Path

import numpy as np

ROOT = Path(__file__).resolve().parents[1] / "Assets" / "Audio"
RATE = 22050
rng = np.random.default_rng(2026)


def t_axis(seconds):
    return np.arange(int(seconds * RATE)) / RATE


def env(t, attack=0.005, decay=0.2):
    a = np.clip(t / attack, 0, 1)
    return a * np.exp(-t / decay)


def save(name, signal, overwrite=True, peak=0.8):
    path = ROOT / (name + ".wav")
    if path.exists() and not overwrite:
        return
    signal = np.asarray(signal, dtype=np.float64)
    top = np.max(np.abs(signal)) or 1.0
    data = (signal / top * peak * 32767).astype("<i2")
    with wave.open(str(path), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(data.tobytes())


def lowpass(signal, strength=0.15):
    out = np.empty_like(signal)
    value = 0.0
    for i, x in enumerate(signal):
        value += strength * (x - value)
        out[i] = value
    return out


def tone(freq, t, shape="sine"):
    phase = 2 * np.pi * freq * t
    if shape == "triangle":
        return 2 / np.pi * np.arcsin(np.sin(phase))
    return np.sin(phase)


# ---------- Efek ----------
def soft():
    t = t_axis(0.12)
    return (tone(220, t) * 0.6 + lowpass(rng.uniform(-1, 1, t.size), 0.08)) * env(t, 0.002, 0.035)


def clink():
    t = t_axis(0.45)
    bell = sum(tone(f, t) * a for f, a in [(1760, 1), (2637, 0.6), (3520, 0.35), (4186, 0.2)])
    return bell * env(t, 0.001, 0.09)


def pop():
    t = t_axis(0.18)
    freq = 900 * np.exp(-t * 18) + 180
    return np.sin(2 * np.pi * np.cumsum(freq) / RATE) * env(t, 0.002, 0.05)


def bubble():
    t = t_axis(0.5)
    out = np.zeros_like(t)
    for start in (0.0, 0.11, 0.24, 0.33):
        s = t - start
        mask = s > 0
        freq = 500 + 900 * np.clip(s, 0, 1) * 6
        out[mask] += np.sin(2 * np.pi * np.cumsum(freq * mask) / RATE)[mask] * env(s[mask], 0.003, 0.04)
    return out


def sizzle():
    t = t_axis(0.9)
    noise = rng.uniform(-1, 1, t.size)
    hiss = noise - lowpass(noise, 0.3)
    crackle = (rng.uniform(0, 1, t.size) > 0.997) * rng.uniform(-1, 1, t.size) * 4
    return (hiss * 0.6 + crackle) * np.clip(t / 0.05, 0, 1) * np.clip((0.9 - t) / 0.3, 0, 1)


def chime():
    t = t_axis(0.9)
    notes = [(1318.5, 0.0), (1975.5, 0.08)]
    out = np.zeros_like(t)
    for f, start in notes:
        s = np.clip(t - start, 0, None)
        out += (tone(f, s) + 0.3 * tone(f * 2, s)) * env(s, 0.002, 0.25) * (t >= start)
    return out


def click():
    t = t_axis(0.06)
    return tone(1400, t, "triangle") * env(t, 0.001, 0.012)


def open_box():
    t = t_axis(0.5)
    noise = lowpass(rng.uniform(-1, 1, t.size), 0.05)
    thump = tone(110, t) * env(t, 0.004, 0.08)
    return noise * env(t, 0.02, 0.18) * 2.5 + thump


def whoosh():
    t = t_axis(0.45)
    noise = rng.uniform(-1, 1, t.size)
    cut = 0.02 + 0.25 * np.sin(np.pi * t / 0.45)
    out = np.empty_like(noise)
    value = 0.0
    for i, x in enumerate(noise):
        value += cut[i] * (x - value)
        out[i] = value
    return out * np.sin(np.pi * t / 0.45) ** 2


# ---------- Musik ----------
def music():
    """Lingkaran 4 akor yang santai, 76 bpm, 8 birama (sekitar 25 detik), bisa diulang tanpa jeda."""
    bpm = 76
    beat = 60 / bpm
    bars = 8
    t = t_axis(bars * 4 * beat)
    out = np.zeros_like(t)
    # Cmaj7 - Am7 - Fmaj7 - G6 (dua kali)
    chords = [[261.6, 329.6, 392.0, 493.9], [220.0, 261.6, 329.6, 392.0], [174.6, 220.0, 261.6, 329.6], [196.0, 246.9, 293.7, 329.6]]
    for bar in range(bars):
        chord = chords[bar % 4]
        start = bar * 4 * beat
        s = t - start
        mask = (s >= 0) & (s < 4 * beat + 1.5)
        pad_env = np.clip(s / 0.6, 0, 1) * np.clip((4 * beat + 1.2 - s) / 1.2, 0, 1)
        for f in chord:
            out[mask] += (tone(f / 2, s[mask], "triangle") * 0.16 + tone(f, s[mask]) * 0.05) * pad_env[mask]
        # Arpeggio lembut, seperti kalimba.
        pattern = [0, 2, 1, 3, 2, 1, 3, 2]
        for step, index in enumerate(pattern):
            n0 = start + step * beat / 2
            s2 = t - n0
            m2 = (s2 >= 0) & (s2 < 1.2)
            f = chord[index] * 2
            out[m2] += (tone(f, s2[m2]) + 0.25 * tone(f * 3, s2[m2])) * env(s2[m2], 0.004, 0.32) * 0.18
        # Bas sederhana di ketukan 1 dan 3.
        for k in (0, 2):
            n0 = start + k * beat
            s3 = t - n0
            m3 = (s3 >= 0) & (s3 < 1.0)
            out[m3] += tone(chord[0] / 2, s3[m3]) * env(s3[m3], 0.01, 0.35) * 0.35
    # Ujung lagu memudar ke awal supaya tidak terdengar patah saat diulang.
    fade = int(0.05 * RATE)
    out[:fade] *= np.linspace(0, 1, fade)
    out[-fade:] *= np.linspace(1, 0, fade)
    return lowpass(out, 0.35)


if __name__ == "__main__":
    ROOT.mkdir(parents=True, exist_ok=True)
    for name, build in [("soft", soft), ("clink", clink), ("pop", pop), ("bubble", bubble), ("sizzle", sizzle),
                        ("chime", chime), ("click", click), ("open", open_box), ("whoosh", whoosh)]:
        save(name, build())
    save("music", music(), peak=0.6)
    print("Audio selesai:", sorted(p.name for p in ROOT.glob("*.wav")))
