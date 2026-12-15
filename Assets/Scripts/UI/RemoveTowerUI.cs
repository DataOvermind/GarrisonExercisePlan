using UnityEngine;
using UnityEngine.UI;

public class RemoveTowerUI : MonoBehaviour
{
    public static RemoveTowerUI Instance;

    [Header("挂载")]
    public BuildTower builder;// 用来取 MapGrid
    public int refundRate = 0; //
    public GameObject removeUI;
    public AudioClip   clip;
    Tower currentTower ;

    Button _button;

    void Awake()
    {
        Instance = this;
        _button = GetComponent<Button>();
        removeUI.SetActive(false);
    }

    void Start()
    {
       
    }

    void OnDestroy()
    {
        if (_button != null) _button.onClick.RemoveListener(OnRemoveButtonClicked);
    }

    /// <summary>拆除一座塔（供详情面板调用）</summary>
    public void RemoveTower(Tower tower)
    {
        if (tower == null || builder == null || builder._grid == null) return;

        AudioManager.Instance.PlaySFX(clip);
        // ① 由世界坐标反推格子，释放占用
        Vector2Int cell = builder._grid.WorldToCell(tower.transform.position);
        builder._grid.DeleteTower(cell.x, cell.y);

        // ② 返还金币
        int refund = tower.buildCost * refundRate / 100;
        if (Economy.Instance != null && refund > 0)
            Economy.Instance.EconomyAdd(refund);

        // ③ 销毁
        Destroy(tower.gameObject);
        RangeIndicator.Instance.Hide();

        Debug.Log($"[Remove] 拆除 {tower.name}，返还 {refund}，格子 {cell}");
        Hide();
    }

    void OnRemoveButtonClicked()
    {
        RemoveTower(currentTower);

        Debug.Log("[Remove] 请先点击场景中的塔");
    }

    public void Show(Tower tower)
    {       
        removeUI.SetActive(true);
        currentTower = tower;
        if (_button != null) _button.onClick.AddListener(OnRemoveButtonClicked);
    }

    public void Hide()
    {
        removeUI.SetActive(false);
    }
}