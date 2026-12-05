using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextWaveButtonUI : MonoBehaviour
{   
    public static NextWaveButtonUI instance;
    Button nextWaveButton;
    RectTransform RectTransform ;
    bool isWaving = false;
    void Awake()
    {
        instance = this;
        RectTransform = GetComponent<RectTransform>();
        nextWaveButton = GetComponent<Button>();
        RectTransform.anchoredPosition = new Vector2(0, 520);
    }


    void Start()
    {
          if(!isWaving)
        {
            nextWaveButton.onClick.AddListener(OnNextWaveButtonClicked);
        }
    }

    void Update()
    {
        if(isWaving)
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 800.0f, Time.deltaTime));
        }
        else
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 520.0f, Time.deltaTime));
        }
    }

    void OnDestroy()
    {
        if(nextWaveButton != null)
        {
            nextWaveButton.onClick.RemoveListener(OnNextWaveButtonClicked);
        }
    }

    public void OnNextWaveButtonClicked()//开始下一波敌人，UI上移
    {
        isWaving = true;
        WaveManager.Instance.StartNextWave();
       
    }

    public void ThisWaveOver()//当前波次结束，UI回原位
    {
        isWaving = false;
    }
}
