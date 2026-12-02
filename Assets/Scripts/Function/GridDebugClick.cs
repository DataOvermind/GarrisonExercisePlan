using UnityEngine;


/// <summary>
/// 调试用：点一下格子，把这块地的逻辑属性打到 Console。
/// 只用来验证"刷图 → 烘焙 → 查询"这条链有没有通，正式玩法里不需要它。
/// </summary>
public class GridDebugClick : MonoBehaviour
{
    [Header("挂载")]
    public MapGrid grid;
    public Camera cam;


    public Vector2Int C;

    void Update()
    {
        if(!Input.GetMouseButtonDown(0)) return;

        C =MouseToCell();
        Print(C);
    }

    public Vector2Int  MouseToCell()
    {
        Vector3 screenPos =Input.mousePosition;//取得鼠标位置
        screenPos.z =-cam.transform.position.z;//平衡z轴
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);//将鼠标位置转换为世界坐标
        return grid.WorldToCell(worldPos);//将世界坐标转换为格子坐标并返回
    }

    void Print(Vector2Int c)
    {
        if (!grid.InBounds(c.x, c.y))
        {
            Debug.LogWarning($"[{c.x},{c.y}] 越界！地图是 {grid.width}×{grid.height}", this);
            return;
        }

        BasePlot plot  = grid.GetBasePlot(c.x, c.y);
        bool walkable  = grid.IsWalkable(c.x, c.y);
        bool buildable = grid.IsBuildable(c.x, c.y);

        Debug.Log($"[{c.x},{c.y}] 地块={plot?.id ?? "null"}  " +
                  $"可走={walkable}  可建={buildable}", this);
    }


}
