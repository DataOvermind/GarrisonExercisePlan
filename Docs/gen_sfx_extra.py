# -*- coding: utf-8 -*-
"""
补充音效：
  sfx_metal_bounce.wav  金属反弹（子弹被弹开）
  sfx_earth_tremor.wav  大地震颤（范围效果）

输出目录：Assets/_Project/Audio/SFX/Generated/
采样率 22050，16bit 单声道，与项目已有音效保持一致。
"""
import os
import wave
import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
AUD = os.path.join(ROOT, "Assets", "_Project", "Audio", "SFX", "Generated")
SR = 22050

rng = np.random.default_rng(20261215)


# ---------------------------------------------------------------- 工具
def lowpass(x, cutoff, sr=SR):
    """一阶 RC 低通，纯 numpy 循环实现"""
    rc = 1.0 / (2.0 * np.pi * max(cutoff, 1.0))
    dt = 1.0 / sr
    a = dt / (rc + dt)
    y = np.empty_like(x)
    prev = 0.0
    for i in range(len(x)):
        prev += a * (x[i] - prev)
        y[i] = prev
    return y


def normalize(sig, peak=0.92):
    m = np.max(np.abs(sig))
    if m < 1e-9:
        return sig
    return sig * (peak / m)


def fade_edges(sig, sr=SR, fin=0.002, fout=0.015):
    """首尾加短淡入淡出，避免爆音"""
    n = len(sig)
    a = max(1, int(fin * sr))
    b = max(1, int(fout * sr))
    sig = sig.copy()
    sig[:a] *= np.linspace(0.0, 1.0, a)
    sig[-b:] *= np.linspace(1.0, 0.0, b)
    return sig


def write_wav(name, sig, sr=SR):
    sig = fade_edges(sig, sr)
    sig = normalize(sig)
    rms = float(np.sqrt(np.mean(sig ** 2)))
    peak = float(np.max(np.abs(sig)))
    data = (np.clip(sig, -1.0, 1.0) * 32767).astype(np.int16)
    p = os.path.join(AUD, name)
    os.makedirs(AUD, exist_ok=True)
    with wave.open(p, "w") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(sr)
        w.writeframes(data.tobytes())
    print("wrote:", p, "%.2fs" % (len(sig) / sr),
          "peak=%.2f rms=%.3f" % (peak, rms))
    return p


# ---------------------------------------------------------------- 金属反弹
def metal_bounce(dur=0.45):
    n = int(SR * dur)
    t = np.arange(n) / SR
    sig = np.zeros(n)

    # 1) 金属泛音：用非整数倍频，听起来才像金属而不是音阶
    partials = [
        (1870.0, 1.00, 0.10),
        (2740.0, 0.65, 0.082),
        (3590.0, 0.45, 0.070),
        (4410.0, 0.30, 0.058),
        (5230.0, 0.20, 0.046),
    ]
    for f, a, d in partials:
        sig += a * np.sin(2.0 * np.pi * f * t) * np.exp(-t / d)

    # 2) 反弹下滑音：高频迅速下滑，形成"叮——咻"的感觉
    f0, f1 = 2600.0, 900.0
    f = f1 + (f0 - f1) * np.exp(-t / 0.12)
    ph = 2.0 * np.pi * np.cumsum(f) / SR
    sig += 0.45 * np.sin(ph) * np.exp(-t / 0.12)

    # 3) 起始撞击瞬态：很短的金属噪声（高通后只留高频）
    noise = rng.standard_normal(n) * np.exp(-t / 0.012)
    noise = noise - lowpass(noise, 1200)
    sig += 0.35 * noise

    # 4) 起音平滑，避免开头爆音
    sig *= np.clip(t / 0.002, 0.0, 1.0)
    return sig


# ---------------------------------------------------------------- 大地震颤
def earth_tremor(dur=2.2):
    n = int(SR * dur)
    t = np.arange(n) / SR

    # 1) 棕噪声低频隆隆
    white = rng.standard_normal(n)
    brown = np.cumsum(white)
    brown -= np.mean(brown)
    brown = lowpass(brown, 110.0)
    brown = brown / (np.max(np.abs(brown)) + 1e-9)

    # 2) 30~55Hz 的低频正弦，频率缓慢起伏（地鸣）
    f = 38.0 + 14.0 * np.sin(2.0 * np.pi * 0.7 * t)
    ph = 2.0 * np.pi * np.cumsum(f) / SR
    low = 0.55 * np.sin(ph)

    sig = 0.8 * brown + low

    # 3) 幅度包络：起 → 持续 → 落
    env_in = np.clip(t / 0.25, 0.0, 1.0)
    env_out = np.clip((dur - t) / 0.9, 0.0, 1.0)
    env = env_in * env_out
    sig *= env

    # 4) 8.5Hz 颤动，模拟持续震动
    sig *= 0.75 + 0.25 * np.sin(2.0 * np.pi * 8.5 * t)

    # 5) 中频碎裂噪声，增加"沙石滚落"质感
    crumble = rng.standard_normal(n)
    crumble = lowpass(crumble, 800.0) - lowpass(crumble, 120.0)
    sig += 0.12 * crumble * env

    return sig


# ---------------------------------------------------------------- 额外：旋转塔的齿轮声
def tower_spin(dur=1.2):
    n = int(SR * dur)
    t = np.arange(n) / SR
    sig = np.zeros(n)

    # 低频嗡鸣 + 周期性"咔哒"
    hum = 0.35 * np.sin(2.0 * np.pi * 120.0 * t)
    hum *= np.clip(t / 0.08, 0.0, 1.0) * np.clip((dur - t) / 0.35, 0.0, 1.0)

    tick_freq = 9.0
    phase = np.mod(t * tick_freq, 1.0)
    tick = np.exp(-phase / 0.06) * np.sin(2.0 * np.pi * 900.0 * t)
    tick *= np.clip((dur - t) / 0.2, 0.0, 1.0)

    sig = hum + 0.25 * tick
    return sig


if __name__ == "__main__":
    write_wav("sfx_metal_bounce.wav", metal_bounce())
    write_wav("sfx_earth_tremor.wav", earth_tremor())
    write_wav("sfx_tower_spin.wav", tower_spin())
