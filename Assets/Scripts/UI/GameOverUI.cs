using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("面板")]
    public GameObject victoryPanel;          // ui_victory_blank
    public GameObject defeatPanel;           // ui_defeat_blank

    [Header("数值")]
    public TextMeshProUGUI waveText;         // 坚守波次
    public TextMeshProUGUI killText;         // 击破敌军
    public TextMeshProUGUI healthText;       // 据点完整度

    void Start()
    {
        bool iswin = GameResultData.isVictory;

        //显示对应面板
        victoryPanel.SetActive(iswin);
        defeatPanel.SetActive(!iswin);

        
        
        waveText.text = $"{GameResultData.wavesCleared:00} / {GameResultData.wavesTotal:00}";

       
        killText.text = GameResultData.kills.ToString();

       
        float pct = GameResultData.baseHealthMax > 0? (float)GameResultData.baseHealth / GameResultData.baseHealthMax: 0f;
        healthText.text = $"{Mathf.RoundToInt(pct * 100f)}%";
        
    }

}
