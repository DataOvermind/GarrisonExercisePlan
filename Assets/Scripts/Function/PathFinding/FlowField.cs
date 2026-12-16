///建立流畅场

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FlowField 
{
   const float UNREACHABLE =9999999999999999999f;//不可到达格子的值
   static readonly Vector2Int[] Dir8=
    {
        new Vector2Int( 1,  0), new Vector2Int(-1,  0),
        new Vector2Int( 0,  1), new Vector2Int( 0, -1),
        new Vector2Int( 1,  1), new Vector2Int( 1, -1),
        new Vector2Int(-1,  1), new Vector2Int(-1, -1),
    };//标志八个方向

    public readonly MapGrid _grid;    // 引入地图
    float [,] _dist ;//距离场，即热量图
    public Vector2Int Target{get/*读取器*/ ;private set/*写入器*/;}
    public bool IsReady { get; private set; }   // 是否已经算好了
    public Vector3 StrongHoldWorldPos => _grid.CellCenterToWorld(Target.x,Target.y); // 终点的世界坐标   敌人用它做"到达判定"
    public FlowField(MapGrid grid) { _grid = grid; }// 构造函数：只保存引用，不在这里算。因为构造时地图可能还没烘焙完

    public bool Build(Vector2Int target)//绘制热力图
    {
        IsReady = false;
        //if(_grid == null) return false;
        Target = target;//保留终点
        _dist = new float[_grid.width,_grid.height];//先开大小

        for(int x = 0;x<_grid.width;x++)//初始化图全为不可到达
        {
            for(int y =0;y<_grid.height;y++)
            {
                _dist[x,y] = UNREACHABLE;
            }
        }

        _dist[ Target.x, Target.y]=0f;//终点到终点距离为0
        var queue = new Queue<Vector2Int>();//创建队列，先进距终点近的位置，先处理
        queue.Enqueue( Target);//将终点加入队列，从终点开始扩散

        while(queue.Count>0)
        {
            var c = queue.Dequeue();//出队，返回队首
            float baseCost = _dist[c.x,c.y];
            for( int i =0;i<Dir8.Length;i++)
            { 
                Vector2Int n =c+Dir8[i];//n为邻居格
                if(!_grid.IsWalkable(n.x,n.y))continue;//判断邻居格是否能走，不能走就跳过

                if(Dir8[i].x!=0&&Dir8[i].y!=0)//斜向移动的检查
                {
                    if (!_grid.IsWalkable(c.x + Dir8[i].x, c.y)) continue;//判断横向能否走
                    if (!_grid.IsWalkable(c.x, c.y + Dir8[i].y)) continue;///判断纵向能否走
                }

                float cost = baseCost+(Dir8[i].x != 0 && Dir8[i].y != 0 ? 14f : 10f);//正走加10,斜走加14
                if(cost<_dist[n.x,n.y])//判断是否是更优值，初始所有距离被赋值为UNREACHABLE，详见37行
                {
                    _dist[n.x,n.y]=cost;//赋值邻居格距离，并将其纳入队列
                    queue.Enqueue(n);
                }
            }
        }

        IsReady =true;//热力图绘制完成
        return true;  
    }

    /// <summary>查询到终点的距离；到达不了返回 false</summary>
    public bool TryGetDistance(Vector2Int cell, out float distance)//获得格子到目标点的距离的接口，并助力IsReachable函数的实现
    {
        distance = 0f;
        if (_dist == null) return false;
        if (cell.x < 0 || cell.y < 0 || cell.x >= _grid.width || cell.y >= _grid.height) return false;

        float d = _dist[cell.x, cell.y];
        if (d >= UNREACHABLE) return false;

        distance = d;
        return true;
    }

    public bool IsReachable(Vector2Int cell) => TryGetDistance(cell, out _);//判断该格能否到达终点，为后续游戏中建造不可通行地块和出生点检测做铺垫

    ////绘制向量图
    public Vector2 GetDirection(Vector3 worldPos)
    {
        // if(!IsReady||_dist==null)return Vector2.zero;//出错就返回0向量

        // Vector2 f =_grid.WorldToFloatCell(worldPos);//转换世界坐标到格子坐标中的具体位置
        // int x0 = Mathf.FloorToInt(f.x);//转换世界坐标到格子坐标,直接使用WorldToCell函数会有类型转换问题
        // int y0 = Mathf.FloorToInt(f.y);
       

        // float tx=f.x-x0;//取得所在格子的位置比例
        // float ty=f.y-y0;

        // //取周围四个格子距离，准备双线性插值
        // var d00 =(_grid.InBounds(x0,y0))?_dist[x0, y0]:UNREACHABLE;
        // var d01 =(_grid.InBounds(x0,y0+1))?_dist[x0, y0+1]:UNREACHABLE;
        // var d10 =(_grid.InBounds(x0+1,y0))?_dist[x0+1, y0]:UNREACHABLE;
        // var d11 =(_grid.InBounds(x0+1,y0+1))?_dist[x0+1, y0+1]:UNREACHABLE;

        // float gx =Mathf.Lerp(d00-d10,d01-d11,ty);//双线性插值，在邻格距离差值中插值取得距离向量
        // float gy =Mathf.Lerp(d00-d01,d10-d11,tx);

        // Vector2 dir = new Vector2(gx,gy);//插值是往增大的方向，而移动方向应该向减小方向；

        // return dir.sqrMagnitude < 1e-6f ? Vector2.zero : dir.normalized;//将向量长度设置为1返回，如果向量特别小就返回零向量

        ////绘制向量图
        if (!IsReady || _dist == null) return Vector2.zero;      // 流场没建好，返回零向量

        Vector2 f = _grid.WorldToFloatCell(worldPos);            // 世界坐标 → 浮点格坐标
        int x = Mathf.FloorToInt(f.x);                           // 当前所在格
        int y = Mathf.FloorToInt(f.y);

        float here = D(x, y);                                    // 当前格到据点的代价

        // 取上下左右四个邻居。
        // 邻居可能是墙/界外（代价 = UNREACHABLE = 1e9），
        // 直接相减会得到 1e9 的差值，方向会被墙完全带偏。
        // 所以把过大的值压到"当前格 + 10"（约等于一步路），
        // 语义仍是"那边更远"，但推力温和。
        float cap = here + 10f;

        float left  = Mathf.Min(D(x - 1, y), cap);
        float right = Mathf.Min(D(x + 1, y), cap);
        float down  = Mathf.Min(D(x, y - 1), cap);
        float up    = Mathf.Min(D(x, y + 1), cap);

        // 中心差分：左远就往右，下远就往上
        Vector2 dir = new Vector2(left - right, down - up);

        return dir.sqrMagnitude < 1e-6f ? Vector2.zero : dir.normalized;
    }

    /// <summary>取某格的代价；越界返回不可达</summary>
        float D(int x, int y)
        {
        if (_dist == null) return UNREACHABLE;
        if (x < 0 || y < 0 || x >= _grid.width || y >= _grid.height) return UNREACHABLE;
        return _dist[x, y];
        }




}

