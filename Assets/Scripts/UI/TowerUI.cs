using UnityEngine;
using UnityEngine.UI;

public class TowerUI : MonoBehaviour
{
    public static TowerUI Instance;

    [Header("引用")]
    public HidePanelUI bottomPanel;      // 底部商店栏
    //public GameObject selectionRing;     // 选中光环（可选，默认隐藏）

    [Header("聚焦")]
    public float focusZoom = 5f;         // 聚焦时的相机大小；0 = 不缩放

    Tower _current;                      // 当前选中的塔

    void Awake()
    {
        Instance = this;
        //if (selectionRing != null) selectionRing.SetActive(false);
    }

    /// <summary>选中一座塔：聚焦 + 详情 + 收起底栏</summary>
    public void Select(Tower tower)
    {
        if (tower == null) { Deselect(); return; }

        _current = tower;

        
     
        CameraDrag.Instance.FocusOn(tower.transform.position, focusZoom);//相机聚焦
        TowerDataUI.Instance.Show(tower);//显示详情
        RemoveTowerUI.Instance.Show(tower);
        bottomPanel.isHiding = true;// 收起底部商店栏
       // 显示这座塔的攻击范围
        RangeIndicator.Instance.Show(tower.transform.position, tower.attackRadius);

        // // ④ 高亮
        // if (selectionRing != null)
        // {
        //     selectionRing.SetActive(true);
        //     selectionRing.transform.position = tower.transform.position;
        // }
    }

    /// <summary>取消选中</summary>
    public void Deselect()
    {
        _current = null;

        TowerDataUI.Instance.Hide();
        if(!bottomPanel.isWaving)bottomPanel.isHiding = false;
        RemoveTowerUI.Instance.Hide();
        RangeIndicator.Instance.Hide();
        // selectionRing.SetActive(false);
    }

    public Tower Current => _current;
}