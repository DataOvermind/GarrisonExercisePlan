# -*- coding: utf-8 -*-
"""解析 SampleScene，打印 Canvas 下的 UI 层级树（只读，不修改任何文件）"""
import re
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCENE = os.path.join(ROOT, "Assets", "Scenes", "SampleScene.unity")

# ---------- guid → 脚本名 ----------
guid2name = {}
for dirpath, _, files in os.walk(os.path.join(ROOT, "Assets")):
    for f in files:
        if f.endswith(".cs.meta"):
            try:
                txt = open(os.path.join(dirpath, f), encoding="utf-8", errors="ignore").read()
            except Exception:
                continue
            m = re.search(r"guid: ([0-9a-f]+)", txt)
            if m:
                guid2name[m.group(1)] = f[:-8]

text = open(SCENE, encoding="utf-8", errors="ignore").read()
parts = re.split(r"--- !u!(\d+) &(\d+)[^\n]*\n", text)

objs = {}
i = 1
while i + 2 < len(parts):
    objs[parts[i + 1]] = {"cls": parts[i], "body": parts[i + 2]}
    i += 3

gos, trs = {}, {}
for fid, o in objs.items():
    b, cls = o["body"], o["cls"]
    if cls == "1":
        nm = re.search(r"^  m_Name: (.*)$", b, re.M)
        comps = re.findall(r"component: \{fileID: (\d+)\}", b)
        gos[fid] = {"name": nm.group(1) if nm else "", "comps": comps, "active": "m_IsActive: 1" in b}
    elif cls in ("4", "224"):
        go = re.search(r"m_GameObject: \{fileID: (\d+)\}", b)
        fa = re.search(r"m_Father: \{fileID: (\d+)\}", b)
        ch = re.search(r"m_Children:\n((?:  - \{fileID: \d+\}\n)+)", b)
        trs[fid] = {
            "go": go.group(1) if go else None,
            "father": fa.group(1) if fa else "0",
            "children": re.findall(r"fileID: (\d+)", ch.group(1)) if ch else [],
        }

# 组件描述
def comp_desc(cid):
    if cid in trs:
        return "RectTransform" if trs[cid] else "Transform"
    o = objs.get(cid)
    if not o:
        return "?"
    cls = o["cls"]
    if cls == "114":
        sc = re.search(r"m_Script: \{fileID: \d+, guid: ([0-9a-f]+)", o["body"])
        return guid2name.get(sc.group(1), "Mono") if sc else "Mono"
    return {"222": "CanvasRenderer", "223": "Canvas", "225": "Image",
            "114": "Mono", "33": "MeshRenderer"}.get(cls, "cls" + cls)

# 找 Canvas 的 transform
canvas_tr = None
for tid, t in trs.items():
    if t["go"] and gos.get(t["go"], {}).get("name") == "Canvas":
        canvas_tr = tid
        break

print("Canvas transform:", canvas_tr)

def dump(tid, depth=0, maxdepth=6):
    t = trs[tid]
    go = gos.get(t["go"], {})
    name = go.get("name", "?")
    comps = [comp_desc(c) for c in go.get("comps", []) if c != tid]
    comps = [c for c in comps if c not in ("RectTransform", "Transform")]
    flag = "" if go.get("active", True) else "  (inactive)"
    print("  " * depth + f"- {name}{flag}   [{', '.join(comps)}]")
    if depth >= maxdepth:
        if t["children"]:
            print("  " * (depth + 1) + f"... ({len(t['children'])} children)")
        return
    for c in t["children"]:
        if c in trs:
            dump(c, depth + 1, maxdepth)

if canvas_tr:
    dump(canvas_tr)
else:
    print("没找到 Canvas")

# 顺便：场景顶层对象
print("\n--- 顶层对象 ---")
for tid, t in trs.items():
    if t["father"] == "0" and t["go"] and t["go"] in gos:
        print(" *", gos[t["go"]]["name"])
