# -*- coding: utf-8 -*-
"""生成《卫戍演习计划》30 天工期表.xlsx"""
import os
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter
from openpyxl.worksheet.datavalidation import DataValidation

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "卫戍演习计划_30天工期表.xlsx")

C_DARK = "1F2937"
C_HEAD = "374151"
C_SUB = "6B7280"
C_LIGHT = "F9FAFB"
C_ACCENT = "2563EB"
WEEK_FILL = {1: "DBEAFE", 2: "DCFCE7", 3: "FEF3C7", 4: "FCE7F3", 0: "E5E7EB"}
THIN = Side(style="thin", color="D1D5DB")
BORDER = Border(left=THIN, right=THIN, top=THIN, bottom=THIN)
FONT = "Microsoft YaHei"


def F(size=10, bold=False, color="111827"):
    return Font(name=FONT, size=size, bold=bold, color=color)


def banner(ws, text, width, sub=None):
    ws.merge_cells(start_row=1, start_column=1, end_row=1, end_column=width)
    c = ws.cell(row=1, column=1, value=text)
    c.font = F(15, True, "FFFFFF")
    c.fill = PatternFill("solid", fgColor=C_DARK)
    c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
    ws.row_dimensions[1].height = 36
    if sub:
        ws.merge_cells(start_row=2, start_column=1, end_row=2, end_column=width)
        c = ws.cell(row=2, column=1, value=sub)
        c.font = F(9, False, C_SUB)
        c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
        ws.row_dimensions[2].height = 22


def section(ws, row, text, width, color=C_ACCENT):
    ws.merge_cells(start_row=row, start_column=1, end_row=row, end_column=width)
    c = ws.cell(row=row, column=1, value=text)
    c.font = F(11, True, "FFFFFF")
    c.fill = PatternFill("solid", fgColor=color)
    c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
    ws.row_dimensions[row].height = 24
    return row + 1


def header_row(ws, row, cols):
    for i, v in enumerate(cols, start=1):
        c = ws.cell(row=row, column=i, value=v)
        c.font = F(9.5, True, "FFFFFF")
        c.fill = PatternFill("solid", fgColor=C_HEAD)
        c.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
        c.border = BORDER
    ws.row_dimensions[row].height = 28
    return row + 1


def body(ws, row, values, widths=None, wrap=True, fill=None, bold_first=False):
    for i, v in enumerate(values, start=1):
        c = ws.cell(row=row, column=i, value=v)
        c.font = F(9.5, bold_first and i == 1)
        c.alignment = Alignment(horizontal="left" if i != 1 else "left",
                                vertical="top", wrap_text=wrap)
        c.border = BORDER
        if fill:
            c.fill = PatternFill("solid", fgColor=fill)
    return row + 1


wb = Workbook()

# ---------------------------------------------------------------- 01 总览
ws = wb.active
ws.title = "01_总览"
W = 4
ws.column_dimensions["A"].width = 22
ws.column_dimensions["B"].width = 30
ws.column_dimensions["C"].width = 30
ws.column_dimensions["D"].width = 34

banner(ws, "《极简塔防》类单机塔防 · 单人 30 天开发工期表", W,
       "项目：卫戍演习计划　|　Unity 2022.3.62f3c1（2D + TMP 3.0.7）　|　1 人 / 28 天 / 约 90 小时")

r = 3
r = section(ws, r, "一、基本假设（不成立请先改这四行）", W)
rows = [
    ("总时长", "4 周 = 28 天，无请假、无加班日", "有中断就把「07 缓冲」那天提前用掉"),
    ("每日投入", "工作日 3h，周末 5h → 每周 25h", "总计划 90h + 10h 缓冲；2h/天 请见「06 风险与取舍」的砍法"),
    ("人员", "1 人，Unity 零基础或刚入门", "学习时间已折算进每日任务，不再单独占用晚上"),
    ("交付物", "可玩 Windows Build（v0.1），不上架 Steam", "上架需 $100 + 商店页 2 周预热，1 个月不现实"),
]
r = header_row(ws, r, ["项目", "取值", "备注"])
for a, b, c in rows:
    r = body(ws, r, [a, b, c], bold_first=True)

r += 1
r = section(ws, r, "二、时间预算：90 小时怎么分", W)
r = header_row(ws, r, ["用途", "小时", "占比", "说明"])
budget = [
    ("学习（跟着当天任务学）", 25, "28%", "每天不超过 45 分钟，只学当天要用的"),
    ("写代码", 45, "50%", "核心系统 + UI + 关卡配置"),
    ("调试 / 修 Bug", 12, "13%", "新人低估这一项，务必留足"),
    ("重构与收尾", 8, "9%", "集中在 D15 一次做完，不要天天重构"),
    ("缓冲", 10, "—", "10h 机动，专治延期"),
]
for a, b, c, d in budget:
    r = body(ws, r, [a, b, c, d], bold_first=True)
r = body(ws, r, ["合计", 90, "100%", "含缓冲共 100h"], fill=C_LIGHT, bold_first=True)

r += 1
r = section(ws, r, "三、范围：先砍，再写", W)
r = header_row(ws, r, ["优先级", "内容", "砍不砍", "理由"])
scope = [
    ("P0 必须", "网格/固定路径、敌人移动与漏怪扣血、3 塔 × 3 级、放置 CD、索敌开火、伤害与死亡、金币闭环、升级 + 合成、5 波 + Boss、胜负、HUD、暂停、存档、Build", "绝不砍", "少任何一条都不叫「能玩」"),
    ("P1 加分", "手绘路径、羁绊加成、第二关、打击感与音效", "D17 前看进度定", "手绘路径是差异化，但也是最大技术风险"),
    ("P2 放弃", "分支升级、无尽模式、多难度、锁卡挑战、皮肤、多语言、成就、Steam 上架", "全部砍掉", "这些属于「第二个 30 天」"),
]
for a, b, c, d in scope:
    r = body(ws, r, [a, b, c, d], bold_first=True)

r += 1
r = section(ws, r, "四、里程碑：四个不可退让的验收点", W)
r = header_row(ws, r, ["里程碑", "日期", "一句话验收", "没达到怎么办"])
ms = [
    ("M0 项目骨架", "D1", "空场景能跑、能提交、目录建好", "当天必须补完，不能拖"),
    ("M1 垂直切片", "D7", "敌人沿路走 + 塔锁定并开火", "砍掉塔的表现，先保逻辑"),
    ("M2 一关可通关", "D14", "从开局到结算 5 波打完", "波次数量降到 3 波"),
    ("M3 内容完整", "D21", "2 关 + Boss + 合成 + 手感", "砍第二关和羁绊"),
    ("M4 可交付", "D28", "干净机器双击 exe 能玩", "砍掉存档，用默认配置"),
]
for a, b, c, d in ms:
    r = body(ws, r, [a, b, c, d], bold_first=True)

r += 1
r = section(ws, r, "五、每日固定节奏（比计划表更重要）", W)
r = header_row(ws, r, ["时段", "做什么", "规则", ""])
routine = [
    ("前 10 分钟", "看昨天的开发日志", "写下今天唯一一个「完成即成功」的目标", ""),
    ("10–100 分钟", "主任务，关掉浏览器和手机", "卡住超过 20 分钟才允许查资料", ""),
    ("100–130 分钟", "只查当前这一个问题的文档", "别看「Unity 教程合集」", ""),
    ("130–160 分钟", "提交代码 + 写 3 行日志 + 截图", "保证随时可以停下、明天能接上", ""),
]
for a, b, c, d in routine:
    r = body(ws, r, [a, b, c, d], bold_first=True)
ws.sheet_view.showGridLines = False
ws.freeze_panes = "A3"

# ---------------------------------------------------------------- 02 日历
ws = wb.create_sheet("02_日历排期")
ws.sheet_view.showGridLines = False
ws.column_dimensions["A"].width = 16
for i in range(2, 9):
    ws.column_dimensions[get_column_letter(i)].width = 24
ws.column_dimensions["I"].width = 18

banner(ws, "28 天日历视图", 9, "底色=当周主题；灰底=缓冲/复盘。每天的「学习点」写在 03_任务明细 里，这里只看节奏")

r = 3
r = 3
CAL = [
    ["D1 环境与项目治理\n3h", "D2 拆解 + 一页纸 GDD\n3h", "D3 C# 与生命周期\n3h", "D4 网格与坐标\n3h", "D5 路径与敌人移动\n3h", "D6 塔与索敌\n3h", "D7 复盘 + M1\n2h"],
    ["D8 子弹与伤害\n3h", "D9 ★数据驱动 SO\n3h", "D10 状态机与流程\n3h", "D11 波次与刷怪\n3h", "D12 经济与建造 UI\n3h", "D13 升级与合成\n3h", "D14 试玩 + M2\n2h"],
    ["D15 ★分层重构\n3h", "D16 对象池与性能\n3h", "D17 羁绊系统\n3h", "D18 手绘路径 Gate\n5h", "D19 Boss 与弹道\n5h", "D20 打击感\n4h", "D21 第二关与平衡\n3h"],
    ["D22 存档与设置\n3h", "D23 菜单与流程\n3h", "D24 Bug 清理\n3h", "D25 构建与兼容\n3h", "D26 文档与复盘\n3h", "D27 缓冲/补漏\n4h", "D28 打包发布\n2h"],
]
days = ["周一", "周二", "周三", "周四", "周五", "周六", "周日"]
header_row(ws, r, ["周次"] + days + ["本周工时"])
r += 1
for i, week in enumerate(CAL):
    c = ws.cell(row=r, column=1, value="第 %d 周" % (i + 1))
    c.font = F(10, True)
    c.fill = PatternFill("solid", fgColor=WEEK_FILL[i + 1])
    c.alignment = Alignment(horizontal="center", vertical="center")
    c.border = BORDER
    total = 0
    for j, txt in enumerate(week):
        c = ws.cell(row=r, column=j + 2, value=txt)
        c.font = F(9)
        c.alignment = Alignment(horizontal="left", vertical="center", wrap_text=True)
        c.border = BORDER
        c.fill = PatternFill("solid", fgColor=WEEK_FILL[i + 1] if "缓冲" not in txt and "复盘" not in txt else "E5E7EB")
        try:
            total += float(txt.split("\n")[1].replace("h", ""))
        except Exception:
            pass
    c = ws.cell(row=r, column=9, value="%dh" % total)
    c.font = F(10, True)
    c.alignment = Alignment(horizontal="center", vertical="center")
    c.border = BORDER
    ws.row_dimensions[r].height = 52
    r += 1

r += 1
r = section(ws, r, "一眼看懂的三条节奏", 9)
for line in [
    "① 每周开局 1 天做计划/重构，周末留给「体量大的事」（手绘路径、Boss、打击感）。",
    "② 每周最后半天固定复盘：演示 → 记 10 条问题 → 决定下周砍什么。",
    "③ 第 4 周不写新功能，只做「能交付」的四件事：存档、菜单、Bug、构建。",
]:
    ws.merge_cells(start_row=r, start_column=1, end_row=r, end_column=9)
    c = ws.cell(row=r, column=1, value=line)
    c.font = F(9.5)
    c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
    ws.row_dimensions[r].height = 20
    r += 1

# ---------------------------------------------------------------- 03 明细
ws = wb.create_sheet("03_任务明细")
ws.sheet_view.showGridLines = False
widths = {"A": 8, "B": 7, "C": 6, "D": 26, "E": 7, "F": 38, "G": 30, "H": 38, "I": 11}
for k, v in widths.items():
    ws.column_dimensions[k].width = v

banner(ws, "逐日任务明细（可直接当看板用）", 9,
       "「学习点」= 今天必须搞懂的 Unity 模块/概念；「验收」不通过就不算完成，别往下走")

TASKS = [
    # (id, week, day, 任务, 工时, 学习点, 产出, 验收)
    ("W1-1", 1, "D1", "环境与项目治理", 3,
     "Editor 界面、Package Manager、Player Settings、Git 基础",
     "Assets/_Project 目录、.gitignore、首次提交、TMP Essentials",
     "新机器 clone 后直接打开无报错"),
    ("W1-2", 1, "D2", "拆解原作 + 一页纸 GDD", 3,
     "系统拆解方法、数值表设计（不写代码的一天）",
     "Docs/GDD.md、Docs/Balance.xlsx v0.1",
     "能用一句话说清「玩家每 30 秒在做什么决策」"),
    ("W1-3", 1, "D3", "C# 与生命周期速成", 3,
     "MonoBehaviour 生命周期、GameObject/Component/Prefab、Time.deltaTime、序列化",
     "3 个练手脚本：物体移动 / 点击生成 / 倒计时",
     "能解释为什么移动必须乘 Time.deltaTime"),
    ("W1-4", 1, "D4", "网格与坐标转换", 3,
     "Vector2/3、世界↔格子坐标、Gizmos、ScreenToWorldPoint",
     "GridMap（尺寸/格子/转换）、GridDebugView、悬停高亮",
     "鼠标指向哪个格子就高亮哪个，边缘无偏移"),
    ("W1-5", 1, "D5", "路径与敌人移动", 3,
     "协程 vs Update、List、MoveTowards、路径点",
     "PathDefinition、EnemyMover、敌人 Prefab",
     "敌人走完 5 点路径，耗时与「长度÷速度」误差 <2%"),
    ("W1-6", 1, "D6", "塔与索敌", 3,
     "Physics2D.OverlapCircle、Layer 矩阵、接口",
     "ITargetable、ITower、TowerTargeting（最前进优先）、射程圈",
     "敌人进圈塔才转火，出圈立即停"),
    ("W1-7", 1, "D7", "复盘 + 里程碑 M1", 2,
     "复盘方法：只记「没做到」和「为什么」",
     "30 秒演示录屏、Docs/WeeklyLog.md、git tag w1",
     "能完整演示：敌人沿路走 + 塔锁定"),
    ("W2-1", 2, "D8", "子弹与伤害结算", 3,
     "协程、事件回调、伤害结算顺序",
     "Projectile（直线/追踪）、扣血、死亡事件、掉金币",
     "击杀后金币 +N，敌人从存活列表移除"),
    ("W2-2", 2, "D9", "★ 数据驱动改造（关键课）", 3,
     "ScriptableObject、CreateAssetMenu、值类型 vs 引用类型",
     "TowerDef / EnemyDef / WaveDef / LevelDef + 对应资产",
     "改 SO 里的攻击力，一行代码不动，游戏表现立刻变"),
    ("W2-3", 2, "D10", "状态机与关卡流程", 3,
     "有限状态机（enum + switch 就够）、事件广播",
     "GameState：Boot/Prepare/Combat/WaveClear/Win/Lose；LevelController",
     "5 波跑完自动结算；基地血归零立刻 Lose，不卡死"),
    ("W2-4", 2, "D11", "波次与刷怪", 3,
     "协程调度、队列、Time.timeScale",
     "WaveSpawner（批次/间隔/数量）、波次倒计时 HUD",
     "改 SO 的波次配置立即生效，不用改代码"),
    ("W2-5", 2, "D12", "经济与建造 UI", 3,
     "uGUI：Canvas/Anchor/RectTransform/LayoutGroup、Button、TextMeshPro",
     "Economy（金币+事件）、建造面板、金币条、建造 CD 遮罩",
     "钱不够按钮变灰；CD 中不可放；卖塔全额返还"),
    ("W2-6", 2, "D13", "升级与合成", 3,
     "数据层级（Lv1→3）、字典查找、UI 拖拽事件",
     "TowerUpgrade（花金币升级）、MergeSystem（同级同种→升阶，属性×2）",
     "两座 Lv1 合成一座 Lv2，占位仍为 1 格"),
    ("W2-7", 2, "D14", "内部试玩 + 里程碑 M2", 2,
     "试玩记录法：只记现象，不记猜测",
     "20 分钟连续试玩记录、10 条问题清单、git tag w2",
     "从开局到结算完整打通一关"),
    ("W3-1", 3, "D15", "★ 分层重构（只做这一次）", 3,
     "分层架构、Assembly Definition、依赖方向、EventBus",
     "Core / Data / Gameplay / UI 四个 asmdef；EventBus 取代直接引用",
     "删掉任意 UI 脚本，逻辑层仍能编译通过"),
    ("W3-2", 3, "D16", "对象池与性能", 3,
     "Profiler、GC Alloc、池化思想",
     "SimplePool（敌人/子弹/飘字）、池化前后 Profiler 截图",
     "100 敌同屏 ≥60fps，每帧 GC Alloc <1KB"),
    ("W3-3", 3, "D17", "羁绊系统", 3,
     "事件驱动的属性重算、属性聚合（基础值 × 加成）",
     "SynergyDef（同系 N 座 → +X%）、StatAggregator",
     "第 3 座火塔上场，全场火塔攻速 +15%；撤掉立即复原"),
    ("W3-4", 3, "D18", "手绘路径（Gate 日，全月的赌注）", 5,
     "鼠标输入、LineRenderer、点吸附、路径合法性校验、动态重算",
     "PathDrawer + 合法性校验（连通/不自交/长度上限）+ 敌人按新路径走",
     "画 3 段折线，敌人严格沿折线走，非法路径有明确提示"),
    ("W3-5", 3, "D19", "Boss 与弹道", 5,
     "多态（接口实现不同弹道）、护甲/减伤公式",
     "Boss（高血量/护甲/阶段）、穿透弹或范围弹",
     "Boss 打不动时，玩家能从界面看懂原因"),
    ("W3-6", 3, "D20", "打击感与反馈", 4,
     "DOTween 或协程动画、Camera Shake、AudioSource、粒子",
     "伤害飘字、命中闪白、震屏、3 个音效、波次提示动画",
     "静音状态下仍能感知命中；开声音不刺耳"),
    ("W3-7", 3, "D21", "第二关与平衡", 3,
     "关卡配置、数值迭代（用表格算 TTK，别靠手感）",
     "Level_02（不同路径形状 + 敌人组合）、数值 v1.0",
     "新手 3 次内能过第 1 关，第 2 关需要动脑"),
    ("W4-1", 4, "D22", "存档与设置", 3,
     "JsonUtility、Application.persistentDataPath、异常兜底",
     "SaveSystem（进度/最高波/音量）、设置面板",
     "退出重进进度还在；删掉存档文件也不崩"),
    ("W4-2", 4, "D23", "菜单与流程串联", 3,
     "SceneManager、DontDestroyOnLoad、暂停（timeScale=0）",
     "主菜单 → 选关 → 游戏 → 结算 → 返回；ESC 暂停菜单",
     "全流程无死路，任何界面都能回到主菜单"),
    ("W4-3", 4, "D24", "Bug 清理日", 3,
     "边界条件测试：0 金币 / 满塔位 / 连点 / 暂停中操作",
     "问题清单逐条关闭、代码注释补齐",
     "20 分钟连续游玩零报错"),
    ("W4-4", 4, "D25", "构建与兼容", 3,
     "Build Settings、Player Settings、分辨率与画质、日志输出",
     "Windows x64 Build（含 Development 版）",
     "另一台没有 Unity 的电脑双击能玩"),
    ("W4-5", 4, "D26", "文档与复盘", 3,
     "README 写法、Postmortem 结构",
     "README.md（玩法/操作/构建）、Docs/Postmortem.md",
     "别人照 README 能跑起来"),
    ("W4-6", 4, "D27", "缓冲 / 补漏", 4,
     "—",
     "上两周遗留问题清零",
     "问题看板全绿；否则今天砍功能而不是延期"),
    ("W4-7", 4, "D28", "打包与发布", 2,
     "版本号规范、压缩包结构",
     "v0.1 zip、60 秒演示、下个 30 天清单、git tag v0.1",
     "交付物齐全：exe + 文档 + 演示"),
]

r = 3
header_row(ws, r, ["编号", "周", "天", "任务", "工时", "学习点（今天要搞懂的）", "产出", "验收标准", "状态"])
r += 1
first_data = r
cur_week = None
for t in TASKS:
    if t[1] != cur_week:
        cur_week = t[1]
        title_map = {1: "W1　地基与垂直切片（目标：一周结束能演示「怪走路 + 塔开火」）",
                     2: "W2　战斗闭环（目标：能完整通关一关）",
                     3: "W3　系统化与差异化（目标：像游戏而不是 Demo）",
                     4: "W4　可交付（目标：干净电脑双击能玩）"}
        ws.merge_cells(start_row=r, start_column=1, end_row=r, end_column=9)
        c = ws.cell(row=r, column=1, value=title_map[cur_week])
        c.font = F(10, True, "111827")
        c.fill = PatternFill("solid", fgColor=WEEK_FILL[cur_week])
        c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
        ws.row_dimensions[r].height = 24
        r += 1
    vals = [t[0], "W%d" % t[1], t[2], t[3], "%dh" % t[4], t[5], t[6], t[7], "未开始"]
    for i, v in enumerate(vals, start=1):
        c = ws.cell(row=r, column=i, value=v)
        c.font = F(9)
        c.alignment = Alignment(horizontal="center" if i in (1, 2, 3, 5, 9) else "left",
                                vertical="top", wrap_text=True)
        c.border = BORDER
        if i == 9:
            c.fill = PatternFill("solid", fgColor="FEF9C3")
    ws.row_dimensions[r].height = 42
    r += 1

dv = DataValidation(type="list", formula1='"未开始,进行中,已完成,已砍掉"', allow_blank=False)
ws.add_data_validation(dv)
dv.add("I%d:I%d" % (first_data, r - 1))

# 合计行
r += 1
ws.merge_cells(start_row=r, start_column=1, end_row=r, end_column=4)
c = ws.cell(row=r, column=1, value="合计")
c.font = F(10, True)
c.alignment = Alignment(horizontal="right", vertical="center")
ws.merge_cells(start_row=r, start_column=5, end_row=r, end_column=9)
c = ws.cell(row=r, column=5, value="90h　（28 个任务日 + 10h 机动缓冲 = 100h）")
c.font = F(10, True)
c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
ws.freeze_panes = "A4"

# ---------------------------------------------------------------- 04 学习清单
ws = wb.create_sheet("04_模块学习清单")
ws.sheet_view.showGridLines = False
for k, v in {"A": 5, "B": 22, "C": 48, "D": 12, "E": 20, "F": 38, "G": 24}.items():
    ws.column_dimensions[k].width = v
banner(ws, "Unity 模块学习清单：什么时候学、学到什么程度", 7,
       "★ = 决定项目能不能维护的三个点；其余「会用就行」，不要系统性啃教程")
r = 3
header_row(ws, r, ["", "模块", "必须搞懂的概念", "学习日", "用在哪", "掌握标准（能做什么）", "资源"])
r += 1
LEARN = [
    ("", "Editor 与项目管理", "Hub、Package Manager、Player Settings、场景/Prefab、Console", "D1", "全局", "能新建场景、建目录、打包一次", "Unity 官方文档"),
    ("", "C# 语言基础", "类/接口/继承、属性、事件、泛型、集合、协程", "D3 起持续", "全局", "能读懂自己一周前写的代码", "Unity C# 脚本基础"),
    ("", "生命周期与执行顺序", "Awake/OnEnable/Start/Update/FixedUpdate/LateUpdate/OnDestroy", "D3", "全局", "能说出任意两个脚本谁先执行", "官方执行顺序图"),
    ("", "坐标与数学", "Vector2/3、Lerp、MoveTowards、角度、世界↔屏幕↔格子", "D4–D6", "网格/移动/索敌", "手写坐标转换零误差", "Catlike Coding"),
    ("", "物理 2D", "Collider2D、OverlapCircle、Layer 矩阵、Raycast", "D6", "索敌/命中判定", "不用触发器也能查周边敌人", "Physics2D 文档"),
    ("★", "ScriptableObject", "数据资产、CreateAssetMenu、运行时只读、引用共享", "D9", "全部数值与配置", "改数值不改代码", "官方 SO 教程"),
    ("★", "事件与解耦", "C# event/Action、订阅与成对解绑、EventBus", "D10 / D15", "UI ↔ 逻辑", "UI 层不 using 逻辑层", "Brackeys 事件总线"),
    ("", "状态机", "enum 状态机、进入/退出动作、转移条件、非法转移拦截", "D10", "关卡流程", "能画出完整状态图并解释每条边", "自写 100 行即可"),
    ("", "uGUI + TextMeshPro", "Canvas 模式、Anchor 与 RectTransform、LayoutGroup、Button、TMP 字体", "D12", "全部 UI", "16:9 与 16:10 下不歪不重叠", "官方 UI 教程"),
    ("★", "对象池与性能", "Profiler、GC Alloc、Instantiate 开销、复用", "D16", "敌人/子弹/飘字", "100 敌同屏稳定 60fps", "官方 Object Pooling"),
    ("", "输入", "Input.mousePosition、ScreenToWorldPoint、拖拽、高 DPI", "D18", "手绘路径/放塔", "4K 屏下点击不偏移", "Input 文档"),
    ("", "音频", "AudioSource、2D 音效、音量与混音", "D20", "打击反馈", "叠加 10 个音效不爆音", "Audio 文档"),
    ("", "序列化与存档", "JsonUtility、persistentDataPath、版本字段、异常兜底", "D22", "存档", "坏档能自动回默认值", "官方存档教程"),
    ("", "构建与发布", "Build Settings、Player Settings、分辨率、日志", "D25", "交付", "干净机器可运行", "Build 文档"),
]
for m in LEARN:
    for i, v in enumerate(["", m[1], m[2], m[3], m[4], m[5], m[6]], start=1):
        pass
    vals = ["★" if m[0] == "★" else "", m[1], m[2], m[3], m[4], m[5], m[6]]
    for i, v in enumerate(vals, start=1):
        c = ws.cell(row=r, column=i, value=v)
        c.font = F(9)
        c.alignment = Alignment(horizontal="center" if i in (1, 4) else "left", vertical="top", wrap_text=True)
        c.border = BORDER
        if i == 1 and v == "★":
            c.fill = PatternFill("solid", fgColor="FDE68A")
            c.font = F(11, True, "B45309")
    ws.row_dimensions[r].height = 38
    r += 1

r += 1
ws.merge_cells(start_row=r, start_column=1, end_row=r, end_column=7)
c = ws.cell(row=r, column=1, value="学习纪律：每天学习时间 ≤45 分钟；只学「今天任务要用到的那一小块」；学完立刻写 10 行代码验证，不做笔记搬运。")
c.font = F(9, False, C_SUB)
c.alignment = Alignment(horizontal="left", vertical="center", indent=1)

# ---------------------------------------------------------------- 05 架构
ws = wb.create_sheet("05_架构与规范")
ws.sheet_view.showGridLines = False
ws.column_dimensions["A"].width = 26
ws.column_dimensions["B"].width = 100
banner(ws, "工程架构与可维护性规范（直接抄进项目）", 2,
       "原则只有一条：数值在数据里，逻辑在系统里，表现只负责显示")
r = 3
ARCH = [
    ("S", "一、目录结构", ""),
    ("", "Assets/_Project/", "所有自制资源放这里，与插件、官方示例隔离"),
    ("", "├ Art/", "贴图、字体、材质，按功能分子目录（Tower/Enemy/FX/UI）"),
    ("", "├ Audio/", "SFX 与 BGM 分开放"),
    ("", "├ Data/", "全部 ScriptableObject 资产：Towers/ Enemies/ Waves/ Levels/ Synergies/"),
    ("", "├ Prefabs/", "Towers/ Enemies/ Projectiles/ FX/ UI/"),
    ("", "├ Scenes/", "Boot / MainMenu / Game —— 只保留 3 个场景，减少串联成本"),
    ("", "├ Scripts/Core/", "GameLoop、EventBus、Pool、SaveSystem、FSM、ServiceLocator"),
    ("", "├ Scripts/Data/", "Def 数据类 + Runtime 模型（纯 C#，不继承 MonoBehaviour）"),
    ("", "├ Scripts/Gameplay/", "Grid、Path、Tower、Enemy、Projectile、Combat、Economy、Wave、Merge、Synergy"),
    ("", "├ Scripts/UI/", "HUD、BuildPanel、Menus"),
    ("", "├ Scripts/Editor/", "SO 校验工具、数值导出、批量生成（编辑器专用）"),
    ("", "└ Settings/", "画质、分辨率、输入配置"),
    ("S", "二、程序集划分（asmdef）", ""),
    ("", "Game.Core", "零依赖。事件、池、存档、工具。任何人可引用，它不引用任何人"),
    ("", "Game.Data", "依赖 Core。只放 Def 与纯 C# 模型，禁止 UnityEngine 之外的依赖"),
    ("", "Game.Gameplay", "依赖 Core + Data。所有玩法逻辑"),
    ("", "Game.UI", "依赖 Core + Data。只读数据、只订阅事件，不许 using Game.Gameplay"),
    ("", "Game.Editor", "Editor only。校验与工具，不进包体"),
    ("", "依赖方向（硬规则）", "UI → Core/Data；Gameplay → Core/Data；Data → Core；Core → 无。反向引用一律视为 Bug"),
    ("S", "三、分层：数据 / 逻辑 / 表现", ""),
    ("", "数据层 Def", "TowerDef（SO）：名称、图标、各等级数值、弹道类型、羁绊标签 —— 策划能直接在 Inspector 调"),
    ("", "逻辑层 Runtime", "TowerRuntime（普通 C# 类）：当前等级、冷却、目标、累计伤害。可被单元测试，不依赖场景"),
    ("", "表现层 View", "TowerView（MonoBehaviour）：只负责把 Runtime 的状态画出来、播动画，不含任何数值计算"),
    ("", "好处", "改手感只动 SO；改规则只动 Runtime；改美术只动 View。三者互不牵连"),
    ("S", "四、编码规范", ""),
    ("", "命名", "类 PascalCase；接口 I 开头；私有字段 _camelCase；事件 OnXxx；数据类 XxxDef；表现类 XxxView；系统类 XxxSystem"),
    ("", "文件", "一个文件一个 public 类，文件名 = 类名；超过 300 行的类必须拆"),
    ("", "字段", "禁止 public 字段（SO 配置除外）；一律 [SerializeField] private"),
    ("", "数值", "禁止魔法数字。所有数值要么进 SO，要么进 const，要么进静态配置类"),
    ("", "查找", "禁止 GameObject.Find、FindObjectOfType、SendMessage、字符串标签；一律序列化引用或注册表"),
    ("", "事件", "订阅与解绑必须成对（OnEnable/OnDisable）；禁止匿名 lambda 订阅无法解绑"),
    ("", "单例", "只允许 1 个（GameRoot），其余用 ServiceLocator 或直接注入"),
    ("", "注释", "只注释「为什么」，不注释「是什么」；每个系统类顶部写 3 行职责说明"),
    ("S", "五、Git 与交付", ""),
    ("", "分支", "main 永远可玩；功能开 feat/xxx；不合并半成品"),
    ("", "提交", "每天至少 1 次；格式 feat(tower): 支持两塔合成 / fix(ui): 金币不刷新"),
    ("", "打标签", "每周日 tag w1…w4；发布 tag v0.1"),
    ("", "大文件", "美术资源超过 50MB 再考虑 Git LFS，1 个月内不用管"),
    ("S", "六、完成定义（DoD）—— 每个任务必须同时满足", ""),
    ("", "1", "Play 模式跑通，Console 无红色报错"),
    ("", "2", "达到该任务的「验收标准」并能演示给别人看"),
    ("", "3", "没有新增硬编码数值"),
    ("", "4", "已提交，并在 WeeklyLog 写一行"),
    ("S", "七、省时间的调试设施（第 1 周就做，后面天天用）", ""),
    ("", "DevPanel（F1）", "加钱、秒刷下一波、基地无敌、显示路径点/射程/索敌目标、加速 ×3"),
    ("", "统计浮层", "当前 FPS、存活敌人数、对象池占用、本局金币曲线"),
    ("", "测试", "3–5 个 EditMode 测试：伤害公式、合成结果、波次解析、存档序列化。只测纯逻辑，不测 MonoBehaviour"),
]
for row in ARCH:
    if row[0] == "S":
        ws.merge_cells(start_row=r, start_column=1, end_row=r, end_column=2)
        c = ws.cell(row=r, column=1, value=row[1])
        c.font = F(11, True, "FFFFFF")
        c.fill = PatternFill("solid", fgColor=C_HEAD)
        c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
        ws.row_dimensions[r].height = 26
    else:
        for i, v in enumerate([row[1], row[2]], start=1):
            c = ws.cell(row=r, column=i, value=v)
            c.font = F(9.5, i == 1)
            c.alignment = Alignment(horizontal="left", vertical="top", wrap_text=True)
            c.border = BORDER
            if i == 1:
                c.fill = PatternFill("solid", fgColor=C_LIGHT)
        ws.row_dimensions[r].height = 22 if len(row[2]) < 50 else 32
    r += 1

# ---------------------------------------------------------------- 06 风险
ws = wb.create_sheet("06_风险与取舍")
ws.sheet_view.showGridLines = False
for k, v in {"A": 24, "B": 50, "C": 10, "D": 10, "E": 46}.items():
    ws.column_dimensions[k].width = v
banner(ws, "风险清单与「时间不够怎么砍」", 5, "每条风险都配了触发点和动作，到了那天不用再纠结")
r = 3
header_row(ws, r, ["风险", "具体表现", "概率", "影响", "对策 / 触发点"])
r += 1
RISK = [
    ("范围蔓延（头号杀手）", "第 3 天想做分支升级，第 10 天想做无尽模式", "高", "致命", "D3 冻结 P0；之后每加一个功能，必须删掉等量的另一个"),
    ("手绘路径做不出来", "路径校验、自交判断、敌人重算卡住两天", "中", "高", "D18 设为 Gate：当天 22:00 未通过 → 立刻回退固定路径，时间还给打磨"),
    ("学习时间侵蚀开发", "一刷教程两小时，代码一行没写", "高", "中", "每天学习 ≤45min；只查当前这一个问题；不许看「合集」"),
    ("数值失衡", "第 3 波必崩或全程无压力", "中", "中", "用表格算 TTK（击杀所需时间），每周只调 2 次，不靠手感"),
    ("重构上瘾", "每天改架构，永远没有可玩版本", "中", "中", "只在 D15 集中重构一次；其余时间发现问题先记 TODO"),
    ("倦怠 / 中断", "第 12 天断更，项目死亡", "中", "高", "每天 30min 收尾提交，保证「随时能停、随时能接」；周末留半天不碰代码"),
    ("性能", "200 敌同屏掉到 20fps", "低", "中", "D16 做池化 + 100 敌压测；1 个月内不会更糟"),
    ("存档 / 构建踩坑", "最后一天发现打包黑屏", "中", "高", "构建提前到 D25，且每周日都打一次包验证"),
]
for a, b, c, d, e in RISK:
    for i, v in enumerate([a, b, c, d, e], start=1):
        cell = ws.cell(row=r, column=i, value=v)
        cell.font = F(9.5, i == 1)
        cell.alignment = Alignment(horizontal="center" if i in (3, 4) else "left", vertical="top", wrap_text=True)
        cell.border = BORDER
    ws.row_dimensions[r].height = 40
    r += 1

r += 1
r = section(ws, r, "时间不够时，按这个顺序砍（从上往下）", 5)
r = header_row(ws, r, ["顺序", "砍什么", "", "", "代价"])
cut = [
    ("1", "Boss 与第二关", "", "", "内容变薄，但闭环完整"),
    ("2", "打击感、音效", "", "", "体验变糙，不影响可玩"),
    ("3", "羁绊系统", "", "", "策略深度下降，数值仍可玩"),
    ("4", "手绘路径（退回固定路径）", "", "", "差异化消失，但 100% 能交付"),
    ("5", "存档", "", "", "每次从第一关玩，可接受"),
    ("✗", "绝不砍：合成、经济闭环、胜负判定", "", "", "这三个是游戏本体"),
]
for a, b, c, d, e in cut:
    ws.merge_cells(start_row=r, start_column=2, end_row=r, end_column=4)
    for i, v in enumerate([a, b, e], start=1):
        cell = ws.cell(row=r, column=i if i < 3 else 5, value=v)
        cell.font = F(9.5, i == 1)
        cell.alignment = Alignment(horizontal="center" if i == 1 else "left", vertical="center", wrap_text=True)
        cell.border = BORDER
    ws.row_dimensions[r].height = 24
    r += 1

r += 1
r = section(ws, r, "可用时间不同 → 计划怎么缩放", 5)
r = header_row(ws, r, ["每天可投入", "总工时", "调整方式", "", ""])
scale = [
    ("1.5–2 小时", "约 55h", "只做 P0，砍掉全部 P1；28 天变 5 周更现实", "", ""),
    ("3 小时", "约 90h", "本表原样执行（工作日 3h + 周末 5h）", "", ""),
    ("5 小时以上", "约 140h", "加：分支升级、无尽模式、第三关；不要加新机制以外的系统", "", ""),
]
for a, b, c, d, e in scale:
    ws.merge_cells(start_row=r, start_column=3, end_row=r, end_column=5)
    for i, v in enumerate([a, b, c], start=1):
        cell = ws.cell(row=r, column=i if i < 3 else 3, value=v)
        cell.font = F(9.5, i == 1)
        cell.alignment = Alignment(horizontal="center" if i < 3 else "left", vertical="center", wrap_text=True)
        cell.border = BORDER
    ws.row_dimensions[r].height = 24
    r += 1

for sheet in wb.worksheets:
    sheet.sheet_properties.tabColor = C_ACCENT

wb.save(OUT)
print("saved:", OUT, os.path.getsize(OUT))