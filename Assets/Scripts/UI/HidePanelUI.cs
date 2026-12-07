using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HidePanelUI : MonoBehaviour
{   
    Button HidePanel;
    public RectTransform RectTransform ;
    RectTransform myRectTransform;
    bool isHiding = false;
    void Awake()
    {
        HidePanel =GetComponent<Button>();
        myRectTransform =GetComponent<RectTransform>();
    }


    void Start()
    {
        HidePanel.onClick.AddListener(OnHidePanelClicked);
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStart += ThisWaveStart;// 订阅波次开始事件
            WaveManager.Instance.OnWaveOver += ThisWaveOver; // 订阅波次结束事件
        }
    }

    void Update()
    {
        if(isHiding)
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, -299, Time.deltaTime));
        }
        else
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, 0, Time.deltaTime));
        }

        if( RectTransform.anchoredPosition.y+300<=2)
        {
            myRectTransform.localScale=new Vector3( myRectTransform.localScale.x, -1, myRectTransform.localScale.z);
        }
        if(RectTransform.anchoredPosition.y+300>=298)
        {
            myRectTransform.localScale=new Vector3( myRectTransform.localScale.x, 1, myRectTransform.localScale.z);
        }
    }

    void OnDestroy()
    {
        if(HidePanel != null)
        {
            HidePanel.onClick.RemoveListener(OnHidePanelClicked);
        }
        if (WaveManager.Instance != null)
        {   
            WaveManager.Instance.OnWaveStart -= ThisWaveStart;
            WaveManager.Instance.OnWaveOver -= ThisWaveOver;
        }
    }

    public void OnHidePanelClicked()//点击按钮，UI移动
    {
       if(isHiding)isHiding =false;
       else isHiding =true;

    }

    public void ThisWaveStart(int a,int b)//当前波次开始，UI下移
    {
        HidePanel.onClick.RemoveListener(OnHidePanelClicked);
        isHiding = true;
    }
    public void ThisWaveOver(int a,int b)//当前波次结束，UI回原位
    {
        HidePanel.onClick.AddListener(OnHidePanelClicked);
        isHiding = false;
    }
}
