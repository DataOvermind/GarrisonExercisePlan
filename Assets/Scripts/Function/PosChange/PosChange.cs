

///MapGrid中也有坐标转换函数

using UnityEngine;
using UnityEngine.Tilemaps;

public class PosChange : MonoBehaviour
{   
    public Vector2 gridOrigin = Vector2.zero;
    public Vector2 cellSize = Vector2.one;
    public Tilemap tilemapPos;
    public Vector3 worldPos;
    public Vector3 screenPos;
    public Vector3Int cellPos;//格子位置
    public Camera cam;//缓存mainCream，避免多次调用，减少开销
    void Awake()
    {
        cam =Camera.main;
        screenPos = Input.mousePosition;
        worldPos  = cam.ScreenToWorldPoint(screenPos);
    }

    void Start()
    {
        
    }

     void Update()
    {   
        
        if (cam == null) cam = Camera.main;
        if (tilemapPos == null) return;      // ← 没绑就什么都不做

        screenPos =Input.mousePosition;//接受鼠标坐标
        screenPos.z = -cam.transform.position.z;//保留z坐标，防报错
        worldPos =cam.ScreenToWorldPoint(screenPos);//世界坐标转换
        if(tilemapPos ==null) Debug.Log("坐标转换中Tilemap未绑定");
        cellPos = tilemapPos.WorldToCell(worldPos);//格子坐标转换

        if (Input.GetMouseButtonDown(0)) Debug.Log($"世界 {worldPos} → 格子 {cellPos}");
    }

    // ===== 世界 ↔ 格子（双实现）=====
    public Vector3Int WorldToCell(Vector3 world)
    {
        if (tilemapPos != null)
            return tilemapPos.WorldToCell(world);

        // 手写网格：FloorToInt 处理负坐标才对
        int cx = Mathf.FloorToInt((world.x - gridOrigin.x) / cellSize.x);
        int cy = Mathf.FloorToInt((world.y - gridOrigin.y) / cellSize.y);
        return new Vector3Int(cx, cy, 0);
    }

    public Vector3 CellToWorldCenter(Vector3Int cell)
    {
        if (tilemapPos != null)
            return tilemapPos.GetCellCenterWorld(cell);

        return new Vector3(
           gridOrigin.x + (cell.x + 0.5f) * cellSize.x,
           gridOrigin.y + (cell.y + 0.5f) * cellSize.y,
            0f);
    }

}

