# -*- coding: utf-8 -*-
"""把逐日小任务清单追加为 07_每日小任务 工作表（只改这一个 xlsx）"""
import glob
import openpyxl
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter
from openpyxl.worksheet.datavalidation import DataValidation
from openpyxl.worksheet.properties import PageSetupProperties
from openpyxl.formatting.rule import FormulaRule

FONT = "Microsoft YaHei"
DARK = "1F2937"
HEAD = "374151"
DAYFILL = "F1F5F9"
THIN = Side(style="thin", color="D1D5DB")
MED = Side(style="medium", color="94A3B8")
BORDER = Border(left=THIN, right=THIN, top=THIN, bottom=THIN)


def F(size=9, bold=False, color="111827"):
    return Font(name=FONT, size=size, bold=bold, color=color)


DAYS = [
    ("11.14", "周六", "D1", "工期安排与项目骨架", 5, "Package Manager、Player Settings、Git 基本流程",
     "空项目能打包、能提交、README 能让人跑起来", [
         ("把 30 天清单贴进 README，标红 5 个里程碑", "30min"),
         ("建目录 Assets/_Project/{Art,Audio,Data,Prefabs,Scenes,Scripts,Settings}", "40min"),
         ("Git：.gitignore、首次提交、main + dev 两条分支", "30min"),
         ("一页纸 GDD + 数值表 v0.1（8 张卡、4 种敌人、10 波）", "2h"),
         ("TMP 导入、分辨率 1920×1080、确认 2D 模板", "40min"),
         ("收尾：提交 + 写「怎么跑」", "30min"),
     ]),
    ("11.15", "周日", "D2", "基本地图与地块填充", 5, "Vector2/3、世界↔格子坐标转换、Gizmos、枚举序列化",
     "点哪格改哪格，边缘不偏移", [
         ("MapGrid：宽高、格边长、世界↔格子双向转换", "1.5h"),
         ("场景生成 14×9 网格，Gizmos 画格子线 + 边框", "1h"),
         ("Tile 结构体：坐标 + 类型枚举（空地/路径/建造位/障碍）", "1h"),
         ("鼠标悬停高亮 + 左键切换地块类型", "1h"),
         ("提交 + 截图存 Docs/", "30min"),
     ]),
    ("11.16", "周一", "D3", "地块类型与对象池", 3, "对象池思想、GC 概念",
     "能说清「池子解决什么问题」；正式池化排在 12.01", [
         ("4 种地块各自的占位美术 + 颜色区分", "1h"),
         ("地块合法性校验：建造位只能放建造位", "40min"),
         ("了解对象池：手写 20 行简易池，复用 50 个方块", "50min"),
         ("提交 + 记录「为什么现在不做正式池化」", "30min"),
     ]),
    ("11.17", "周二", "D4", "敌人：数据、生成、外观", 3, "类与构造、事件、List 管理",
     "刷 10 个不死、能一次性清空", [
         ("EnemyDef：名称 / 血量 / 速度 / 赏金 / 是否 Boss", "50min"),
         ("Enemy 运行时类：当前血量、受伤、死亡事件", "50min"),
         ("生成器：按配置在出生点刷 10 个占位方块", "50min"),
         ("提交", "30min"),
     ]),
    ("11.18", "周三", "D5", "卡牌：数据、手牌、费用", 3, "uGUI 布局组、ScriptableObject 雏形、UI 事件",
     "点牌能选中、钱不够灰掉", [
         ("CardData：名称 / 费用 / 目标类型 / 效果参数", "50min"),
         ("手牌区 UI：5 张牌、横排布局", "1h"),
         ("抽牌 + 弃牌 + 费用扣减", "50min"),
         ("提交", "20min"),
     ]),
    ("11.19", "周四", "D6", "卡牌攻击与结算", 3, "伤害管线、事件解耦",
     "一张牌打死一个敌人，金币 +N", [
         ("选牌 → 选目标地块 → 生效", "1h"),
         ("伤害结算：伤害 = 基础 × 倍率 - 护甲，写成独立公式", "1h"),
         ("敌人死亡 → 掉金币 → 从列表移除", "40min"),
         ("提交", "20min"),
     ]),
    ("11.20", "周五", "D7", "寻路模块", 3, "BFS / 队列、网格寻路、路径点",
     "任意两点能算出通路，无解时有提示", [
         ("网格 BFS 最短路（4 邻接），返回格子序列", "1h"),
         ("格子序列 → 世界坐标路径点表", "50min"),
         ("路径可视化：LineRenderer 画出敌人将走的线", "50min"),
         ("提交", "20min"),
     ]),
    ("11.21", "周六", "D8", "敌人移动与终点扣血", 5, "协程、状态同步",
     "改地块后敌人立刻改道，不穿墙", [
         ("敌人按路径点 MoveTowards 匀速前进", "1.5h"),
         ("到达终点 → 基地血量 -1 → 销毁", "1h"),
         ("动态重算：地块变化后所有敌人重寻路", "1.5h"),
         ("基地血 UI + 归零提示", "40min"),
         ("提交", "20min"),
     ]),
    ("11.22", "周日", "D9", "整合与复盘（M2）", 5, "试玩记录法：只记现象，不记猜测",
     "从头玩 5 分钟不出红错", [
         ("串成完整流程：加载地图 → 出牌 → 打怪 → 怪到终点", "1.5h"),
         ("20 分钟连续试玩，记 10 条问题", "1h"),
         ("修掉最刺眼的 3 个问题", "2h"),
         ("录 30 秒演示、写周日志、tag w1", "30min"),
     ]),
    ("11.23", "周一", "D10", "★ 数据驱动改造", 3, "ScriptableObject、CreateAssetMenu、引用 vs 值",
     "改 SO 的攻击力，代码一行不动，表现立刻变", [
         ("敌人 / 卡牌 / 地块 / 波次的数字全部搬进 ScriptableObject", "1.5h"),
         ("建 Data/{Enemies,Cards,Tiles,Waves}/ 资产目录", "30min"),
         ("代码里删除所有硬编码数值", "50min"),
         ("提交", "10min"),
     ]),
    ("11.24", "周二", "D11", "出牌与建造 UI", 3, "射线检测、UI 与场景交互",
     "非法位置和费用不足都有明确提示", [
         ("点卡 → 格子高亮可放置范围", "1h"),
         ("放置确认 / 右键取消", "50min"),
         ("费用不足、位置非法的灰显与提示", "50min"),
         ("提交", "20min"),
     ]),
    ("11.25", "周三", "D12", "经济系统", 3, "事件驱动的数值变化",
     "卖牌不亏钱，可以零成本试错", [
         ("Economy：金币、收入、支出，全走事件", "1h"),
         ("金币条 + 增减飘字", "1h"),
         ("出售全额返还", "50min"),
         ("提交", "10min"),
     ]),
    ("11.26", "周四", "D13", "波次系统", 3, "协程调度、队列",
     "改波次配置立即生效，不用改代码", [
         ("WaveDef：批次、数量、间隔、奖励", "1h"),
         ("WaveSpawner 按配置刷怪 + 波次倒计时", "1h"),
         ("波次进度 HUD（第 1 波 3/10）", "50min"),
         ("提交", "10min"),
     ]),
    ("11.27", "周五", "D14", "状态机与关卡流程", 3, "enum 状态机、事件广播",
     "任何操作都不会让流程卡死", [
         ("GameState：Boot / Prepare / Combat / Settle / Win / Lose", "1h"),
         ("LevelController 串起状态转移", "1h"),
         ("非法转移拦截 + 暂停", "50min"),
         ("提交", "10min"),
     ]),
    ("11.28", "周六", "D15", "胜负与结算", 5, "场景切换、数据统计",
     "一局能从开局走到结算再重开", [
         ("基地血归零 → Lose；波次清空 → Win", "1h"),
         ("结算界面：存活波数、击杀数、金币曲线", "2h"),
         ("重开 / 返回主菜单", "1h"),
         ("整体联调", "40min"),
         ("提交", "20min"),
     ]),
    ("11.29", "周日", "D16", "试玩与复盘（M3）", 5, "问题排序：按「影响可玩性」而非「改起来简单」",
     "别人不看说明能玩明白", [
         ("完整打通一关，计时", "1h"),
         ("记 10 条问题，按影响可玩性排序", "1h"),
         ("修前 3 条", "2h"),
         ("周日志 + tag w2", "1h"),
     ]),
    ("11.30", "周一", "D17", "★ 分层重构（全月只做这一次）", 3, "asmdef、依赖方向、EventBus",
     "删掉任意 UI 脚本，逻辑层仍能编译", [
         ("拆 Core / Data / Gameplay / UI 四个 asmdef", "1.5h"),
         ("加 EventBus，UI 与逻辑层解耦", "1h"),
         ("删掉 UI 对 Gameplay 的 using", "30min"),
     ]),
    ("12.01", "周二", "D18", "对象池与性能", 3, "Profiler、GC Alloc、池化",
     "100 敌同屏 ≥60fps，每帧 GC <1KB", [
         ("SimplePool：敌人、飘字、子弹三类", "1.5h"),
         ("把 11.16 的简易池替换掉", "50min"),
         ("Profiler 压测 100 敌同屏", "40min"),
     ]),
    ("12.02", "周三", "D19", "升级与合成", 3, "数据层级、字典查找",
     "合成后占位仍是 1 格", [
         ("卡牌升级：花金币升星，属性成长表", "1h"),
         ("合成：两座同级同名 → 升一阶，属性翻倍", "1.5h"),
         ("合成动画 / 提示", "30min"),
     ]),
    ("12.03", "周四", "D20", "标签与羁绊", 3, "事件驱动的属性重算、聚合",
     "上第 3 张火牌，全场火系 +15%，撤掉即复原", [
         ("CardTag（火 / 冰 / 炮）与聚合器", "1h"),
         ("同标签 N 张 → 全队 +X%", "1h"),
         ("加成来源可视化", "1h"),
     ]),
    ("12.04", "周五", "D21", "打击感", 3, "DOTween / 协程动画、Camera Shake、AudioSource",
     "静音也能感知命中", [
         ("伤害飘字 + 命中闪白", "1h"),
         ("震屏 + 死亡碎裂", "1h"),
         ("3 个音效（出牌 / 命中 / 漏怪）", "1h"),
     ]),
    ("12.05", "周六", "D22", "Boss", 5, "多态、护甲 / 减伤公式、阶段状态",
     "玩家能看懂「为什么这刀没伤害」", [
         ("Boss 数据：高血、护甲、阶段", "1.5h"),
         ("阶段转换：半血狂暴", "1.5h"),
         ("Boss 血条 + 护甲可视化", "1h"),
         ("打不动时给玩家明确原因", "1h"),
     ]),
    ("12.06", "周日", "D23", "第二关与平衡（M4）", 5, "用表格算 TTK，不靠手感",
     "两关难度有明显区分", [
         ("第二关地图 + 敌人组合", "2h"),
         ("数值迭代：算 TTK 并改表，不改代码", "1.5h"),
         ("通关测试：新手 3 次内过第一关", "1.5h"),
     ]),
    ("12.07", "周一", "D24", "存档", 3, "JsonUtility、persistentDataPath、异常兜底",
     "删掉存档文件也不崩", [
         ("SaveSystem：通关进度、最高波、音量", "1.5h"),
         ("写入 persistentDataPath，带版本字段", "1h"),
         ("坏档兜底：读失败给默认值", "30min"),
     ]),
    ("12.08", "周二", "D25", "菜单与流程", 3, "SceneManager、DontDestroyOnLoad、timeScale",
     "任何界面都能回到主菜单", [
         ("主菜单 → 选关 → 游戏 → 结算 → 返回", "1.5h"),
         ("ESC 暂停菜单", "1h"),
         ("全流程死路排查", "30min"),
     ]),
    ("12.09", "周三", "D26", "Bug 清理", 3, "边界条件测试",
     "连玩 20 分钟零报错", [
         ("照前两周的问题清单逐条关闭", "1.5h"),
         ("边界：0 金币 / 满格 / 连点 / 暂停中操作", "1h"),
         ("补注释", "30min"),
     ]),
    ("12.10", "周四", "D27", "构建", 3, "Build / Player Settings、分辨率、日志",
     "双击能玩，不报缺资源", [
         ("Build Settings + Player Settings", "1h"),
         ("出 Windows x64 包，含 Development 版", "1h"),
         ("在没装 Unity 的电脑上试跑", "1h"),
     ]),
    ("12.11", "周五", "D28", "文档与复盘", 3, "README 写法、Postmortem 结构",
     "别人照 README 能跑起来", [
         ("README：玩法 / 操作 / 构建步骤", "1.5h"),
         ("Postmortem：做对的、做错的、下月计划", "1h"),
         ("代码注释补齐", "30min"),
     ]),
    ("12.12", "周六", "D29", "缓冲", 5, "优先级判断：砍功能而不是延期",
     "遗留问题清零", [
         ("清空遗留问题看板", "2h"),
         ("只允许「砍功能」，不允许「延期」", "2h"),
         ("补齐演示素材", "1h"),
     ]),
    ("12.13", "周日", "D30", "打包发布", 5, "版本号规范、交付清单",
     "exe + 文档 + 演示三件齐", [
         ("版本号 v0.1 + tag", "30min"),
         ("出 zip：exe + 说明 + 存档说明", "1h"),
         ("60 秒演示录制", "1.5h"),
         ("下个 30 天清单", "1h"),
         ("干净机器复测", "1h"),
     ]),
]

path = glob.glob("卫戍演习计划_30天工期表.xlsx")
if not path:
    raise SystemExit("找不到 xlsx")
wb = openpyxl.load_workbook(path[0])
if "07_每日小任务" in wb.sheetnames:
    del wb["07_每日小任务"]

ws = wb.create_sheet("07_每日小任务")
total_items = sum(len(d[7]) for d in DAYS)
total_h = sum(d[4] for d in DAYS)

widths = {"A": 8, "B": 6, "C": 5.5, "D": 22, "E": 52, "F": 8, "G": 34, "H": 10}
for k, v in widths.items():
    ws.column_dimensions[k].width = v

ws.merge_cells("A1:H1")
c = ws["A1"]
c.value = "每日小任务清单　11.14 – 12.13（30 天 / %d 项 / 约 %dh）" % (total_items, total_h)
c.font = Font(name=FONT, size=15, bold=True, color="FFFFFF")
c.fill = PatternFill("solid", fgColor=DARK)
c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
ws.row_dimensions[1].height = 36

ws.merge_cells("A2:H2")
c = ws["A2"]
c.value = ("每完成一项，把最后一列改成「已完成」，整行会自动变绿。★ 标记的两天（D10 数据驱动、D17 分层重构）是全月最关键的节点，"
          "验收不过就不要往下走。")
c.font = F(9, False, "6B7280")
c.alignment = Alignment(horizontal="left", vertical="center", indent=1)
ws.row_dimensions[2].height = 22

headers = ["日期", "星期", "天次", "当日主题", "具体小内容（按顺序做）", "时长", "学习点 / 过关标志", "状态"]
for i, h in enumerate(headers, start=1):
    cell = ws.cell(row=3, column=i, value=h)
    cell.font = F(9.5, True, "FFFFFF")
    cell.fill = PatternFill("solid", fgColor=HEAD)
    cell.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
    cell.border = BORDER
ws.row_dimensions[3].height = 28

r = 4
first_data = r
for idx, (date, wd, tag, theme, hours, learn, pass_cond, items) in enumerate(DAYS):
    start = r
    n = len(items)
    end = start + n - 1
    tint = "FFFFFF" if idx % 2 == 0 else "FAFAFA"

    for j, (text, dur) in enumerate(items):
        row = start + j
        c = ws.cell(row=row, column=5, value="%s %s" % ("①②③④⑤⑥"[j], text))
        c.font = F(9)
        c.alignment = Alignment(horizontal="left", vertical="center", wrap_text=True)
        c.fill = PatternFill("solid", fgColor=tint)
        c.border = BORDER

        c = ws.cell(row=row, column=6, value=dur)
        c.font = F(9, False, "6B7280")
        c.alignment = Alignment(horizontal="center", vertical="center")
        c.fill = PatternFill("solid", fgColor=tint)
        c.border = BORDER

        c = ws.cell(row=row, column=8, value="未完成")
        c.font = F(9)
        c.alignment = Alignment(horizontal="center", vertical="center")
        c.border = BORDER
        ws.row_dimensions[row].height = 30

    # 日期/星期/天次/主题（纵向合并）
    for col, val, bold, size in [(1, date, True, 9.5), (2, wd, False, 9), (3, tag, False, 9), (4, theme, True, 9)]:
        c = ws.cell(row=start, column=col, value=val)
        c.font = F(size, bold)
        c.alignment = Alignment(horizontal="center" if col in (1, 2, 3) else "left",
                                vertical="center", wrap_text=True, indent=0 if col != 4 else 1)
        c.fill = PatternFill("solid", fgColor=DAYFILL)
        c.border = BORDER
    # 学习点 / 过关
    c = ws.cell(row=start, column=7, value="学：%s\n过关：%s" % (learn, pass_cond))
    c.font = F(8.5)
    c.alignment = Alignment(horizontal="left", vertical="center", wrap_text=True, indent=1)
    c.fill = PatternFill("solid", fgColor=DAYFILL)
    c.border = BORDER

    if n > 1:
        for col in (1, 2, 3, 4, 7):
            ws.merge_cells(start_row=start, start_column=col, end_row=end, end_column=col)
    # 每天结束画粗线
    for col in range(1, 9):
        cell = ws.cell(row=end, column=col)
        cell.border = Border(left=THIN, right=THIN, top=THIN, bottom=MED)
    r = end + 1

last = r - 1
dv = DataValidation(type="list", formula1='"未完成,进行中,已完成,砍掉"', allow_blank=False)
ws.add_data_validation(dv)
dv.add("H%d:H%d" % (first_data, last))

ws.conditional_formatting.add(
    "H%d:H%d" % (first_data, last),
    FormulaRule(formula=['$H%d="已完成"' % first_data],
                fill=PatternFill(start_color="DCFCE7", end_color="DCFCE7", fill_type="solid")))

ws.freeze_panes = "A4"
ws.sheet_view.showGridLines = False
ws.sheet_properties.tabColor = "2563EB"
ws.page_setup.orientation = "landscape"
ws.sheet_properties.pageSetUpPr = PageSetupProperties(fitToPage=True)
ws.page_setup.fitToWidth = 1
ws.page_setup.fitToHeight = 0

wb.save(path[0])
print("saved %s  rows=%d  items=%d  sheets=%s" % (path[0], last, total_items, wb.sheetnames))
