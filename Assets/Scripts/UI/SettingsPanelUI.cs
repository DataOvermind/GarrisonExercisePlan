using UnityEngine;                              
using UnityEngine.UI;

/// <summary>设置面板：三条音量滑条</summary>
public class SettingsPanelUI : MonoBehaviour 
{
    [Header("面板")]
    public GameObject panel;

    [Header("滑条")]
    public Slider masterSlider;// 总音量
    public Slider bgmSlider;// 音乐
    public Slider sfxSlider;// 音效


    void Start()
    {
        if (panel != null)                       // 面板拖了
            panel.SetActive(false);              //   默认隐藏

        if (AudioManager.Instance != null)       // 音频管理器已就绪
        {
            if (masterSlider != null)            // 滑条拖了才赋值
                masterSlider.value = AudioManager.Instance.GetMaster();   // 显示上次设置

            if (bgmSlider != null)
                bgmSlider.value = AudioManager.Instance.GetBGM();         // 同上

            if (sfxSlider != null)
                sfxSlider.value = AudioManager.Instance.GetSFX();         // 同上
        }

        if (masterSlider != null)                // 绑定数值变化回调
            masterSlider.onValueChanged.AddListener(OnMasterChanged);

        if (bgmSlider != null)
            bgmSlider.onValueChanged.AddListener(OnBGMChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);

    }


    void OnMasterChanged(float v)                // 滑条拖动 写进 AudioManager
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMaster(v);
    }

    void OnBGMChanged(float v)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetBGM(v);
    }

    void OnSFXChanged(float v)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFX(v);
    }
}