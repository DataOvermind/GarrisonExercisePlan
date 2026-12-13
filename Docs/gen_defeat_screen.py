# -*- coding: utf-8 -*-
"""
生成结算界面（1920x1080）：失败 / 胜利，各带「有数值」与「空槽」版本

风格对齐项目现有 UI：
  - 深色底 #0B0E13
  - 薄荷绿 #2EE6A8（结构色）
  - 失败强调 红 #FF4D4D
  - 胜利强调 金 #FFC65C
  - 切角面板 / 细线边框 / 角括号 / 等宽小标签 / 斜向警示带
"""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

W, H = 1920, 1080

BG_TOP = (7, 9, 13)
BG_BOT = (13, 17, 23)
MINT = (46, 230, 168)
RED = (255, 77, 77)
RED_DEEP = (198, 48, 44)
GOLD = (255, 198, 92)
GOLD_DEEP = (176, 130, 46)
TXT = (233, 241, 243)
DIM = (118, 133, 142)
PANEL = (14, 18, 24)
LINE = (38, 50, 60)

F_BOLD = "Assets/OTF/SimplifiedChinese/SourceHanSansSC-Bold.otf"
F_MED = "Assets/OTF/SimplifiedChinese/SourceHanSansSC-Medium.otf"
F_LIGHT = "Assets/OTF/SimplifiedChinese/SourceHanSansSC-Light.otf"


def load(path, size):
    return ImageFont.truetype(path, size)


def text_w(draw, s, f, spacing=0):
    if not s:
        return 0
    w = 0
    for ch in s:
        b = draw.textbbox((0, 0), ch, font=f)
        w += (b[2] - b[0]) + spacing
    return w - spacing


def draw_spaced(draw, xy, s, f, fill, spacing=0):
    x, y = xy
    for ch in s:
        b = draw.textbbox((0, 0), ch, font=f)
        draw.text((x, y), ch, font=f, fill=fill)
        x += (b[2] - b[0]) + spacing


def cut_box(draw, box, cut=20, fill=None, outline=None, width=2):
    x0, y0, x1, y1 = box
    pts = [
        (x0 + cut, y0), (x1 - cut, y0), (x1, y0 + cut), (x1, y1 - cut),
        (x1 - cut, y1), (x0 + cut, y1), (x0, y1 - cut), (x0, y0 + cut),
    ]
    if fill:
        draw.polygon(pts, fill=fill)
    if outline:
        draw.line(pts + [pts[0]], fill=outline, width=width, joint="curve")


def corner_brackets(draw, box, size=26, color=MINT, width=3):
    x0, y0, x1, y1 = box
    for (cx, cy, dx, dy) in ((x0, y0, 1, 1), (x1, y0, -1, 1), (x0, y1, 1, -1), (x1, y1, -1, -1)):
        draw.line([(cx, cy), (cx + dx * size, cy)], fill=color, width=width)
        draw.line([(cx, cy), (cx, cy + dy * size)], fill=color, width=width)


def hazard_band(img, box, color, alpha=85):
    x0, y0, x1, y1 = box
    bw, bh = x1 - x0, y1 - y0
    layer = Image.new("RGBA", (bw, bh), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    step = 26
    for i in range(-bh, bw + bh, step * 2):
        d.polygon([(i, bh), (i + step, bh), (i + step + bh, 0), (i + bh, 0)],
                  fill=color + (alpha,))
    img.alpha_composite(layer, (x0, y0))


def build(mode="defeat", with_stats=True):
    victory = (mode == "victory")

    ACCENT = GOLD if victory else RED
    ACCENT_DEEP = GOLD_DEEP if victory else RED_DEEP

    label = "OPERATION COMPLETE" if victory else "OPERATION TERMINATED"
    title = "作战胜利" if victory else "作战失败"
    sub = ("MISSION ACCOMPLISHED  ·  SECTOR SECURED" if victory
           else "MISSION FAILED  ·  DEFENSE LINE BROKEN")
    tip = ("防线稳固，全歼来犯之敌。" if victory
           else "据点已被突破，指挥链路中断。")
    btn1 = "继续前进" if victory else "重新部署"
    btn2 = "返回主菜单"

    stats = ([("坚守波次", "13 / 13", TXT), ("击破敌军", "256", TXT), ("据点完整度", "100%", GOLD)]
             if victory else
             [("坚守波次", "07 / 13", TXT), ("击破敌军", "128", TXT), ("据点完整度", "00%", RED)])

    # ---------- 背景渐变 ----------
    arr = np.zeros((H, W, 4), dtype=np.uint8)
    for y in range(H):
        t = y / (H - 1)
        arr[y, :] = (
            int(BG_TOP[0] + (BG_BOT[0] - BG_TOP[0]) * t),
            int(BG_TOP[1] + (BG_BOT[1] - BG_TOP[1]) * t),
            int(BG_TOP[2] + (BG_BOT[2] - BG_TOP[2]) * t),
            255,
        )
    img = Image.fromarray(arr, "RGBA")
    draw = ImageDraw.Draw(img)

    # ---------- 网格 ----------
    grid = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    gd = ImageDraw.Draw(grid)
    for x in range(0, W, 96):
        gd.line([(x, 0), (x, H)], fill=MINT + (9,), width=1)
    for y in range(0, H, 96):
        gd.line([(0, y), (W, y)], fill=MINT + (9,), width=1)
    img.alpha_composite(grid)

    # ---------- 中央六边形水印 ----------
    em = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ed = ImageDraw.Draw(em)
    cx, cy, R = W // 2, 470, 360
    hex_pts = [(cx + R * np.cos(np.pi / 3 * i - np.pi / 6),
                cy + R * np.sin(np.pi / 3 * i - np.pi / 6)) for i in range(6)]
    ed.line(hex_pts + [hex_pts[0]], fill=ACCENT + (46,), width=3)

    R2 = 300
    hex2 = [(cx + R2 * np.cos(np.pi / 3 * i - np.pi / 6),
             cy + R2 * np.sin(np.pi / 3 * i - np.pi / 6)) for i in range(6)]
    ed.line(hex2 + [hex2[0]], fill=ACCENT + (26,), width=2)

    if victory:
        # 对勾
        ed.line([(cx - 105, cy + 12), (cx - 22, cy + 92), (cx + 120, cy - 88)],
                fill=ACCENT + (56,), width=10, joint="curve")
    else:
        # 裂纹
        ed.line([(cx - 180, cy - 120), (cx - 40, cy + 10), (cx - 90, cy + 150)],
                fill=ACCENT + (60,), width=2)
        ed.line([(cx + 60, cy - 170), (cx + 20, cy - 20), (cx + 130, cy + 90)],
                fill=ACCENT + (50,), width=2)

    img.alpha_composite(em.filter(ImageFilter.GaussianBlur(0.6)))

    # ---------- 顶部细条 ----------
    draw = ImageDraw.Draw(img)
    draw.line([(0, 54), (W, 54)], fill=LINE, width=1)
    draw.line([(0, 56), (W, 56)], fill=(255, 255, 255, 6), width=1)

    f_tag = load(F_LIGHT, 20)
    draw_spaced(draw, (72, 22), "GARRISON PROTOCOL // SECTOR 07", f_tag, DIM + (255,), 2)
    right_tag = "SIGNAL RESTORED" if victory else "SIGNAL LOST"
    draw_spaced(draw, (W - 108 - text_w(draw, right_tag, f_tag, 2), 22),
                right_tag, f_tag, ACCENT + (220,), 2)
    draw.ellipse([W - 92, 28, W - 82, 38], fill=ACCENT + (255,))

    # ---------- 主面板 ----------
    px0, py0, px1, py1 = 300, 210, W - 300, 880

    shadow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    cut_box(ImageDraw.Draw(shadow), (px0 + 10, py0 + 16, px1 + 10, py1 + 16), 26,
            fill=(0, 0, 0, 150))
    img.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(18)))

    cut_box(draw, (px0, py0, px1, py1), 26, fill=PANEL + (242,), outline=LINE, width=2)

    hazard_band(img, (px0 + 2, py0 + 2, px1 - 2, py0 + 34), ACCENT_DEEP)
    draw = ImageDraw.Draw(img)
    draw.line([(px0 + 2, py0 + 34), (px1 - 2, py0 + 34)], fill=ACCENT_DEEP, width=2)

    corner_brackets(draw, (px0 - 8, py0 - 8, px1 + 8, py1 + 8), 34, MINT + (150,), 3)

    # ---------- 状态标签 ----------
    f_label = load(F_MED, 22)
    draw_spaced(draw, (W // 2 - text_w(draw, label, f_label, 4) / 2, py0 + 66),
                label, f_label, ACCENT + (235,), 4)

    # ---------- 主标题 ----------
    f_title = load(F_BOLD, 132)
    tw_ = text_w(draw, title, f_title, 14)
    tx = W // 2 - tw_ / 2
    for dx, dy in ((-2, 0), (2, 0), (0, -2), (0, 2)):
        draw_spaced(draw, (tx + dx, py0 + 96 + dy), title, f_title, (60, 18, 14, 255), 14)
    draw_spaced(draw, (tx, py0 + 96), title, f_title, TXT + (255,), 14)

    # ---------- 分隔线 ----------
    draw.line([(W // 2 - 210, py0 + 262), (W // 2 - 18, py0 + 262)], fill=ACCENT_DEEP, width=2)
    draw.line([(W // 2 + 18, py0 + 262), (W // 2 + 210, py0 + 262)], fill=ACCENT_DEEP, width=2)
    draw.polygon([(W // 2, py0 + 255), (W // 2 + 7, py0 + 262),
                  (W // 2, py0 + 269), (W // 2 - 7, py0 + 262)], fill=ACCENT + (255,))

    # ---------- 英文副标题 ----------
    f_sub = load(F_LIGHT, 26)
    draw_spaced(draw, (W // 2 - text_w(draw, sub, f_sub, 8) / 2, py0 + 282),
                sub, f_sub, DIM + (255,), 8)

    # ---------- 数据槽 ----------
    sw_, gap = 300, 34
    total = sw_ * 3 + gap * 2
    sx = W // 2 - total / 2
    sy = py0 + 340

    for i, (name, val, vcol) in enumerate(stats):
        x0 = sx + i * (sw_ + gap)
        cut_box(draw, (x0, sy, x0 + sw_, sy + 108), 14,
                fill=(10, 14, 19, 230), outline=LINE, width=1)
        draw.rectangle([x0 + 14, sy + 26, x0 + 17, sy + 82],
                       fill=(MINT if i < 2 else ACCENT) + (200,))

        f_n = load(F_LIGHT, 20)
        draw.text((x0 + 34, sy + 24), name, font=f_n, fill=DIM + (255,))

        if with_stats:
            f_v = load(F_MED, 44)
            draw.text((x0 + 34, sy + 48), val, font=f_v, fill=vcol + (255,))

    # ---------- 提示语 ----------
    f_tip = load(F_LIGHT, 21)
    draw_spaced(draw, (W // 2 - text_w(draw, tip, f_tip, 2) / 2, py0 + 480),
                tip, f_tip, DIM + (230,), 2)

    # ---------- 按钮 ----------
    bw, bh = 300, 72
    by = py0 + 540
    f_btn = load(F_MED, 30)

    b1x0 = W // 2 - bw - 16
    btn_fill = (26, 74, 58, 255) if not victory else (74, 60, 24, 255)
    cut_box(draw, (b1x0, by, b1x0 + bw, by + bh), 16,
            fill=btn_fill, outline=MINT if not victory else GOLD, width=2)
    w1 = text_w(draw, btn1, f_btn, 6)
    draw_spaced(draw, (b1x0 + bw / 2 - w1 / 2, by + 18), btn1, f_btn, TXT + (255,), 6)

    b2x0 = W // 2 + 16
    cut_box(draw, (b2x0, by, b2x0 + bw, by + bh), 16,
            fill=(10, 14, 19, 200), outline=LINE, width=2)
    w2 = text_w(draw, btn2, f_btn, 6)
    draw_spaced(draw, (b2x0 + bw / 2 - w2 / 2, by + 18), btn2, f_btn, DIM + (255,), 6)

    # ---------- 底部信息 ----------
    f_foot = load(F_LIGHT, 18)
    left = "SYS://SECTOR_SECURED" if victory else "ERR://DEFENSE_BREACH"
    draw_spaced(draw, (72, H - 46), left, f_foot, ACCENT + (170,), 2)
    right = "GARRISON PROTOCOL  v0.4"
    draw_spaced(draw, (W - 72 - text_w(draw, right, f_foot, 2), H - 46),
                right, f_foot, DIM + (200,), 2)

    # ---------- 四角刻度 ----------
    for (cx2, cy2, sx_, sy_) in ((60, 60, 1, 1), (W - 60, 60, -1, 1),
                                 (60, H - 60, 1, -1), (W - 60, H - 60, -1, -1)):
        draw.line([(cx2, cy2), (cx2 + sx_ * 46, cy2)], fill=MINT + (90,), width=2)
        draw.line([(cx2, cy2), (cx2, cy2 + sy_ * 46)], fill=MINT + (90,), width=2)

    # ---------- 扫描线 ----------
    scan = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sdd = ImageDraw.Draw(scan)
    for y in range(0, H, 3):
        sdd.line([(0, y), (W, y)], fill=(0, 0, 0, 14), width=1)
    img.alpha_composite(scan)

    # ---------- 暗角 ----------
    vig = Image.new("L", (W, H), 0)
    ImageDraw.Draw(vig).ellipse([-W * 0.28, -H * 0.30, W * 1.28, H * 1.30], fill=255)
    vig = vig.filter(ImageFilter.GaussianBlur(160))
    dark = Image.new("RGBA", (W, H), (0, 0, 0, 255))
    dark.putalpha(Image.eval(vig, lambda v: 255 - v))
    img.alpha_composite(dark)

    return img.convert("RGB")


if __name__ == "__main__":
    out_dir = "Assets/_Project/Art/Generated/UI"
    os.makedirs(out_dir, exist_ok=True)

    jobs = [
        ("defeat",  True,  "ui_defeat_screen.png"),
        ("defeat",  False, "ui_defeat_blank.png"),
        ("victory", True,  "ui_victory_screen.png"),
        ("victory", False, "ui_victory_blank.png"),
    ]

    for mode, stats, name in jobs:
        im = build(mode, stats)
        path = os.path.join(out_dir, name)
        im.save(path, "PNG", optimize=True)
        print("saved:", path, im.size)
