using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using TMPro;

public class StartGameUI : MonoBehaviour,IPointerEnterHandler
{
    public Button startButton;
    public AudioClip EnterSFX;
    public AudioClip ClickSFX;
    public string gameSceneName = "Level01";     // 目标场景名
    

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        AudioManager.Instance.PlaySFX(ClickSFX);
        Time.timeScale = 1f;//必须恢复，防止上一个场景停在暂停
        SceneLoadFadeUI.Instance.TickSceneChange(gameSceneName);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySFX(EnterSFX);
    }

}