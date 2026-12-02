# -*- coding: utf-8 -*-
"""生成卫戍协议风格的 UGUI 素材包 + 布局示意图"""
import os
import math
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated", "UI_Kit")
os.makedirs(ART, exist_ok=True)

SS = 4

BG      = (11, 15, 16, 255)      # 最底
PANEL   = (16, 26, 28, 238)      # 面板
PANEL2  = (22, 34, 36, 238)      # 次级面板
EDGE    = (46, 230, 168, 210)    # 青绿描边
EDGE_D  = (46, 230, 168, 90)     # 暗描边
CYAN    = (127, 227, 212, 255)
TEXT    = (230, 242, 239, 255)
GOLD    = (242, 193, 78, 255)
RED     = (239, 68, 68, 255)
DIM     = (110, 132, 130, 255)


def C(w, h):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def out(img, w=None, h=None):
    return img.resize((w or img.width // SS, h or img.height // SS), Image.LANCZOS)


def save(img, name):
    p = os.path.join(ART, name + ".png")
    img.save(p)
    return p


def cut_rect(w, h, cut):
    """返回切角矩形（8 个点）"""
    c = cut * SS
    W, H = w * SS, h * SS
    return [(c, 0), (W - c, 0), (W, c), (W, H - c), (W - c, H), (c, H), (0, H - c), (0, c)]


def panel(w, h, cut=10, fill=PANEL, edge=EDGE, ew=2):
    img = C(w, h)
    d = ImageDraw.Draw(img)
    pts = cut_rect(w, h, cut)
    d.polygon(pts, fill=fill, outline=edge, width=max(1, int(ew * SS)))
    return img


def button(w, h, fill, edge, ew=2, cut=10):
    return panel(w, h, cut, fill, edge, ew)


def bar(w, h, fill, edge=None):
    img = Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([0, 0, w * SS - 1, h * SS - 1], radius=(h // 2) * SS,
                        fill=fill, outline=edge, width=max(1, int(1 * SS)) if edge else 0)
    return img


def circle_badge(size=64, fill=(14, 30, 30, 255), edge=EDGE, ew=2, inner=True):
    img = C(size, size)
    d = ImageDraw.Draw(img)
    m = ew * SS
    d.ellipse([m, m, size * SS - m, size * SS - m], fill=fill,
              outline=edge, width=max(1, int(ew * SS)))
    if inner:
        pad = 6 * SS
        d.ellipse([pad, pad, size * SS - pad, size * SS - pad],
                  outline=(edge[0], edge[1], edge[2], 70), width=max(1, int(1 * SS)))
    return img


def icon(kind, col=EDGE):
    img = C(64, 64)
    d = ImageDraw.Draw(img)
    w = max(1, int(3 * SS))
    cx = cy = 32 * SS

    if kind == "gear":
        d.ellipse([cx - 14 * SS, cy - 14 * SS, cx + 14 * SS, cy + 14 * SS],
                  outline=col, width=w)
        d.ellipse([cx - 5 * SS, cy - 5 * SS, cx + 5 * SS, cy + 5 * SS],
                  outline=col, width=w)
        for a in range(0, 360, 45):
            rad = math.radians(a)
            d.line([cx + math.cos(rad) * 14 * SS, cy + math.sin(rad) * 14 * SS,
                    cx + math.cos(rad) * 20 * SS, cy + math.sin(rad) * 20 * SS],
                   fill=col, width=w)

    elif kind == "list":
        for i in range(3):
            y = (18 + i * 12) * SS
            d.line([16 * SS, y, 48 * SS, y], fill=col, width=w)

    elif kind == "pause":
        d.rectangle([22 * SS, 16 * SS, 28 * SS, 48 * SS], fill=col)
        d.rectangle([36 * SS, 16 * SS, 42 * SS, 48 * SS], fill=col)

    elif kind == "speed":
        for i in range(2):
            x = (18 + i * 14) * SS
            d.line([x, 20 * SS, x + 12 * SS, 32 * SS], fill=col, width=w)
            d.line([x + 12 * SS, 32 * SS, x, 44 * SS], fill=col, width=w)

    elif kind == "search":
        d.ellipse([16 * SS, 16 * SS, 40 * SS, 40 * SS], outline=col, width=w)
        d.line([38 * SS, 38 * SS, 50 * SS, 50 * SS], fill=col, width=w)

    elif kind == "coin":
        d.ellipse([12 * SS, 12 * SS, 52 * SS, 52 * SS], outline=GOLD, width=w)
        d.ellipse([24 * SS, 24 * SS, 40 * SS, 40 * SS], outline=GOLD, width=max(1, int(2 * SS)))

    return out(img)


def card(w=176, h=248, selected=False):
    img = C(w, h)
    d = ImageDraw.Draw(img)
    edge = GOLD if selected else (60, 92, 88, 220)
    fill = (30, 26, 14, 240) if selected else (18, 28, 30, 240)

    pts = cut_rect(w, h, 10)
    d.polygon(pts, fill=fill, outline=edge, width=max(1, int(2.4 * SS)))

    # 头像区
    top = 12 * SS
    d.rectangle([top, top, w * SS - top, 116 * SS],
                outline=(edge[0], edge[1], edge[2], 90), width=max(1, int(1 * SS)))

    # 等级角标
    d.ellipse([8 * SS, 8 * SS, 44 * SS, 44 * SS], fill=(12, 22, 22, 255),
              outline=GOLD if selected else EDGE, width=max(1, int(2 * SS)))

    # 三行属性
    for i in range(3):
        y = (128 + i * 26) * SS
        d.rectangle([14 * SS, y, 40 * SS, y + 12 * SS], fill=(46, 230, 168, 60))
        d.line([46 * SS, y + 6 * SS, w * SS - 14 * SS, y + 6 * SS],
               fill=(80, 120, 115, 160), width=max(1, int(3 * SS)))

    # 底部名称条
    d.rectangle([12 * SS, (h - 30) * SS, w * SS - 12 * SS, (h - 10) * SS],
                fill=(0, 0, 0, 120))
    return img


# ---------------------------------------------------------------- 生成
made = []
made.append(save(out(panel(96, 96, 10, PANEL, EDGE, 2)), "panel_9slice"))
made.append(save(out(panel(96, 96, 16, PANEL2, EDGE_D, 1.5)), "panel_soft"))
made.append(save(out(button(96, 96, (24, 44, 42, 240), EDGE, 2)), "btn_normal"))
made.append(save(out(button(96, 96, (34, 70, 62, 245), (120, 255, 210, 240), 2)), "btn_hover"))
made.append(save(out(button(96, 96, (14, 24, 24, 240), (60, 92, 88, 200), 2)), "btn_dark"))
made.append(save(out(card(176, 248, False)), "card_frame"))
made.append(save(out(card(176, 248, True)), "card_frame_sel"))
made.append(save(out(circle_badge(64)), "badge_circle"))
made.append(save(out(bar(200, 18, (20, 32, 32, 255), (60, 92, 88, 220)), 200, 18), "bar_bg"))
made.append(save(out(bar(200, 18, (46, 230, 168, 255)), 200, 18), "bar_fill"))
made.append(save(out(bar(200, 18, (242, 193, 78, 255)), 200, 18), "bar_fill_gold"))
for k in ("gear", "list", "pause", "speed", "search"):
    made.append(save(icon(k), "icon_" + k))
made.append(save(icon("coin"), "icon_coin"))

print("files:", len(made))


# ---------------------------------------------------------------- 布局示意图
def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


W, H = 1440, 860
m = Image.new("RGBA", (W, H), BG)
d = ImageDraw.Draw(m)

f_title = load_font(22, True)
f_num = load_font(26, True)
f_small = load_font(14)
f_lv = load_font(16, True)

# 顶栏
d.rectangle([0, 0, W, 76], fill=(13, 21, 22, 255))
d.line([0, 76, W, 76], fill=EDGE_D, width=2)

# 左上：金币徽章
def paste(img, x, y):
    m.alpha_composite(img, (x, y))

paste(circle_badge(48).convert("RGBA"), 20, 14)
paste(icon("coin"), 24, 18)
d.text((80, 26), "150", font=f_num, fill=GOLD)

# 左上：搜索/列表
paste(icon("search"), 160, 22)
paste(icon("list"), 220, 22)

# 中：波次条
bx = 500
paste(panel(360, 44, 8, (20, 32, 32, 240), EDGE, 1.5).resize((360, 44)), bx, 16)
d.text((bx + 16, 24), "第 2 波", font=f_small, fill=TEXT)
paste(bar(200, 12, (20, 32, 32, 255)).convert("RGBA"), bx + 90, 32)
fillbar = bar(120, 12, (46, 230, 168, 255)).resize((120, 12))
paste(fillbar, bx + 90, 32)
d.text((bx + 302, 24), "12/20", font=f_small, fill=CYAN)

# 右上：大数字
paste(circle_badge(56).convert("RGBA"), W - 150, 10)
d.text((W - 136, 22), "98", font=f_num, fill=EDGE)
paste(icon("gear"), W - 80, 22)
paste(icon("pause"), W - 30, 22)

# 右上：任务条
paste(panel(260, 40, 6, (18, 44, 38, 240), EDGE, 1.5).resize((260, 40)), W - 290, 92)
d.text((W - 275, 100), "守住据点", font=f_small, fill=TEXT)

# 中部：技能圆钮
for i in range(4):
    x = 560 + i * 84
    paste(circle_badge(64).convert("RGBA"), x, 100)
    paste(icon(("gear", "speed", "list", "search")[i]), x + 16, 116)

# 底部卡牌栏
d.rectangle([0, H - 236, W, H], fill=(9, 14, 15, 255))
d.line([0, H - 236, W, H - 236], fill=EDGE_D, width=2)

card_w, card_h, gap = 176, 248, 14
total = 7 * card_w + 6 * gap
x0 = (W - total) // 2
names = ["步兵", "弓箭手", "术士", "骑士", "冰法", "重装", "刺客"]
costs = ["50", "80", "120", "150", "90", "200", "110"]
lvls = ["I", "V", "VI", "IV", "III", "II", "I"]

for i in range(7):
    x = x0 + i * (card_w + gap)
    y = H - 226
    sel = (i == 6)
    paste(card(card_w, card_h, sel), x, y)

    # 头像占位
    d.ellipse([x + 44, y + 24, x + card_w - 44, y + 24 + 88],
              fill=(30, 46, 46, 255) if not sel else (48, 40, 18, 255))

    # 等级
    d.text((x + 16, y + 16), lvls[i], font=f_lv, fill=GOLD if sel else EDGE)

    # 名称与价格
    d.text((x + 16, y + card_h - 28), names[i], font=f_small, fill=TEXT)
    d.text((x + card_w - 42, y + card_h - 28), costs[i], font=f_small, fill=GOLD)

# 中间提示文字
d.text((60, H - 300), "选中卡牌 → 点击地图放置", font=f_title, fill=(80, 110, 106, 255))

m.convert("RGB").save(os.path.join(ART, "_预览_UI布局.png"), quality=95)
print("mockup ok")
