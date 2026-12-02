
///管理脚本，用于管理流场的生命周期

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowFieldManager : MonoBehaviour
{   
     public static FlowFieldManager Instance;
    [Header("地图网格引用")]
    public MapGrid grid;

    public FlowField Field{get;private set;}

    bool NeedBuild =true;//是否需要重建流图，初始为真，先建立一次

     void Awake()
    {
        Instance = this;  
        if (grid == null) grid = GetComponent<MapGrid>();

        Field = new FlowField(grid);//建立流图对象
       
    }
    
     void OnEnable()
    {
        if (grid) grid.PlotChange += OnPlotChanged;
        // 订阅"地块变化"事件
        // 物体被禁用再启用时，OnEnable 会重新执行，保证订阅不会丢
    }

    void LateUpdate()
    {
        if (!NeedBuild) return;
        
        NeedBuild = false;

        if (!grid.HasStrongHold)
        {
            Debug.LogError("[FlowField] 地图上没有据点，请在 Tile Palette 里刷一个 isTarget 的地块", this);
            return;
        }

        if (!Field.Build(grid.StrongHoldCell))
            Debug.LogWarning($"[FlowField] 据点 {grid.StrongHoldCell} 不可走，流场建立失败", this);
    }

    void OnDisable()
    {
        if (grid) grid.PlotChange -= OnPlotChanged;
        // 成对解绑
    }

     void OnPlotChanged(int x, int y)//地块改变需要重建流图
    {
        NeedBuild = true;
    }
}
