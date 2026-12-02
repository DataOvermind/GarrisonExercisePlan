# -*- coding: utf-8 -*-
"""生成悬浮提示框素材：面板 + 箭头 + 三个属性图标"""
import os
import math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated", "UI_Kit")
os.makedirs(ART, exist_ok=True)

SS = 4
BG     = (11, 15, 16, 255)
PANEL  = (13, 22, 23, 246)
EDGE   = (46, 230, 168, 220)
EDGE_S = (46, 230, 168, 80)
CYAN   = (127, 227, 212, 255)
TEXT   = (230, 242, 239, 255)
GOLD   = (242, 193, 78, 255)
DIM    = (120, 150, 146, 255)


def C(w, h):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def out(img, w=None, h=None):
    return img.resize((w or img.width // SS, h or img.height // SS), Image.LANCZOS)


def save(img, name):
    p = os.path.join(ART, name + ".png")
    img.save(p)
    return p


def cut_pts(w, h, cut):
    c = cut * SS
    W, Hh = w * SS, h * SS
    return [(c, 0), (W - c, 0), (W, c), (W, Hh - c), (W - c, Hh), (c, Hh), (0, Hh - c), (0, c)]


# ---------------- 提示框面板（九宫格） ----------------
def tooltip_panel(w=200, h=120, cut=9):
    img = C(w, h)
    d = ImageDraw.Draw(img)
    pts = cut_pts(w, h, cut)
    d.polygon(pts, fill=PANEL, outline=EDGE, width=max(1, int(2 * SS)))

    # 顶部一条高亮线，增加"玻璃面板"感
    d.line([10 * SS, 2 * SS, (w - 10) * SS, 2 * SS], fill=(46, 230, 168, 120), width=max(1, int(1 * SS)))

    # 内侧一圈细线
    inner = cut_pts(w, h, cut)
    pad = 4 * SS
    inner = [(x + (pad if x < w * SS / 2 else -pad), y + (pad if y < h * SS / 2 else -pad))
             for x, y in inner]
    d.polygon(inner, outline=EDGE_S, width=max(1, int(1 * SS)))
    return out(img)


# ---------------- 指向卡牌的小三角 ----------------
def tooltip_arrow(w=28, h=14):
    img = C(w, h)
    d = ImageDraw.Draw(img)
    d.polygon([(2 * SS, 0), (w * SS - 2 * SS, 0), (w * SS // 2, h * SS)],
              fill=PANEL, outline=EDGE, width=max(1, int(2 * SS)))
    return out(img)


# ---------------- 属性图标 ----------------
def stat_icon(kind, col=EDGE):
    img = C(40, 40)
    d = ImageDraw.Draw(img)
    w = max(1, int(2.4 * SS))
    cx = cy = 20 * SS

    if kind == "damage":                      # 旋转方块
        s = 10 * SS
        d.polygon([(cx, cy - s), (cx + s, cy), (cx, cy + s), (cx - s, cy)],
                  outline=col, width=w)
        d.line([cx - 5 * SS, cy, cx + 5 * SS, cy], fill=col, width=w)

    elif kind == "range":                     # 同心圆
        for r in (6, 13):
            d.ellipse([cx - r * SS, cy - r * SS, cx + r * SS, cy + r * SS],
                      outline=col, width=w)
        d.ellipse([cx - 2 * SS, cy - 2 * SS, cx + 2 * SS, cy + 2 * SS], fill=col)

    elif kind == "rate":                      # 三道速度线
        for i in range(3):
            y = (13 + i * 7) * SS
            x0 = (10 + i * 2) * SS
            d.line([x0, y, (x0 + 16 * SS), y], fill=col, width=w)
        d.line([26 * SS, 8 * SS, 34 * SS, 20 * SS], fill=col, width=w)

    elif kind == "cost":                      # 金币
        d.ellipse([cx - 11 * SS, cy - 11 * SS, cx + 11 * SS, cy + 11 * SS],
                  outline=GOLD, width=w)
        d.line([cx, cy - 6 * SS, cx, cy + 6 * SS], fill=GOLD, width=w)

    return out(img)


made = []
made.append(save(tooltip_panel(), "tooltip_panel"))
made.append(save(tooltip_arrow(), "tooltip_arrow"))
for k in ("damage", "range", "rate", "cost"):
    made.append(save(stat_icon(k), "icon_stat_" + k))
print("files:", len(made))


# ---------------- 预览 ----------------
def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def load(n):
    return Image.open(os.path.join(ART, n + ".png")).convert("RGBA")


def fit(img, w, h):
    return img.resize((w, h), Image.LANCZOS)


W, H = 720, 640
m = Image.new("RGBA", (W, H), BG)
d = ImageDraw.Draw(m)

f_title = load_font(20, True)
f_body = load_font(14)
f_small = load_font(12)

# 提示框
tw, th = 300, 200
tx, ty = (W - tw) // 2, 90
m.alpha_composite(fit(load("tooltip_panel"), tw, th), (tx, ty))
m.alpha_composite(fit(load("tooltip_arrow"), 26, 13), (W // 2 - 13, ty + th - 2))

# 标题
d.text((tx + 18, ty + 16), "冰霜塔", font=f_title, fill=TEXT)
d.line([tx + 18, ty + 48, tx + tw - 18, ty + 48], fill=EDGE_S, width=1)

# 描述
d.text((tx + 18, ty + 56), "减速敌人，适合放在长直道", font=f_small, fill=DIM)

# 三行属性
rows = [("damage", "伤害", "12"), ("range", "射程", "3.5 格"), ("rate", "攻速", "2.0 次/秒")]
for i, (icon, label, val) in enumerate(rows):
    y = ty + 88 + i * 26
    m.alpha_composite(fit(load("icon_stat_" + icon), 18, 18), (tx + 18, y))
    d.text((tx + 44, y + 1), label, font=f_body, fill=DIM)
    d.text((tx + tw - 90, y + 1), val, font=f_body, fill=CYAN)

# 底部价格
d.line([tx + 18, ty + th - 34, tx + tw - 18, ty + th - 34], fill=EDGE_S, width=1)
m.alpha_composite(fit(load("icon_stat_cost"), 18, 18), (tx + 18, ty + th - 26))
d.text((tx + 44, ty + th - 25), "80", font=f_title, fill=GOLD)

# 下面的卡牌（示意）
cw, ch = 168, 240
cx0, cy0 = (W - cw) // 2, ty + th + 26
m.alpha_composite(fit(load("card_frame_sel"), cw, ch), (cx0, cy0))
d.ellipse([cx0 + 44, cy0 + 26, cx0 + cw - 44, cy0 + 26 + 80], fill=(58, 46, 20, 255))
d.text((cx0 + 14, cy0 + ch - 26), "冰法", font=f_small, fill=TEXT)
d.text((cx0 + cw - 44, cy0 + ch - 26), "80", font=f_small, fill=GOLD)

m.convert("RGB").save(os.path.join(ART, "_预览_提示框.png"), quality=95)
print("preview ok")
