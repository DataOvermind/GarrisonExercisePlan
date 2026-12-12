using UnityEngine;
using UnityEngine.UI;

public class TowerSelectButtonUI : MonoBehaviour
{
    public BuildTower builder;       // 拖场景里的 BuildTower
    public GameObject towerPrefab;   // 这个按钮对应哪种塔

    [Header("高亮（可选）")]
    public Image highlight;          // 选中时变色的 Image
    public Color normalColor = new Color(1, 1, 1, 0.4f);
    public Color selectedColor = Color.white;

    void Start()
    {
        var btn = GetComponent<Button>();
        if (btn != null) btn.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        if (builder == null || towerPrefab == null) return;
        if(!BuildTower.Instance._stock.ContainsKey(towerPrefab)||BuildTower.Instance._stock[towerPrefab]==0)return;
        if (BuildTower.Instance._selectedPrefab ==towerPrefab)
        {
            builder.SelectTower(null);
            RangeIndicator.Instance.Hide();
            return;
        }
        builder.SelectTower(towerPrefab);// ← 把"图纸"交给施工队
    }
}