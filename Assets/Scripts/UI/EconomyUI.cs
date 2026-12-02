using TMPro;
using UnityEngine;

public class EconomyUI : MonoBehaviour
{
    public TextMeshProUGUI label;// 拖金币文字

    void Start()
    {
        // Start 一定在所有 Awake 之后执行，此时 Instance 必然已赋值
        if (Economy.Instance == null)
        {
            Debug.LogError("[EconomyUI] 场景里没有 Economy 物体", this);
            return;
        }

        Economy.Instance.OnCoinsChanged += UpdateText;   // 订阅变化
        UpdateText(Economy.Instance.currentCoins);       // 主动读一次，不依赖事件
    }

    void OnDestroy()
    {
        if (Economy.Instance != null)
            Economy.Instance.OnCoinsChanged -= UpdateText;
    }

    void UpdateText(int coins)
    {   
        label.text = coins.ToString();
    }
}