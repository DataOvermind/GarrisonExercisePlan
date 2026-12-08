using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartPanelUI : MonoBehaviour
{
    public Button startButton;
    public string gameSceneName = "Level01";     // 目标场景名

    void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        Time.timeScale = 1f;                     //必须恢复，防止上一个场景停在暂停
        SceneManager.LoadScene(gameSceneName);
    }
}