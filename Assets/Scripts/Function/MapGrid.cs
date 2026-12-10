using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>单格的运行时数据。struct：连续内存、零 GC、可整块复制。</summary>
public struct PlotData
{
    public BasePlot baseplot;
    public int towerId;
}


public class MapGrid : MonoBehaviour
{
     public BasePlot defaultPlot; 

    [Header("尺寸(必须与刷图区域一致)")]
    public int height=100;//纵
    public int width =100;//行

    [Header("绘制层")]
    public Tilemap tilemap;

    public PlotData[,] _cells;//用于存储所有格子数据

    /// <summary>格子内容变化时触发，参数是 (x, y)。寻路/UI/存档订阅它，而不是互相直接引用。</summary>
    public event Action<int,int> PlotChange;//只能 += 订阅、-= 取消，不能从外部直接调用它

    void Awake()
    {
        BakeFromTilemap();//烘焙tilemap
    }

/// <summary>把 Tilemap 里画好的内容抄进 _cells。开局调一次，运行时不要再调。</summary>
    void BakeFromTilemap()//烘焙tilemap函数到数组_cells
    {
        SpawnCells.Clear();
        _cells = new PlotData[width,height];//开辟_cells数组大小
        // ↑ 按宽高开辟数组。此时每格是结构体默认值：def = null、towerId = 0（不是 -1！）
        HasStrongHold = false; 


        for(int x=0;x<width;x++)
        {
            for(int y=0;y<height;y++)
            {
                var cell =new Vector3Int(x,y,0);//记录哪一格
                var painted = tilemap.GetTile(cell);//读取cell格上的plot
                var logic = painted as BasePlotLogic;//用as显示转换类型

               var def = (logic != null && logic.basePlot != null) ? logic.basePlot : defaultPlot;
                // ↑ 三重兜底：① 没画东西 → logic 是 null ② 画了但没配 def → logic.def 是 null
                //   两种情况都回退到 defaultDef，保证这格一定有类型，后面永远不会空引用

                _cells[x, y] = new PlotData { baseplot = def , towerId = -1 };//写入数组，towerId=-1意味这该地块上没有塔
                _cells[x, y] = new PlotData { baseplot = def, towerId = -1 };

                // 识别据点
                if (def != null && def.isTarget)
                {
                    if (HasStrongHold)
                        Debug.LogWarning($"[MapGrid] 发现第二个据点 ({x},{y})，只采用第一个", this);
                    else
                    {
                        StrongHoldCell = new Vector2Int(x, y);// 记下坐标
                        HasStrongHold  = true;
                    }
                }
                if (def != null && def.isEnemySpawnPoint)SpawnCells.Add(new Vector2Int(x, y));      // 收集刷怪点
            }
        }
    }






    // ===================================================================
    //  查询：全部只读 _cells，不改任何东西
    // ===================================================================

    /// <summary>坐标是否在地图内。所有查询的第一步。</summary>
    public bool InBounds(int x, int y)
        => x >= 0 && y >= 0 && x < width && y < height;
        // ↑ "=>" 是表达式体成员，等价于 { return ...; }
   

    /// <summary>取某一格的地块类型；越界返回 null。</summary>
    public BasePlot GetBasePlot(int x, int y)
        => InBounds(x, y) ? _cells[x, y].baseplot : null;
        //   返回地块类型。让调用方自己判断 null，比让游戏崩溃好

    /// <summary>敌人能否经过——寻路只认这个方法。</summary>
    public bool IsWalkable(int x, int y)
    {
        if (!InBounds(x, y)) return false;      // 界外一律不可走
        var d = _cells[x, y].baseplot;           // 取出地块类型
        return d != null && d.walkAble;         // && 短路：d 为 null 时不会去读 d.walkable，避免空引用
    }

    /// <summary>能否放塔——建造只认这个方法。</summary>
    public bool IsBuildable(int x, int y)
    {
        if (!InBounds(x, y)) return false;
        var d = _cells[x, y].baseplot;                  // 取出地块类型
        if (d == null || !d.buildAble) return false;   // 类型不允许建
        if (_cells[x, y].towerId >= 0) return false;   // 已经被占：>= 0 说明有编号，-1 才是空
        return true;
    }

    /// <summary>是否是终点格。</summary>
    public bool IsEnd(int x, int y)
        => InBounds(x, y) && _cells[x, y].baseplot != null && _cells[x, y].baseplot.isEnd;
        // ↑ 三个 && 依次短路，任何一步不满足就返回 false，绝不会空引用

    /// <summary>查这一格上塔的编号；-1 表示没有。</summary>
    public int GetTowerId(int x, int y)
        => InBounds(x, y) ? _cells[x, y].towerId : -1;
        // ↑ 越界也返回 -1（当成"没有塔"），语义统一

    /// <summary>据点（终点）所在的格子坐标。</summary>
    public Vector2Int StrongHoldCell { get; private set; }

    /// <summary>地图上是否找到了据点</summary>
    public bool HasStrongHold { get; private set; }

    /// <summary>地图上所有刷怪点</summary>
    public List<Vector2Int> SpawnCells { get; private set; } = new List<Vector2Int>();

    // // ===================================================================
    // //  修改：改数据 + 发事件
    // // ===================================================================

    /// <summary>改某一格的地块类型。返回 false 表示没改成。</summary>
    public bool TrySetBasePlot(int x, int y, BasePlot baseplot)
    {
        if (!InBounds(x, y) || baseplot == null) return false;   // 参数校验
        if (_cells[x, y].towerId >= 0) return false;        // 有塔先拆塔，不允许直接覆盖

        _cells[x, y].baseplot = baseplot;

        //PlotChange?.Invoke(x, y);//唤醒地块改变事件
        return true;
    }

    /// <summary>占位放塔。</summary>
    public bool TryOccupy(int x, int y, int towerId)
    {
        if (!IsBuildable(x, y)) return false;   // 判断是否可以建造
        if (towerId < 0) return false;          // 编号必须合法，-1 是保留给"空"的
        _cells[x, y].towerId = towerId;         // 放塔
        //PlotChange?.Invoke(x, y);               //唤醒地块改变事件
        return true;
    }

    /// <summary>拆塔，把格子还回去。</summary>
    public void DeleteTower(int x, int y)
    {
        if (!InBounds(x, y)) return;              //判断是否在边界内
        if (_cells[x, y].towerId<0)return;       //有塔才能拆塔
        _cells[x, y].towerId = -1;              // 只清占用，地块类型保持不变（拆塔不会把地面变回空地）
        //PlotChange?.Invoke(x, y);                //唤醒地块改变事件
    }

    // ===================================================================
    //  坐标换算
    // ===================================================================

    /// <summary>格子中心的世界坐标——塔、敌人、特效都往这里放。</summary>
    public Vector3 CellCenterToWorld(int x, int y)
    {
        if (tilemap != null)
            return tilemap.GetCellCenterWorld(new Vector3Int(x, y, 0));
            // ↑ 优先用 Tilemap 自己的算法。这样即使 Grid 被移动、缩放、旋转过，坐标依然对得上

        return transform.position + new Vector3(x + 0.5f, y + 0.5f, 0f);
        // ↑ 没 Tilemap 时的降级算法：假设 1 格 = 1 单位，格子 (x,y) 的中心就在 x+0.5, y+0.5
    }

    /// <summary>世界坐标 → 格子坐标。鼠标点选必用。</summary>
    public Vector2Int WorldToCell(Vector3 world)
    {
        if (tilemap != null)
        {
            var c = tilemap.WorldToCell(world);   // 返回 Vector3Int
            return new Vector2Int(c.x, c.y);      // 2D 不需要 z，转成 Vector2Int 更明确
        }

        var local = world - transform.position;   // 以本物体的位置为原点
        return new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.y));
        //  FloorToInt（向下取整
    }

        /// <summary>
    /// 世界坐标 → 浮点格坐标。
    /// 用于在寻路模块向量场绘制中格子之间插值
    /// 约定：格心 = 整数 + 0.5，所以第 (2,3) 格的范围是 x∈[2,3)、y∈[3,4)，格心是 (2.5, 3.5)。
    /// </summary>
    public Vector2 WorldToFloatCell(Vector3 world)
    {
        if (tilemap == null) return new Vector2(world.x, world.y);
        // 没绑 Tilemap 时降级：直接把世界坐标当格坐标用。
        Vector3Int c = tilemap.WorldToCell(world);
        // 先拿到"这是第几格"的整数坐标

        Vector3 center = tilemap.GetCellCenterWorld(c);
        // 再拿到这一格中心的世界坐标，用来算偏移

        Vector3 offset = world - center;
        // 目标点相对格心的偏移量，单位是"世界单位"

        float size = tilemap.cellSize.x;//每格宽度
    
        return new Vector2(c.x + 0.5f + offset.x / size,
                        c.y + 0.5f + offset.y / size);
        // c.x + 0.5 = 格心的浮点坐标；加偏移 = 目标点在这一格里的精确位置。
    }
}







