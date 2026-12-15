using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BuildTower : MonoBehaviour
{   
    public static BuildTower Instance;

    [Header("挂载")]
    public MapGrid _grid;
    public Camera _cam;
    public AudioClip PlaceSFX;
    
    public GameObject _selectedPrefab;     // 当前选中的塔 Prefab
    public Tower tower;
    int _nextId = 1;
    public Dictionary<GameObject, int> _stock = new Dictionary<GameObject, int>();

    bool isFocusing =false;

    void Awake()
    {
        Instance =this;
    }

   
    
     void Update()
    {
        //if (_selectedPrefab == null || tower == null) return;                  // 没选塔
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;  // 点在 UI 上

        if (Input.GetMouseButtonDown(0))
        {
            var Mousecell = MouseToCell();
            if (_grid._cells[Mousecell.x,Mousecell.y].towerId >= 0&&_grid._cells[Mousecell.x,Mousecell.y].baseplot.buildAble)
            {
                Vector3 sp = Input.mousePosition;
                sp.z = -_cam.transform.position.z;
                Vector2 world = _cam.ScreenToWorldPoint(sp);

                Collider2D hit = Physics2D.OverlapPoint(world);      // 查鼠标位置上的碰撞体
                Tower tower = (hit != null) ? hit.GetComponent<Tower>() : null;

                if (hit != null)
                {
                    TowerUI.Instance?.Select(tower); 
                    isFocusing = true;
                    _selectedPrefab = null;
                } 
                return;
            }

            if(isFocusing&&_grid._cells[Mousecell.x,Mousecell.y].towerId < 0)
            {
                TowerUI.Instance.Deselect();
                isFocusing =false;
                return ;
            }
            
            if (_selectedPrefab != null ) TryBuild(Mousecell);
            

        }

        
    }

     /// <summary>UI 按钮调这个：选中要建哪种塔</summary>
    public void SelectTower(GameObject prefab)
    {
        _selectedPrefab = prefab;
        tower = prefab != null ? prefab.GetComponent<Tower>() : null;

        if (prefab != null && tower == null)
            Debug.LogWarning($"[Build] {prefab.name} 上没有 Tower 组件", this);

        Tip(prefab == null ? "取消选择" : $"选中 {prefab.name}");
    }

    bool TryBuild(Vector2Int cell)
    {
        if (!_grid.InBounds(cell.x, cell.y))    { Tip("超出地图"); return false; }
        if (!_grid.IsBuildable(cell.x, cell.y)) { Tip("这里不能建造"); return false; }

        int cost = tower.buildCost;
        if (Economy.Instance.currentCoins < cost)       { Tip($"金币不足（需要 {cost}）"); return false; }
        if (StockOf(_selectedPrefab)<= 0) { Tip($" {tower.name} 已用完"); return false; }

        int id = _nextId++;
        if (!_grid.TryOccupy(cell.x, cell.y, id)) { Tip("格子被占用"); return false; }

        Economy.Instance.EconomyDecrease(cost);
        _stock[_selectedPrefab]--; // 减少存量
        AudioManager.Instance.PlaySFX(PlaceSFX);

        Vector3 pos = _grid.CellCenterToWorld(cell.x, cell.y);
        pos.z = 0f;
        Instantiate(_selectedPrefab, pos, Quaternion.identity);

        Tip($"建成，花费 {cost}，剩余 {Economy.Instance.currentCoins}");
        if(!Input.GetKey(KeyCode.LeftShift))_selectedPrefab =null;
        if(_selectedPrefab !=null&&_stock[_selectedPrefab]==0)_selectedPrefab =null;
        RangeIndicator.Instance.Hide();
        return true;
    }

    public Vector2Int  MouseToCell() 
    { 
        Vector3 screenPos =Input.mousePosition;//取得鼠标位置
        screenPos.z =-_cam.transform.position.z;//平衡z轴
        Vector3 worldPos = _cam.ScreenToWorldPoint(screenPos);//将鼠标位置转换为世界坐标
        return _grid.WorldToCell(worldPos);//将世界坐标转换为格子坐标并返回
    }

    public void AddStock(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;// 参数非法 → 什么都不做
        if (!_stock.ContainsKey(prefab))// 第一次接触这种塔
        {
            _stock[prefab] = 0;//库存从 0 开始
        }
        _stock[prefab] += count;// 库存增加
    }

    public int StockOf(GameObject prefab)// 返回这种塔当前有几座可建
    {
        if (prefab == null) return 0;
        if (!_stock.TryGetValue(prefab, out int n)) return 0;
        return n;// 返回库存
    } 

    private void Tip(string msg)
    {
        Debug.Log(msg);
    }
} 
