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
    public string gameSceneName = "Level05";     // 目标场景名
    public int num = 5;
    

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        AudioManager.Instance.PlaySFX(ClickSFX);
        Time.timeScale = 1f;//必须恢复，防止上一个场景停在暂停

        int temp =  (int)(Random.value * num);

        switch(temp)
        {
            case 0:SceneLoadFadeUI.Instance.TickSceneChange("Level01");break;
            case 1:SceneLoadFadeUI.Instance.TickSceneChange("Level02");break;
            case 2:SceneLoadFadeUI.Instance.TickSceneChange("Level03");break;
            case 3:SceneLoadFadeUI.Instance.TickSceneChange("Level04");break;
            case 4:SceneLoadFadeUI.Instance.TickSceneChange("Level05");break;
            default :SceneLoadFadeUI.Instance.TickSceneChange(gameSceneName);break;
        }
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySFX(EnterSFX);
    }

}