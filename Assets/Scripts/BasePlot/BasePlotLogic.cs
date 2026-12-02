using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 给 Tile Palette 用的「画笔」。
/// 继承 Unity 的 Tile → 才能被画进 Tilemap；
/// 多挂一个 def → 画上去的格子自带规则。
/// </summary>
[CreateAssetMenu(fileName = "BasePlotLogic", menuName = "BasePlotLogic", order = 1)]
public class BasePlotLogic : Tile //Tile本身就是 ScriptableObject 的子类
{
    public BasePlot basePlot;  // 指向规则资产；烘焙时读的就是这个字段
}