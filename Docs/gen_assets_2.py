# -*- coding: utf-8 -*-
"""生成：生成点 / 怪物 / 子弹 / 升级特效"""
import os
import math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated")
for sub in ("Spawn", "Monster", "Bullet", "FX"):
    os.makedirs(os.path.join(ART, sub), exist_ok=True)

SS = 4

RED = (239, 68, 68, 255)
DEEP_RED = (127, 29, 29, 255)
ORANGE = (245, 158, 11, 255)
PURPLE = (167, 139, 250, 255)
CYAN = (79, 195, 247, 255)
STEEL = (148, 163, 184, 255)
GOLD = (250, 204, 21, 255)
GREEN = (34, 197, 94, 255)
MAGENTA = (236, 72, 153, 255)
WHITE = (240, 245, 250, 255)


def C(w=64, h=64):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def out(img, w=None, h=None):
    return img.resize((w or img.width // SS, h or img.height // SS), Image.LANCZOS)


def save(img, sub, name):
    p = os.path.join(ART, sub, name + ".png")
    img.save(p)
    return p


# ------------------------------------------------------------------ 生成点
def portal(angle=0.0):
    img = C()
    d = ImageDraw.Draw(img)
    cx = cy = 32 * SS
    r = 27 * SS

    # 外圈：12 段虚线环
    for k in range(12):
        a0 = k * 30 + angle
        d.arc([cx - r, cy - r, cx + r, cy + r], a0, a0 + 20,
              fill=(239, 68, 68, 230), width=max(1, int(2.5 * SS)))

    # 中圈：暗红实线
    r2 = 18 * SS
    d.ellipse([cx - r2, cy - r2, cx + r2, cy + r2],
              outline=(120, 26, 26, 255), width=max(1, int(2 * SS)))

    # 四个向内箭头
    for base in (0, 90, 180, 270):
        rad = math.radians(base + angle)
        x0 = cx + math.cos(rad) * 23 * SS
        y0 = cy + math.sin(rad) * 23 * SS
        x1 = cx + math.cos(rad) * 15 * SS
        y1 = cy + math.sin(rad) * 15 * SS
        d.line([x0, y0, x1, y1], fill=(255, 130, 120, 200), width=max(1, int(2.5 * SS)))

    # 核心
    r3 = 7 * SS
    d.ellipse([cx - r3, cy - r3, cx + r3, cy + r3], fill=(255, 170, 160, 255))
    r4 = 3.5 * SS
    d.ellipse([cx - r4, cy - r4, cx + r4, cy + r4], fill=(255, 245, 240, 255))
    return out(img)


# ------------------------------------------------------------------ 怪物
def monster(kind, fill, edge, inner):
    img = C()
    d = ImageDraw.Draw(img)
    w = max(1, int(2 * SS))
    cx = cy = 32 * SS

    if kind == "crawler":                       # 低矮六边形 + 两腿
        pts = [(12, 38), (20, 24), (44, 24), (52, 38), (44, 46), (20, 46)]
        d.polygon([(x * SS, y * SS) for x, y in pts], fill=fill, outline=edge, width=w)
        for x in (18, 46):
            d.line([x * SS, 46 * SS, x * SS, 53 * SS], fill=edge, width=w)
        d.rectangle([27 * SS, 30 * SS, 37 * SS, 40 * SS], fill=inner)

    elif kind == "brute":                       # 厚重方块 + 肩甲
        d.rounded_rectangle([14 * SS, 18 * SS, 50 * SS, 50 * SS], radius=5 * SS,
                            fill=fill, outline=edge, width=w)
        d.rectangle([8 * SS, 24 * SS, 15 * SS, 40 * SS], fill=fill, outline=edge, width=w)
        d.rectangle([49 * SS, 24 * SS, 56 * SS, 40 * SS], fill=fill, outline=edge, width=w)
        d.rectangle([26 * SS, 28 * SS, 38 * SS, 38 * SS], fill=inner)

    elif kind == "wisp":                        # 圆 + 锯齿尾
        r = 17 * SS
        d.ellipse([cx - r, cy - r - 2 * SS, cx + r, cy + r - 2 * SS],
                  fill=fill, outline=edge, width=w)
        for k in range(4):
            x = (22 + k * 6) * SS
            d.polygon([(x, 46 * SS), (x + 3 * SS, 54 * SS), (x + 6 * SS, 46 * SS)],
                      fill=fill, outline=edge)
        d.ellipse([27 * SS, 26 * SS, 37 * SS, 36 * SS], fill=inner)

    elif kind == "armor":                        # 六边形 + 竖条
        pts = [(32 + 20 * math.cos(math.radians(a)), 32 + 20 * math.sin(math.radians(a)))
               for a in range(0, 360, 60)]
        d.polygon([(x * SS, y * SS) for x, y in pts], fill=fill, outline=edge, width=w)
        d.rectangle([29 * SS, 20 * SS, 35 * SS, 44 * SS], fill=inner)
        d.line([18 * SS, 32 * SS, 46 * SS, 32 * SS], fill=edge, width=w)

    elif kind == "flyer":                        # 菱形 + 双翼
        d.polygon([(32 * SS, 14 * SS), (44 * SS, 34 * SS), (32 * SS, 50 * SS), (20 * SS, 34 * SS)],
                  fill=fill, outline=edge, width=w)
        d.polygon([(8 * SS, 22 * SS), (20 * SS, 28 * SS), (20 * SS, 38 * SS)],
                  fill=fill, outline=edge, width=w)
        d.polygon([(56 * SS, 22 * SS), (44 * SS, 28 * SS), (44 * SS, 38 * SS)],
                  fill=fill, outline=edge, width=w)
        d.rectangle([29 * SS, 28 * SS, 35 * SS, 36 * SS], fill=inner)

    elif kind == "elite":                        # 双环 + 中心方块
        r = 21 * SS
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=fill, outline=edge, width=w)
        r2 = 14 * SS
        d.ellipse([cx - r2, cy - r2, cx + r2, cy + r2], outline=inner, width=max(1, int(1.5 * SS)))
        d.rectangle([25 * SS, 25 * SS, 39 * SS, 39 * SS], fill=inner)
        for a in range(0, 360, 90):
            rad = math.radians(a + 45)
            d.line([cx + math.cos(rad) * 14 * SS, cy + math.sin(rad) * 14 * SS,
                    cx + math.cos(rad) * 21 * SS, cy + math.sin(rad) * 21 * SS],
                   fill=edge, width=w)

    return out(img)


# ------------------------------------------------------------------ 子弹
def bullet(kind, col):
    """统一朝上（0° 朝上），配合 rotation = Atan2 - 90"""
    img = C()
    d = ImageDraw.Draw(img)
    cx = 32 * SS

    if kind == "arrow":
        d.polygon([(cx, 10 * SS), (cx + 6 * SS, 30 * SS), (cx, 26 * SS), (cx - 6 * SS, 30 * SS)],
                  fill=col)
        d.rectangle([cx - 2 * SS, 26 * SS, cx + 2 * SS, 52 * SS], fill=(col[0], col[1], col[2], 120))
        d.line([cx, 14 * SS, cx, 48 * SS], fill=(255, 255, 255, 200), width=max(1, int(1 * SS)))

    elif kind == "shell":
        r = 10 * SS
        d.ellipse([cx - r, 26 * SS - r, cx + r, 26 * SS + r], fill=col,
                  outline=(20, 24, 30, 255), width=max(1, int(1.5 * SS)))
        d.ellipse([cx - 4 * SS, 21 * SS, cx + 1 * SS, 26 * SS], fill=(255, 255, 255, 190))
        d.rectangle([cx - 4 * SS, 36 * SS, cx + 4 * SS, 44 * SS], fill=(col[0], col[1], col[2], 110))

    elif kind == "shard":
        d.polygon([(cx, 12 * SS), (cx + 8 * SS, 32 * SS), (cx, 40 * SS), (cx - 8 * SS, 32 * SS)],
                  fill=col, outline=(255, 255, 255, 210), width=max(1, int(1 * SS)))
        d.line([cx, 16 * SS, cx, 38 * SS], fill=(255, 255, 255, 150), width=max(1, int(1 * SS)))

    elif kind == "bolt":
        d.polygon([(cx + 6 * SS, 12 * SS), (cx - 6 * SS, 30 * SS), (cx, 30 * SS),
                   (cx - 6 * SS, 48 * SS), (cx + 7 * SS, 27 * SS), (cx + 1 * SS, 27 * SS)],
                  fill=col)
        d.line([cx + 2 * SS, 14 * SS, cx - 4 * SS, 44 * SS], fill=(255, 255, 255, 170),
               width=max(1, int(1 * SS)))

    elif kind == "orb":
        r = 11 * SS
        d.ellipse([cx - r, 32 * SS - r, cx + r, 32 * SS + r],
                  fill=(col[0], col[1], col[2], 90))
        r2 = 7 * SS
        d.ellipse([cx - r2, 32 * SS - r2, cx + r2, 32 * SS + r2], fill=col)
        r3 = 3.5 * SS
        d.ellipse([cx - r3, 32 * SS - r3, cx + r3, 32 * SS + r3], fill=(255, 255, 255, 230))

    return out(img)


# ------------------------------------------------------------------ 特效
def fx_upgrade_frame(t, n=8):
    img = C()
    d = ImageDraw.Draw(img)
    cx = cy = 32 * SS
    p = t / (n - 1)

    # 扩散双环
    for i, (r0, r1, c) in enumerate([(6, 30, (250, 204, 21)), (3, 22, (255, 255, 255))]):
        r = (r0 + (r1 - r0) * p) * SS
        a = int(230 * (1 - p) ** 1.2)
        d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=c + (a,), width=max(1, int((3 - 2 * p) * SS)))

    # 上升粒子
    for k in range(6):
        a0 = k * 60
        rad = math.radians(a0)
        base_r = (10 + 14 * p) * SS
        x = cx + math.cos(rad) * base_r
        y = cy + math.sin(rad) * base_r - p * 12 * SS
        size = (3 - 2 * p) * SS
        a = int(255 * (1 - p))
        d.ellipse([x - size, y - size, x + size, y + size], fill=(250, 220, 120, a))

    # 中心闪光
    if p < 0.5:
        r = (10 - 10 * p) * SS
        d.ellipse([cx - r, cy - r, cx + r, cy + r],
                  fill=(255, 245, 200, int(255 * (1 - p * 2))))
    return out(img)


def fx_spawn_frame(t, n=6):
    img = C()
    d = ImageDraw.Draw(img)
    cx = cy = 32 * SS
    p = t / (n - 1)

    r = (4 + 26 * p) * SS
    a = int(240 * (1 - p) ** 1.5)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(239, 68, 68, int(a * 0.35)))
    d.ellipse([cx - r, cy - r, cx + r, cy + r], outline=(255, 140, 130, a),
              width=max(1, int((3 - 2 * p) * SS)))

    for k in range(8):
        rad = math.radians(k * 45)
        r0 = (8 + 10 * p) * SS
        r1 = (8 + 22 * p) * SS
        d.line([cx + math.cos(rad) * r0, cy + math.sin(rad) * r0,
                cx + math.cos(rad) * r1, cy + math.sin(rad) * r1],
               fill=(255, 180, 170, a), width=max(1, int(2 * SS)))
    return out(img)


def strip(fn, n):
    s = Image.new("RGBA", (64 * n, 64), (0, 0, 0, 0))
    for t in range(n):
        s.paste(fn(t, n), (64 * t, 0))
    return s


# ------------------------------------------------------------------ 生成
made = []
made.append(save(portal(0), "Spawn", "portal_spawn"))
made.append(save(portal(15), "Spawn", "portal_spawn_b"))

mons = [
    ("mon_crawler", (239, 68, 68, 255), (110, 26, 26, 255), (255, 170, 160, 230)),
    ("mon_brute", (139, 92, 246, 255), (58, 36, 110, 255), (210, 195, 255, 220)),
    ("mon_wisp", (79, 195, 247, 255), (26, 78, 110, 255), (200, 240, 255, 220)),
    ("mon_armor", (148, 163, 184, 255), (60, 70, 84, 255), (215, 225, 238, 220)),
    ("mon_flyer", (245, 158, 11, 255), (120, 70, 10, 255), (255, 225, 160, 230)),
    ("mon_elite", (236, 72, 153, 255), (110, 20, 70, 255), (255, 200, 230, 220)),
]
for name, fill, edge, inner in mons:
    made.append(save(monster(name.replace("mon_", ""), fill, edge, inner), "Monster", name))

bullets = [
    ("bullet_arrow", (240, 245, 250, 255)),
    ("bullet_shell", (148, 163, 184, 255)),
    ("bullet_shard", (79, 195, 247, 255)),
    ("bullet_bolt", (250, 204, 21, 255)),
    ("bullet_orb", (167, 139, 250, 255)),
]
for name, col in bullets:
    made.append(save(bullet(name.replace("bullet_", ""), col), "Bullet", name))

up = strip(fx_upgrade_frame, 8)
up.save(os.path.join(ART, "FX", "fx_upgrade.png"))
made.append(os.path.join(ART, "FX", "fx_upgrade.png"))

sp = strip(fx_spawn_frame, 6)
sp.save(os.path.join(ART, "FX", "fx_spawn.png"))
made.append(os.path.join(ART, "FX", "fx_spawn.png"))

print("files:", len(made))

# ------------------------------------------------------------------ 预览图
def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


W, H = 1400, 1080
sheet = Image.new("RGBA", (W, H), (10, 13, 18, 255))
d = ImageDraw.Draw(sheet)
f_title = load_font(28, True)
f_sec = load_font(18, True)
f_lab = load_font(12)

d.text((44, 30), "新增素材：生成点 / 怪物 / 子弹 / 升级特效", font=f_title, fill=(230, 237, 243, 255))
d.text((44, 68), "64×64 基准 / PPU 64 / Point 过滤 / 纯几何绘制", font=f_lab, fill=(120, 132, 148, 255))

y = 110


def section(title):
    global y
    d.line([44, y + 24, W - 44, y + 24], fill=(38, 48, 60, 255), width=1)
    d.text((44, y), title, font=f_sec, fill=(79, 195, 247, 255))
    y += 40


def row(items, size, gap=16):
    global y
    x = 44
    for path, label in items:
        im = Image.open(path).convert("RGBA")
        im = im.resize((int(im.width * size / im.height), size), Image.LANCZOS)
        sheet.alpha_composite(im, (x, y))
        d.text((x, y + size + 6), label, font=f_lab, fill=(160, 172, 186, 255))
        x += im.width + gap
    y += size + 34


section("生成点 Spawn")
row([(os.path.join(ART, "Spawn", "portal_spawn.png"), "portal_spawn"),
     (os.path.join(ART, "Spawn", "portal_spawn_b.png"), "portal_spawn_b（旋转帧）")], 120)

section("怪物 Monster")
row([(os.path.join(ART, "Monster", n + ".png"), n.replace("mon_", "")) for n, _, _, _ in mons], 110)

section("子弹 Bullet  · 朝上绘制")
row([(os.path.join(ART, "Bullet", n + ".png"), n.replace("bullet_", "")) for n, _ in bullets], 96)

section("特效 FX")
row([(os.path.join(ART, "FX", "fx_upgrade.png"), "fx_upgrade 8帧"),
     (os.path.join(ART, "FX", "fx_spawn.png"), "fx_spawn 6帧")], 72)

sheet.convert("RGB").save(os.path.join(ART, "_预览_新增素材.png"), quality=95)
print("sheet ok")
