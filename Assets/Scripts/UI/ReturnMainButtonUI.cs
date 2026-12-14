using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ReturnMainButtoneUI : MonoBehaviour,IPointerEnterHandler
{   
    public AudioClip EnterSFX;
    public AudioClip ClickSFX;
    public Button returnButton;
    public string gameSceneName = "MainMenu";     // 目标场景名

    void Start()
    {
        if (returnButton != null)
            returnButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {   
        AudioManager.Instance.PlaySFX(ClickSFX);
        Time.timeScale = 1f;//必须恢复，防止上一个场景停在暂停
        SceneManager.LoadScene(gameSceneName);
    }

         public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySFX(EnterSFX);
    }
}