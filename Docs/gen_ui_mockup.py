# -*- coding: utf-8 -*-
"""重拼 UI 布局示意图（只读已生成的素材，不改动它们）"""
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
KIT = os.path.join(ROOT, "Assets", "_Project", "Art", "Generated", "UI_Kit")

BG    = (11, 15, 16, 255)
EDGE  = (46, 230, 168, 255)
EDGE_D = (46, 230, 168, 90)
CYAN  = (127, 227, 212, 255)
TEXT  = (230, 242, 239, 255)
GOLD  = (242, 193, 78, 255)
DIMC  = (80, 110, 106, 255)


def load(name):
    return Image.open(os.path.join(KIT, name + ".png")).convert("RGBA")


def fit(img, w, h):
    return img.resize((w, h), Image.LANCZOS)


def load_font(size, bold=False):
    cands = ([r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\msyh.ttc"] if bold
             else [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\simhei.ttf"])
    for p in cands:
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


W, H = 1440, 900
m = Image.new("RGBA", (W, H), BG)
d = ImageDraw.Draw(m)

f_num = load_font(26, True)
f_small = load_font(14)
f_lv = load_font(15, True)
f_hint = load_font(20, True)

# ---------------- 顶栏 ----------------
d.rectangle([0, 0, W, 78], fill=(13, 21, 22, 255))
d.line([0, 78, W, 78], fill=EDGE_D, width=2)

# 金币
m.alpha_composite(fit(load("badge_circle"), 52, 52), (18, 13))
m.alpha_composite(fit(load("icon_coin"), 32, 32), (28, 23))
d.text((80, 24), "150", font=f_num, fill=GOLD)

# 搜索 / 列表
m.alpha_composite(fit(load("icon_search"), 30, 30), (152, 24))
m.alpha_composite(fit(load("icon_list"), 30, 30), (200, 24))

# 波次条
wave = fit(load("panel_9slice"), 380, 46)
m.alpha_composite(wave, (470, 16))
d.text((486, 26), "第 2 波", font=f_small, fill=TEXT)
m.alpha_composite(fit(load("bar_bg"), 180, 12), (556, 34))
m.alpha_composite(fit(load("bar_fill"), 108, 12), (556, 34))
d.text((748, 26), "12/20", font=f_small, fill=CYAN)

# 右上：计数 + 设置 + 暂停
m.alpha_composite(fit(load("badge_circle"), 58, 58), (W - 210, 10))
d.text((W - 196, 22), "98", font=f_num, fill=EDGE)
m.alpha_composite(fit(load("icon_gear"), 30, 30), (W - 132, 24))
m.alpha_composite(fit(load("icon_pause"), 30, 30), (W - 82, 24))

# 任务条
quest = fit(load("panel_soft"), 250, 40)
m.alpha_composite(quest, (W - 300, 92))
d.text((W - 284, 101), "守住据点", font=f_small, fill=TEXT)

# ---------------- 技能圆钮 ----------------
for i, name in enumerate(("gear", "speed", "list", "search")):
    x = 560 + i * 86
    m.alpha_composite(fit(load("badge_circle"), 66, 66), (x, 100))
    m.alpha_composite(fit(load("icon_" + name), 34, 34), (x + 16, 116))

# ---------------- 提示 ----------------
d.text((60, 566), "选中卡牌  →  点击地图放置", font=f_hint, fill=DIMC)

# ---------------- 底部卡牌栏 ----------------
bar_top = 616
d.rectangle([0, bar_top, W, H], fill=(9, 14, 15, 255))
d.line([0, bar_top, W, bar_top], fill=EDGE_D, width=2)

card_w, card_h, gap = 168, 240, 14
total = 7 * card_w + 6 * gap
x0 = (W - total) // 2

names = ["步兵", "弓手", "术士", "骑士", "冰法", "重装", "刺客"]
costs = ["50", "80", "120", "150", "90", "200", "110"]
lvls = ["I", "V", "VI", "IV", "III", "II", "I"]

for i in range(7):
    x = x0 + i * (card_w + gap)
    y = bar_top + 14
    sel = (i == 6)

    frame = fit(load("card_frame_sel" if sel else "card_frame"), card_w, card_h)
    m.alpha_composite(frame, (x, y))

    # 头像占位
    r = 40
    d.ellipse([x + card_w // 2 - r, y + 26, x + card_w // 2 + r, y + 26 + 2 * r],
              fill=(34, 50, 48, 255) if not sel else (58, 46, 20, 255))

    # 等级
    d.text((x + 15, y + 13), lvls[i], font=f_lv, fill=GOLD if sel else EDGE)

    # 名称 / 价格
    d.text((x + 14, y + card_h - 26), names[i], font=f_small, fill=TEXT)
    d.text((x + card_w - 44, y + card_h - 26), costs[i], font=f_small, fill=GOLD)

m.convert("RGB").save(os.path.join(KIT, "_预览_UI布局.png"), quality=95)
print("ok")
