using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // 切场景

/// <summary>暂停系统：ESC 开关，冻结时间</summary>
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    public bool IsPaused{get;private set;}

    [Header("面板")]
    public GameObject pausePanel;// 整个暂停界面

    public event Action<bool> OnPauseChanged;

    void Awake()
    {
        Instance =this;
    }

    void Start()
    {
        if (pausePanel != null)                  // 面板拖了才处理
            pausePanel.SetActive(false);         //   开局隐藏
    }

      void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Toggle();//   切换暂停状态
    }

     public void Toggle()                         // 开关
    {
        if (IsPaused) Resume();                  // 正在暂停 → 恢复
        else          Pause();                   // 没暂停 → 暂停
    }

    public void Pause()// 进入暂停
    {
        IsPaused = true;// 标记状态
        Time.timeScale = 0f;// 冻结时间：deltaTime 变 0

        if (pausePanel != null)pausePanel.SetActive(true);

        OnPauseChanged?.Invoke(true);// 通知订阅者（比如 AudioManager 压低音乐）
    }

    public void Resume()                         // 恢复游戏
    {
        IsPaused = false;                        // 清除标记
        Time.timeScale = 1f;                     // 恢复正常时间流速

        if (pausePanel != null)pausePanel.SetActive(false);// 隐藏面板

        OnPauseChanged?.Invoke(false);           // 通知订阅者
    }
    
    /// <summary>返回主菜单前必须恢复时间</summary>
    public void BackToMenu(string sceneName)     // 结算/暂停界面调
    {
        Time.timeScale = 1f;                     //不恢复的话新场景一进来就是冻结的

        if (AudioManager.Instance != null)       // 音频管理器存在
            AudioManager.Instance.SaveAll();     //   保存音量设置

        SceneManager.LoadScene(sceneName);       // 切场景
    }

    void OnDestroy()
    {
        if (IsPaused) Time.timeScale = 1f;       // 场景卸载时兜底：别把时间冻住
    }

}
