# -*- coding: utf-8 -*-
"""生成：塔的 L1-L3 外观 + 死亡特效"""
import os
import math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated")
for sub in ("Towers", "FX"):
    os.makedirs(os.path.join(ART, sub), exist_ok=True)

SS = 4

FIRE = (255, 107, 74, 255)
ICE = (79, 195, 247, 255)
CANNON = (148, 163, 184, 255)
BOLT = (250, 204, 21, 255)
ELEM = {"fire": FIRE, "ice": ICE, "cannon": CANNON, "bolt": BOLT}


def C(w=64, h=64):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def out(img, w=None, h=None):
    return img.resize((w or img.width // SS, h or img.height // SS), Image.LANCZOS)


def save(img, sub, name):
    p = os.path.join(ART, sub, name + ".png")
    img.save(p)
    return p


def glyph(d, kind, col, size, cy=30):
    """画元素符号，size 控制大小"""
    w = max(1, int(1.8 * SS))
    if kind == "fire":
        d.polygon([(32 * SS, (cy - size) * SS),
                   (32 * SS + size * 0.72 * SS, (cy + size * 0.1) * SS),
                   (32 * SS + size * 0.36 * SS, (cy + size * 0.8) * SS),
                   (32 * SS, (cy + size) * SS),
                   (32 * SS - size * 0.36 * SS, (cy + size * 0.8) * SS),
                   (32 * SS - size * 0.72 * SS, (cy + size * 0.1) * SS)],
                  fill=col)
        d.polygon([(32 * SS, (cy - size * 0.35) * SS),
                   (32 * SS + size * 0.3 * SS, (cy + size * 0.35) * SS),
                   (32 * SS, (cy + size * 0.7) * SS),
                   (32 * SS - size * 0.3 * SS, (cy + size * 0.35) * SS)],
                  fill=(255, 220, 190, 200))

    elif kind == "ice":
        for a in range(0, 180, 30):
            r = size * SS
            dx, dy = r * math.cos(math.radians(a)), r * math.sin(math.radians(a))
            d.line([(32 * SS - dx, cy * SS - dy), (32 * SS + dx, cy * SS + dy)],
                   fill=col, width=w)
        for a in range(0, 360, 60):
            r0, r1 = size * 0.55 * SS, size * 0.85 * SS
            rad = math.radians(a + 30)
            d.line([(32 * SS + math.cos(rad) * r0, cy * SS + math.sin(rad) * r0),
                    (32 * SS + math.cos(rad) * r1, cy * SS + math.sin(rad) * r1)],
                   fill=col, width=max(1, int(1.2 * SS)))

    elif kind == "cannon":
        d.rectangle([(32 + size * 0.35) * SS, (cy - size * 0.38) * SS,
                     (32 + size * 1.15) * SS, (cy + size * 0.38) * SS], fill=col)
        r = size * 0.78 * SS
        d.ellipse([32 * SS - r, cy * SS - r, 32 * SS + r, cy * SS + r], fill=col)
        r2 = size * 0.38 * SS
        d.ellipse([32 * SS - r2, cy * SS - r2, 32 * SS + r2, cy * SS + r2],
                  fill=(19, 26, 35, 255))

    elif kind == "bolt":
        d.polygon([(32 * SS + size * 0.45 * SS, (cy - size) * SS),
                   (32 * SS - size * 0.55 * SS, (cy + size * 0.1) * SS),
                   (32 * SS - size * 0.05 * SS, (cy + size * 0.1) * SS),
                   (32 * SS - size * 0.5 * SS, (cy + size) * SS),
                   (32 * SS + size * 0.65 * SS, (cy - size * 0.15) * SS),
                   (32 * SS + size * 0.12 * SS, (cy - size * 0.15) * SS)],
                  fill=col)


def tower(kind, lv):
    img = C()
    d = ImageDraw.Draw(img)
    cx, cy = 32 * SS, 32 * SS
    col = ELEM[kind]

    # ---- 底座半径：1 级 19，2 级 22，3 级 25 ----
    base = (18 + lv * 2) * SS

    # 外发光（仅 3 级）
    if lv == 3:
        g = 28 * SS
        for k in range(3):
            rr = g + k * 1.2 * SS
            d.ellipse([cx - rr, cy - rr, cx + rr, cy + rr],
                      outline=(col[0], col[1], col[2], 26 - k * 8), width=max(1, int(1.4 * SS)))

    # 底座
    d.ellipse([cx - base, cy - base, cx + base, cy + base],
              fill=(19, 26, 35, 255), outline=col, width=max(1, int((1.6 + lv * 0.6) * SS)))

    # 2 级以上：内环
    if lv >= 2:
        r = base - 5 * SS
        d.ellipse([cx - r, cy - r, cx + r, cy + r],
                  outline=(col[0], col[1], col[2], 90), width=max(1, int(1.2 * SS)))

    # 3 级：四角尖刺
    if lv == 3:
        for a in range(0, 360, 90):
            rad = math.radians(a + 45)
            r0, r1 = base - 1 * SS, base + 5 * SS
            d.line([cx + math.cos(rad) * r0, cy + math.sin(rad) * r0,
                    cx + math.cos(rad) * r1, cy + math.sin(rad) * r1],
                   fill=col, width=max(1, int(2.2 * SS)))

    # 符号：逐级变大
    glyph(d, kind, col, 9 + lv * 2.2)

    # 等级圆点（1/2/3 个），放在底部外侧
    for i in range(lv):
        x = cx + (i - (lv - 1) / 2) * 6.5 * SS
        d.ellipse([x - 1.8 * SS, 55 * SS, x + 1.8 * SS, 58.6 * SS], fill=col)

    return out(img)


# ------------------------------------------------------------------ 死亡特效
def death_frame(t, n=8):
    img = C()
    d = ImageDraw.Draw(img)
    cx = cy = 32 * SS
    p = t / (n - 1)

    a = int(255 * (1 - p) ** 1.3)
    if a <= 0:
        return out(img)

    # 扩散冲击环
    r = (5 + 24 * p) * SS
    d.ellipse([cx - r, cy - r, cx + r, cy + r],
              outline=(255, 200, 180, int(a * 0.55)), width=max(1, int((3 - 2 * p) * SS)))

    # 八片碎片
    for k in range(8):
        rad = math.radians(k * 45 + 22)
        dist = (6 + 22 * p) * SS
        x = cx + math.cos(rad) * dist
        y = cy + math.sin(rad) * dist
        size = (4.5 - 3.5 * p) * SS
        # 每片画一个小三角，绕自身旋转
        pts = []
        for j in range(3):
            ang = rad + j * math.tau / 3 + p * 1.4
            pts.append((x + math.cos(ang) * size, y + math.sin(ang) * size))
        d.polygon(pts, fill=(255, 120, 100, a))

    # 中心闪光（前 40%）
    if p < 0.45:
        rr = (10 - 20 * p) * SS
        if rr > 0:
            d.ellipse([cx - rr, cy - rr, cx + rr, cy + rr],
                      fill=(255, 240, 220, int(255 * (1 - p / 0.45))))
    return out(img)


def strip(fn, n):
    s = Image.new("RGBA", (64 * n, 64), (0, 0, 0, 0))
    for t in range(n):
        s.paste(fn(t, n), (64 * t, 0))
    return s


# ------------------------------------------------------------------ 生成
made = []
for kind in ELEM:
    for lv in (1, 2, 3):
        made.append(save(tower(kind, lv), "Towers", "tower_%s_l%d" % (kind, lv)))

sp = strip(death_frame, 8)
sp.save(os.path.join(ART, "FX", "fx_death.png"))
made.append(os.path.join(ART, "FX", "fx_death.png"))

print("files:", len(made))

# ------------------------------------------------------------------ 预览
def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


W, H = 1360, 960
sheet = Image.new("RGBA", (W, H), (10, 13, 18, 255))
d = ImageDraw.Draw(sheet)
f_title = load_font(28, True)
f_sec = load_font(18, True)
f_lab = load_font(12)

d.text((44, 30), "塔的 L1-L3 外观 + 死亡特效", font=f_title, fill=(230, 237, 243, 255))
d.text((44, 68), "底座半径 20→24→28，符号 11→13→16，等级用底部圆点表示", font=f_lab, fill=(120, 132, 148, 255))

y = 110


def section(title):
    global y
    d.line([44, y + 24, W - 44, y + 24], fill=(38, 48, 60, 255), width=1)
    d.text((44, y), title, font=f_sec, fill=(79, 195, 247, 255))
    y += 42


def row(items, size, gap=18):
    global y
    x = 44
    for path, label in items:
        im = Image.open(path).convert("RGBA")
        im = im.resize((int(im.width * size / im.height), size), Image.LANCZOS)
        sheet.alpha_composite(im, (x, y))
        d.text((x, y + size + 6), label, font=f_lab, fill=(160, 172, 186, 255))
        x += im.width + gap
    y += size + 36


for kind, cname in [("fire", "火"), ("ice", "冰"), ("cannon", "炮"), ("bolt", "电")]:
    section("%s 系　L1 → L2 → L3" % cname)
    row([(os.path.join(ART, "Towers", "tower_%s_l%d.png" % (kind, lv)), "L%d" % lv) for lv in (1, 2, 3)], 110)

section("死亡特效  fx_death · 8 帧")
row([(os.path.join(ART, "FX", "fx_death.png"), "碎裂 + 冲击环 + 闪光")], 80)

sheet.convert("RGB").save(os.path.join(ART, "_预览_塔与死亡特效.png"), quality=95)
print("sheet ok")
