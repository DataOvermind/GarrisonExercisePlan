using TMPro;
using UnityEngine;

public class WaveTimeUI : MonoBehaviour
{
    public TextMeshProUGUI label;// 拖金币文字

    void Start()
    {
        // Start 一定在所有 Awake 之后执行，此时 Instance 必然已赋值
        if (WaveTime.Instance == null)
        {
            Debug.LogError("[WaveTimeUI] 场景里没有 WaveTime 物体", this);
            return;
        }

        UpdateText(WaveTime.Instance.remainingTime);       // 主动读一次，不依赖事件
    }
    void Update()
    {
        if (WaveTime.Instance == null) return;
        UpdateText(WaveTime.Instance.remainingTime);
    }


    void UpdateText(float time)
    {   
        label.text = time.ToString("F0");//保留整数部分
    }
}