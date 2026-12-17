using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FlyUI : MonoBehaviour
{   
    RectTransform rectTransform ;
    public TextMeshProUGUI text;
    bool isWaveStart =false;
    bool isCenter =false;
    bool isOver =false;

    void Awake()
    {   
        
        rectTransform = GetComponent<RectTransform>();
        
    }

    void Start()
    {
        rectTransform.anchoredPosition = new Vector2(2000, 0);
        WaveManager.Instance.OnWaveStart +=HandleWaveStart;
    }


    void HandleWaveStart(int currentWave,int totalWave)
    {   
        text.text =$"第{currentWave}波";
        rectTransform.anchoredPosition = new Vector2(2000, 0);
        isWaveStart =true;
        StartCoroutine(WaveStart());
    }

    IEnumerator WaveStart()
    {   
        while(!isCenter)
        {
            if(isWaveStart)
            {
                rectTransform.anchoredPosition = new Vector2( Mathf.Lerp(rectTransform.anchoredPosition.x, 0, Time.deltaTime),rectTransform.anchoredPosition.y);
                if(rectTransform.anchoredPosition.x<10) 
                {
                    rectTransform.anchoredPosition = new Vector2(0,rectTransform.anchoredPosition.y);//接近自动吸附
                    isCenter =true;
                }
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        while(!isOver)
        {
            if(isWaveStart)
            {
                rectTransform.anchoredPosition = new Vector2( Mathf.Lerp(rectTransform.anchoredPosition.x, -2000, Time.deltaTime),rectTransform.anchoredPosition.y);
                if(rectTransform.anchoredPosition.x<-1990) 
                {
                    
                    isOver =true;
                }
            }
            yield return null;
        }
        isWaveStart =false;
        isCenter =false;
        isOver =false;
    }
}
