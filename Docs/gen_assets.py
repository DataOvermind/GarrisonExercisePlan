# -*- coding: utf-8 -*-
"""生成《卫戍演习计划》极简风格素材：地块 / 敌人 / 塔 / UI / 特效 / 音效 + 预览图"""
import os
import math
import wave
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated")
AUD = os.path.join(ROOT, "Assets", "_Project", "Audio", "SFX", "Generated")
for sub in ("Tiles", "Enemies", "Towers", "UI", "FX"):
    os.makedirs(os.path.join(ART, sub), exist_ok=True)
os.makedirs(AUD, exist_ok=True)

SS = 4  # 超采样倍数

BG = (11, 14, 19, 255)
PANEL = (20, 26, 34, 255)
LINE = (42, 52, 65, 255)
TEXT = (230, 237, 243, 255)
DIM = (71, 85, 105, 255)
FIRE = (255, 107, 74, 255)
ICE = (79, 195, 247, 255)
CANNON = (148, 163, 184, 255)
BOLT = (250, 204, 21, 255)
RED = (239, 68, 68, 255)
GREEN = (34, 197, 94, 255)
GOLD = (242, 193, 78, 255)
PURPLE = (167, 139, 250, 255)


def C(w=64, h=64):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def out(img, w=None, h=None):
    return img.resize((w or img.width // SS, h or img.height // SS), Image.LANCZOS)


def save(img, *parts):
    p = os.path.join(ART, *parts)
    img.save(p)
    return p


# ------------------------------------------------------------------ 地块
def tile_base(fill, border, extra=None):
    img = C()
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([1 * SS, 1 * SS, 63 * SS, 63 * SS], radius=3 * SS,
                        fill=fill, outline=border, width=max(1, int(1.4 * SS)))
    if extra:
        extra(d)
    return out(img)


def _dots(d, color, r=1.6):
    for dx, dy in ((0, -6), (6, 0), (0, 6), (-6, 0)):
        d.ellipse([(32 + dx - r) * SS, (32 + dy - r) * SS,
                   (32 + dx + r) * SS, (32 + dy + r) * SS], fill=color)


def _plus(d, color):
    w = max(1, int(1.6 * SS))
    d.line([20 * SS, 32 * SS, 44 * SS, 32 * SS], fill=color, width=w)
    d.line([32 * SS, 20 * SS, 32 * SS, 44 * SS], fill=color, width=w)


def _hatch(d, color):
    step = 8 * SS
    for i in range(-64, 128, 8):
        d.line([(i) * SS, 0, (i + 64) * SS, 64 * SS], fill=color, width=max(1, int(0.8 * SS)))


def _arrow(d, color):
    for k in (0, 1):
        x = (22 + k * 10) * SS
        d.polygon([(x, 24 * SS), (x + 10 * SS, 32 * SS), (x, 40 * SS)], fill=color)


def _shield(d, color):
    d.polygon([(32 * SS, 18 * SS), (46 * SS, 25 * SS), (44 * SS, 40 * SS),
               (32 * SS, 47 * SS), (20 * SS, 40 * SS), (18 * SS, 25 * SS)],
              outline=color, width=max(1, int(1.6 * SS)))


def _dashed(d, color):
    w = max(1, int(1.2 * SS))
    dash, gap = 6 * SS, 4 * SS
    x, y0, y1 = 3 * SS, 3 * SS, 61 * SS
    while x < 61 * SS:
        d.line([x, y0, min(x + dash, 61 * SS), y0], fill=color, width=w)
        d.line([x, y1, min(x + dash, 61 * SS), y1], fill=color, width=w)
        x += dash + gap
    y = y0
    while y < 61 * SS:
        d.line([3 * SS, y, 3 * SS, min(y + dash, 61 * SS)], fill=color, width=w)
        d.line([61 * SS, y, 61 * SS, min(y + dash, 61 * SS)], fill=color, width=w)
        y += dash + gap


TILES = {
    "tile_ground": ((20, 26, 34, 255), (32, 41, 53, 255), None),
    "tile_path": ((30, 39, 51, 255), (58, 74, 94, 255), lambda d: _dots(d, (128, 150, 178, 255))),
    "tile_build": ((18, 26, 22, 255), (34, 120, 78, 255), lambda d: (_dashed(d, (45, 110, 80, 255)), _plus(d, (52, 140, 96, 200)))),
    "tile_block": ((22, 25, 30, 255), (38, 44, 54, 255), lambda d: _hatch(d, (33, 38, 46, 255))),
    "tile_spawn": ((26, 16, 18, 255), (127, 29, 29, 255), lambda d: _arrow(d, (200, 60, 60, 255))),
    "tile_base": ((15, 26, 20, 255), (31, 122, 77, 255), lambda d: _shield(d, (52, 160, 100, 255))),
}

# ------------------------------------------------------------------ 敌人
def enemy_base(fill, outline, shape, inner=None):
    img = C()
    d = ImageDraw.Draw(img)
    w = max(1, int(2 * SS))
    if shape == "square":
        d.rounded_rectangle([16 * SS, 16 * SS, 48 * SS, 48 * SS], radius=5 * SS, fill=fill, outline=outline, width=w)
    elif shape == "diamond":
        d.polygon([(32 * SS, 13 * SS), (51 * SS, 32 * SS), (32 * SS, 51 * SS), (13 * SS, 32 * SS)],
                  fill=fill, outline=outline, width=w)
    elif shape == "octagon":
        pts = [(32 + 20 * math.cos(math.radians(a)), 32 + 20 * math.sin(math.radians(a)))
               for a in range(22, 360, 45)]
        d.polygon([(x * SS, y * SS) for x, y in pts], fill=fill, outline=outline, width=w)
    elif shape == "circle":
        d.ellipse([12 * SS, 12 * SS, 52 * SS, 52 * SS], fill=fill, outline=outline, width=w)
        d.ellipse([19 * SS, 19 * SS, 45 * SS, 45 * SS], outline=outline, width=max(1, int(1.5 * SS)))
    if inner:
        d.rounded_rectangle([27 * SS, 27 * SS, 37 * SS, 37 * SS], radius=2 * SS, fill=inner)
    return out(img)


ENEMIES = {
    "enemy_grunt": ((239, 68, 68, 255), (127, 29, 29, 255), "square", (250, 160, 160, 220)),
    "enemy_runner": ((245, 158, 11, 255), (120, 70, 10, 255), "diamond", (253, 224, 150, 230)),
    "enemy_tank": ((139, 92, 246, 255), (60, 40, 110, 255), "octagon", (206, 190, 255, 200)),
    "enemy_boss": ((220, 38, 38, 255), (90, 15, 15, 255), "circle", (255, 190, 190, 220)),
}

# ------------------------------------------------------------------ 塔
ELEM = {"fire": FIRE, "ice": ICE, "cannon": CANNON, "bolt": BOLT}


def draw_glyph(d, kind, col, cy=30):
    w = max(1, int(1.8 * SS))
    if kind == "fire":
        d.polygon([(32 * SS, (cy - 11) * SS), (39 * SS, (cy + 1) * SS), (36 * SS, (cy + 8) * SS),
                   (32 * SS, (cy + 11) * SS), (28 * SS, (cy + 8) * SS), (25 * SS, (cy + 1) * SS)],
                  fill=col)
    elif kind == "ice":
        for a in range(0, 180, 30):
            r = 11 * SS
            dx, dy = r * math.cos(math.radians(a)), r * math.sin(math.radians(a))
            d.line([(32 * SS - dx, cy * SS - dy), (32 * SS + dx, cy * SS + dy)], fill=col, width=w)
    elif kind == "cannon":
        d.rectangle([36 * SS, (cy - 4) * SS, 47 * SS, (cy + 4) * SS], fill=col)
        d.ellipse([22 * SS, (cy - 9) * SS, 40 * SS, (cy + 9) * SS], fill=col)
        d.ellipse([27 * SS, (cy - 4) * SS, 35 * SS, (cy + 4) * SS], fill=(19, 26, 35, 255))
    elif kind == "bolt":
        d.polygon([(36 * SS, (cy - 12) * SS), (27 * SS, (cy + 1) * SS), (32 * SS, (cy + 1) * SS),
                   (28 * SS, (cy + 12) * SS), (38 * SS, (cy - 2) * SS), (33 * SS, (cy - 2) * SS)],
                  fill=col)


def tower(kind, level):
    img = C()
    d = ImageDraw.Draw(img)
    cx, cy = 32 * SS, 32 * SS
    col = ELEM[kind]
    r = 26 * SS
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(19, 26, 35, 255),
              outline=col, width=max(1, int((1.6 + 0.5 * level) * SS)))
    if level >= 2:
        rr = 21 * SS
        d.ellipse([cx - rr, cy - rr, cx + rr, cy + rr], outline=(col[0], col[1], col[2], 80),
                  width=max(1, int(1 * SS)))
    draw_glyph(d, kind, col)
    for i in range(level):
        x = cx + (i - (level - 1) / 2) * 8 * SS
        d.rectangle([x - 2.5 * SS, 49 * SS, x + 2.5 * SS, 54 * SS], fill=col)
    return out(img)


# ------------------------------------------------------------------ UI
def ui_panel(w=96, h=96, fill=PANEL, border=LINE, radius=10, pad=2):
    img = C(w, h)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([pad * SS, pad * SS, (w - pad) * SS, (h - pad) * SS], radius=radius * SS,
                        fill=fill, outline=border, width=max(1, int(1.4 * SS)))
    return img


def ui_card():
    img = C(128, 176)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([2 * SS, 2 * SS, 126 * SS, 174 * SS], radius=8 * SS,
                        fill=(18, 24, 32, 255), outline=LINE, width=max(1, int(1.6 * SS)))
    d.rounded_rectangle([8 * SS, 8 * SS, 120 * SS, 88 * SS], radius=5 * SS,
                        fill=(13, 18, 25, 255), outline=(36, 45, 58, 255), width=max(1, int(1 * SS)))
    d.line([12 * SS, 100 * SS, 116 * SS, 100 * SS], fill=(36, 45, 58, 255), width=max(1, int(1 * SS)))
    for k in range(3):
        d.rounded_rectangle([12 * SS, (108 + k * 18) * SS, 116 * SS, (118 + k * 18) * SS], radius=2 * SS,
                            fill=(26, 33, 43, 255))
    return img


def icon_coin():
    img = C()
    d = ImageDraw.Draw(img)
    d.ellipse([10 * SS, 10 * SS, 54 * SS, 54 * SS], fill=(120, 92, 30, 255), outline=GOLD,
              width=max(1, int(2 * SS)))
    d.ellipse([18 * SS, 18 * SS, 46 * SS, 46 * SS], outline=(255, 226, 150, 180), width=max(1, int(1.2 * SS)))
    d.rectangle([30 * SS, 24 * SS, 34 * SS, 40 * SS], fill=(255, 226, 150, 230))
    return out(img)


def icon_hp():
    img = C()
    d = ImageDraw.Draw(img)
    d.polygon([(32 * SS, 12 * SS), (52 * SS, 22 * SS), (49 * SS, 44 * SS),
               (32 * SS, 54 * SS), (15 * SS, 44 * SS), (12 * SS, 22 * SS)],
              fill=(14, 40, 26, 255), outline=GREEN, width=max(1, int(2 * SS)))
    d.line([32 * SS, 20 * SS, 32 * SS, 44 * SS], fill=GREEN, width=max(1, int(2 * SS)))
    d.line([22 * SS, 32 * SS, 42 * SS, 32 * SS], fill=GREEN, width=max(1, int(2 * SS)))
    return out(img)


def bar(w, h, fill, border=None):
    img = Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([0, 0, w * SS - 1, h * SS - 1], radius=(h // 2) * SS, fill=fill,
                        outline=border, width=max(1, int(1 * SS)) if border else 0)
    return img


# ------------------------------------------------------------------ 特效
def fx_frame(kind, t, n=6):
    img = C()
    d = ImageDraw.Draw(img)
    p = t / (n - 1)
    cx = cy = 32 * SS
    if kind == "hit":
        fade = int(255 * (1 - p) ** 1.4)
        col = (255, 235, 200, fade)
        for k in range(8):
            a = math.radians(k * 45 + 22)
            r0, r1 = (4 + 4 * p) * SS, (10 + 20 * p) * SS
            d.line([cx + r0 * math.cos(a), cy + r0 * math.sin(a),
                    cx + r1 * math.cos(a), cy + r1 * math.sin(a)],
                   fill=col, width=max(1, int((3 - 2 * p) * SS)))
    elif kind == "ring":
        fade = int(220 * (1 - p) ** 1.2)
        r = (6 + 22 * p) * SS
        d.ellipse([cx - r, cy - r, cx + r, cy + r],
                  outline=(140, 220, 255, fade), width=max(1, int((4 - 3 * p) * SS)))
    elif kind == "boom":
        fade = int(230 * (1 - p) ** 1.6)
        r = (4 + 24 * p) * SS
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(255, 140, 80, fade))
        r2 = (8 + 26 * p) * SS
        d.ellipse([cx - r2, cy - r2, cx + r2, cy + r2],
                  outline=(255, 210, 150, int(fade * 0.7)), width=max(1, int(2 * SS)))
    return out(img)


def strip(kind, n=6):
    s = Image.new("RGBA", (64 * n, 64), (0, 0, 0, 0))
    for t in range(n):
        s.paste(fx_frame(kind, t, n), (64 * t, 0))
    return s


# ------------------------------------------------------------------ 生成
made = []

for name, (fill, border, extra) in TILES.items():
    made.append(save(tile_base(fill, border, extra), "Tiles", name + ".png"))

for name, (fill, ol, shape, inner) in ENEMIES.items():
    made.append(save(enemy_base(fill, ol, shape, inner), "Enemies", name + ".png"))

for kind in ELEM:
    for lv in (1, 2, 3):
        made.append(save(tower(kind, lv), "Towers", "tower_%s_l%d.png" % (kind, lv)))

made.append(save(out(ui_panel()), "UI", "ui_panel.png"))
made.append(save(out(ui_panel(96, 96, (27, 36, 48, 255), (58, 74, 94, 255), 8)), "UI", "ui_button.png"))
made.append(save(out(ui_panel(96, 96, (30, 41, 55, 255), (79, 195, 247, 255), 8)), "UI", "ui_button_hl.png"))
made.append(save(out(ui_card()), "UI", "ui_card_frame.png"))
made.append(save(icon_coin(), "UI", "icon_coin.png"))
made.append(save(icon_hp(), "UI", "icon_hp.png"))
made.append(save(out(bar(128, 16, (26, 33, 43, 255), (45, 55, 68, 255)), 128, 16), "UI", "bar_bg.png"))
made.append(save(out(bar(128, 16, (34, 197, 94, 255), None), 128, 16), "UI", "bar_fill_green.png"))
made.append(save(out(bar(128, 16, (239, 68, 68, 255), None), 128, 16), "UI", "bar_fill_red.png"))

for kind in ("hit", "ring", "boom"):
    s = strip(kind)
    p = os.path.join(ART, "FX", "fx_%s.png" % kind)
    s.save(p)
    made.append(p)

# ------------------------------------------------------------------ 音效
SR = 22050


def write_wav(name, sig):
    sig = np.clip(sig, -1, 1)
    data = (sig * 32767).astype(np.int16)
    p = os.path.join(AUD, name)
    with wave.open(p, "w") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(data.tobytes())
    return p


def env(n, a=0.005, d=0.6):
    t = np.linspace(0, 1, n)
    atk = np.clip(t / max(a, 1e-6), 0, 1)
    return atk * np.exp(-t / max(d, 1e-6))


def tone(freq, dur, kind="sine", decay=0.5, vol=0.5):
    n = int(SR * dur)
    t = np.arange(n) / SR
    if kind == "sine":
        s = np.sin(2 * np.pi * freq * t)
    elif kind == "square":
        s = np.sign(np.sin(2 * np.pi * freq * t))
    else:
        s = np.sin(2 * np.pi * freq * t) + 0.5 * np.sin(2 * np.pi * freq * 2 * t)
    return s * env(n, 0.004, decay) * vol


def sweep(f0, f1, dur, vol=0.5):
    n = int(SR * dur)
    t = np.arange(n) / SR
    f = np.linspace(f0, f1, n)
    ph = 2 * np.pi * np.cumsum(f) / SR
    return np.sin(ph) * env(n, 0.004, 0.5) * vol


def sfx():
    write_wav("sfx_shoot.wav", tone(880, 0.07, "square", 0.12, 0.35))
    write_wav("sfx_hit.wav", sweep(1200, 300, 0.08, 0.4))
    write_wav("sfx_place.wav", sweep(320, 660, 0.14, 0.45))
    write_wav("sfx_upgrade.wav", np.concatenate([tone(523, 0.09, "sine", 0.3, 0.4),
                                                 tone(659, 0.09, "sine", 0.3, 0.4),
                                                 tone(784, 0.16, "sine", 0.45, 0.45)]))
    write_wav("sfx_coin.wav", np.concatenate([tone(1046, 0.05, "square", 0.1, 0.3),
                                              tone(1318, 0.09, "square", 0.15, 0.3)]))
    write_wav("sfx_lose.wav", sweep(420, 130, 0.75, 0.5))
    write_wav("sfx_win.wav", np.concatenate([tone(523, 0.12, "sine", 0.4, 0.4),
                                             tone(659, 0.12, "sine", 0.4, 0.4),
                                             tone(784, 0.12, "sine", 0.4, 0.4),
                                             tone(1046, 0.35, "sine", 0.6, 0.45)]))


sfx()
print("art files:", len(made))

# ------------------------------------------------------------------ 预览图
def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


W, H = 1480, 1180
sheet = Image.new("RGBA", (W, H), (10, 13, 18, 255))
d = ImageDraw.Draw(sheet)
f_title = load_font(30, True)
f_sec = load_font(19, True)
f_lab = load_font(12)

d.text((48, 34), "极简塔防 · 素材包预览", font=f_title, fill=(230, 237, 243, 255))
d.text((48, 76), "64×64 基准尺寸 / PPU 64 / Point 过滤 / 原创绘制，非原作文件", font=f_lab, fill=(120, 132, 148, 255))

y = 120


def section(title):
    global y
    d.line([48, y + 26, W - 48, y + 26], fill=(38, 48, 60, 255), width=1)
    d.text((48, y), title, font=f_sec, fill=(79, 195, 247, 255))
    y += 44


def row(items, size, gap=18):
    global y
    x = 48
    for img_path, label in items:
        im = Image.open(img_path).convert("RGBA")
        im = im.resize((size, size) if im.width == im.height else (int(im.width * size / im.height), size), Image.LANCZOS)
        sheet.alpha_composite(im, (x, y))
        d.text((x, y + size + 8), label, font=f_lab, fill=(160, 172, 186, 255))
        x += im.width + gap
    y += size + 40


section("地块 Tiles  · 64×64")
row([(os.path.join(ART, "Tiles", n + ".png"), n.replace("tile_", "")) for n in TILES], 128)

section("敌人 Enemies  · 64×64")
row([(os.path.join(ART, "Enemies", n + ".png"), n.replace("enemy_", "")) for n in ENEMIES], 128)

section("防御塔 Towers  · 64×64  · 1→3 级")
items = []
for kind in ELEM:
    for lv in (1, 2, 3):
        items.append((os.path.join(ART, "Towers", "tower_%s_l%d.png" % (kind, lv)), "%s L%d" % (kind, lv)))
row(items, 96, 12)

section("界面 UI")
row([(os.path.join(ART, "UI", n), n.replace(".png", "").replace("ui_", "").replace("icon_", ""))
     for n in ("ui_panel.png", "ui_button.png", "ui_button_hl.png", "ui_card_frame.png",
               "icon_coin.png", "icon_hp.png")], 96)

section("血条 Bars  · 128×16")
row([(os.path.join(ART, "UI", n), n.replace(".png", "")) for n in
     ("bar_bg.png", "bar_fill_green.png", "bar_fill_red.png")], 32)

section("特效 FX  · 6 帧横向序列  · 64×64 / 帧")
x = 48
for kind in ("hit", "ring", "boom"):
    p = os.path.join(ART, "FX", "fx_%s.png" % kind)
    im = Image.open(p).convert("RGBA")
    im = im.resize((int(im.width * 80 / im.height), 80), Image.LANCZOS)
    sheet.alpha_composite(im, (x, y))
    d.text((x, y + 88), kind, font=f_lab, fill=(160, 172, 186, 255))
    x += im.width + 24
y += 130

sheet.convert("RGB").save(os.path.join(ART, "_预览_contact_sheet.png"), quality=95)
print("sheet ok")
