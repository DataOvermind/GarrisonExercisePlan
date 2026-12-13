using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameReStartButtonUI : MonoBehaviour
{
    public Button restartButton;
    public string gameSceneName = "Level01";     // 目标场景名

    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        Time.timeScale = 1f;//必须恢复，防止上一个场景停在暂停
        SceneManager.LoadScene(gameSceneName);
    }
}