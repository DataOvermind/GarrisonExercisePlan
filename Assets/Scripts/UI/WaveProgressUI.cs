using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveProgressUI : MonoBehaviour
{
    [SerializeField] private Slider waveProgressSlider;
    [SerializeField] private Text remainingTimeText;

    public  Image fillImage; // 填充条的Image组件

    void Start()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveChanged += UpdateWaveProgress;
            WaveManager.Instance.OnAliveCountChanged += UpdateAliveCountProgress;
        }
    }

    void OnDestroy()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveChanged -= UpdateWaveProgress;
            WaveManager.Instance.OnAliveCountChanged -= UpdateAliveCountProgress;
        }
    }

    void UpdateWaveProgress(int currentWave, int totalWaves)
    {
       
    }

    void UpdateAliveCountProgress(int aliveCount)
    {
       
    }
}
