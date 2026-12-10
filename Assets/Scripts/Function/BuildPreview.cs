using UnityEngine;

/// <summary>建造预览：跟随鼠标的半透明塔图标 + 攻击范围</summary>
public class BuildPreview : MonoBehaviour
{
    public static BuildPreview Instance;

    [Header("引用")]
    public MapGrid grid;

    [Header("幽灵图标")]
    public SpriteRenderer ghost;                                   // 一个空的 SpriteRenderer
    public Color okColor  = new Color(0.6f, 1f, 0.6f, 0.6f);       // 可建造：绿色半透明
    public Color badColor = new Color(1f, 0.5f, 0.5f, 0.6f);       // 不可建造：红色半透明

    void Awake()
    {
        Instance = this;
        if (ghost != null) ghost.enabled = false;
    }

    void LateUpdate()
    {
       

        // ---- 没选塔：只关掉幽灵，不动范围（范围可能被 TowerUI 用着）----
        if (BuildTower.Instance._selectedPrefab== null)
        {
            if (ghost != null) ghost.enabled = false;
            return;
        }

        // ---- 选了塔：鼠标所在格 ----
        Vector2Int cell = BuildTower.Instance.MouseToCell();

        bool inMap     = grid.InBounds(cell.x, cell.y);
        bool buildable = inMap && grid.IsBuildable(cell.x, cell.y);

        Vector3 world = grid.CellCenterToWorld(cell.x, cell.y);
        world.z = 0f;

        // ---- 幽灵图标 ----
        if (ghost != null)
        {
            ghost.enabled = true;
            ghost.transform.position = world;
            ghost.sprite = BuildTower.Instance._selectedPrefab.GetComponentInChildren<SpriteRenderer>().sprite;                 // 用选中塔的贴图
            ghost.color  = buildable ? okColor : badColor;
        }

        // ---- 攻击范围 ----
        if (RangeIndicator.Instance != null)
            RangeIndicator.Instance.Show(world, BuildTower.Instance.tower.attackRadius, !buildable);
    }
}   