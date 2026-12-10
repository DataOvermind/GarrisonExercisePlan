using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerDataUI : MonoBehaviour
{
    public static TowerDataUI Instance;

    [Header("面板")]
    public GameObject panel;                  // 整个详情面板
    public Image image;
    public TextMeshProUGUI nameText;          // 塔名
    public TextMeshProUGUI damageText;        // 攻击力
    public TextMeshProUGUI rateText;          // 攻速
    public TextMeshProUGUI effectText;         // 效果
    public TextMeshProUGUI costText;          // 造价
    public Button removeButton;               // 拆除按钮

    Tower _current;                           // 当前选中的塔

    void Awake() => Instance = this;

    void Start()
    {
        Hide();                               // 默认隐藏
        if (removeButton != null)
            removeButton.onClick.AddListener(OnRemoveClicked);
    }

    /// <summary>显示某座塔的数据</summary>
    public void Show(Tower tower)
    {
        if (tower == null) { Hide(); return; }

        _current = tower;
        if (panel != null) panel.SetActive(true);

        image.sprite= _current.TowerPrefab.GetComponentInChildren<SpriteRenderer>().sprite;

       // if (nameText != null)   nameText.text   = tower.name;
        if (costText != null)   costText.text   = tower.buildCost.ToString();
        if (rateText != null)   rateText.text   = $"攻速 {tower.fireGap:F2}s";

        // 攻击力在子弹上
        Bullet bullet = (tower.BulletPrefab != null)
                      ? tower.BulletPrefab.GetComponent<Bullet>() : null;
        if (damageText != null)
            damageText.text = (bullet != null) ? $"伤害 {bullet.baseDamage:F1}" : "伤害 -";
        if (effectText != null)
            effectText.text = (bullet != null) ? $"效果 {bullet.attackEffect:F1}" : "效果 -";
    }

    public void Hide()
    {
        _current = null;
        if (panel != null) panel.SetActive(false);
    }

    void OnRemoveClicked()
    {
        if (_current == null) return;
        if (RemoveTowerUI.Instance != null)
            RemoveTowerUI.Instance.RemoveTower(_current);   // 交给专门的拆除逻辑
        Hide();
    }
}