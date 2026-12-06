using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveProgressUI : MonoBehaviour
{   
    public static WaveProgressUI instance;

    public  Image fillImage; // 填充条的Image组件
    RectTransform RectTransform ;

    bool isWaving = false;
    public float allValue;
    public float aliveValue;

    void Awake()
    {
        instance = this;
        RectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {   
        fillImage.fillAmount = 1; // 初始填充量为满
        RectTransform.anchoredPosition = new Vector2(30, 250);
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStart += ThisWaveStart;// 订阅波次开始事件
            WaveManager.Instance.OnWaveOver += ThisWaveOver; // 订阅波次结束事件
        }
    }

    void Update()
    {
        if (isWaving)
        {   
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 0, Time.deltaTime));
            //进度条下移，出现在屏幕中      
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, 0, Time.deltaTime*5); //满进度条慢慢减少到0，表示波次进行中
            if(WaveManager.Instance != null)
            {
                aliveValue = WaveManager.Instance.currentWaveValue;
                
                fillImage.fillAmount =1-aliveValue / allValue;
                //fillImage.fillAmount =  Mathf.Lerp(fillImage.fillAmount,1-aliveValue / allValue,Time.deltaTime);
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
            WaveManager.Instance.OnWaveStart -= ThisWaveStart;
            WaveManager.Instance.OnWaveOver -= ThisWaveOver;
        }
    }

    public void ThisWaveStart( int currentWave, int totalWaves)
    {
        isWaving = true;
        allValue =  WaveManager.Instance.GetWaveBudget(WaveManager.Instance.currentWave);
    }

    public void ThisWaveOver(int currentWave, int totalWaves)//当前波次结束，UI回原位
    {
        isWaving = false;
        fillImage.fillAmount = 1;
    }
    

}
