using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveProgressUI : MonoBehaviour
{

    public  Image fillImage; // 填充条的Image组件
    RectTransform RectTransform ;

    bool isWaving = false;

    void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {   
        RectTransform.anchoredPosition = new Vector2(30, 250);
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStart += WaveStart;
            WaveManager.Instance.OnWaveOver += WaveOver;
            WaveManager.Instance.OnAliveCountChanged += UpdateAliveCountProgress;
        }
    }

    void Update()
    {
        if (isWaving)
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 0, Time.deltaTime));
            // 更新剩余怪物数量的进度条           
            if(WaveManager.Instance != null)
            {
                float aliveValue = WaveManager.Instance.currentWaveValue;
                float allValue =  WaveManager.Instance.GetWaveBudget(WaveManager.Instance.currentWave);
                fillImage.fillAmount =  Mathf.Lerp(fillImage.fillAmount,1-aliveValue / allValue,Time.deltaTime);
            }
            else
            {
                Debug.LogWarning("WaveManager.Instance is null. Cannot update wave progress.");     

            }  
        }
        else
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 250, Time.deltaTime));
        }
    }
        
    void OnDestroy()
    {
        if (WaveManager.Instance != null)
        {   
            WaveManager.Instance.OnWaveStart -= WaveStart;
            WaveManager.Instance.OnWaveOver -= WaveOver;
            WaveManager.Instance.OnAliveCountChanged -= UpdateAliveCountProgress;
        }
    }


    void UpdateAliveCountProgress(int aliveCount)
    {
       
    }

    void WaveStart(int currentWave, int totalWaves)
    {
        isWaving = true;
        fillImage.fillAmount = 0;
        
    }

    void WaveOver(int currentWave, int totalWaves)
    {
        isWaving = false;
        fillImage.fillAmount = 1;
    }


}
