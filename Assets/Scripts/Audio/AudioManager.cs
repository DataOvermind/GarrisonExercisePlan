using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>全局音频管理：音量设置 + 播放接口</summary>
public class AudioManager : MonoBehaviour
{
   public static AudioManager Instance;

   [Header("混音器")]
   public AudioMixer mixer;

   [Header("音源")]
   public AudioSource bgmSource;
   public AudioSource sfxSource;

   float _master = 0.8f; // 总音量 0~1
    float _bgm = 0.7f;// 音乐音量 0~1
    float _sfx = 0.9f;// 音效音量 0~1


    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);      // 跨场景常驻

         _master = PlayerPrefs.GetFloat("vol_master", 0.8f);   // 读上次保存的总音量，没有则用 0.8
        _bgm    = PlayerPrefs.GetFloat("vol_bgm",    0.7f);   // 读音乐音量
        _sfx    = PlayerPrefs.GetFloat("vol_sfx",    0.9f);   // 读音效音量

         Apply();// 把读到的值应用到音源
    }

    

    
    void Apply()
    {
        AudioListener.volume =Mathf.Clamp01(_master);
        bgmSource.volume = Mathf.Clamp01(_bgm); 
        sfxSource.volume = Mathf.Clamp01(_sfx);//   音效音量
    }

    public float GetMaster() => _master;  // 给设置面板读初始值用
    public float GetBGM()    => _bgm;
    public float GetSFX()    => _sfx; 

    public void SetMaster(float v)                   // 滑条拖动时调用
    {
        _master = v;                                 // 记到内存
        Apply();                                     // 立即生效
        PlayerPrefs.SetFloat("vol_master", v);       // 记到本地（下次启动读回来）
    }

    public void SetBGM(float v)                      // 音乐滑条
    {
        _bgm = v;                                    // 记住
        Apply();                                     // 生效
        PlayerPrefs.SetFloat("vol_bgm", v);          // 存盘
    }

    public void SetSFX(float v)                      // 音效滑条
    {
        _sfx = v;                                    // 记住
        Apply();                                     // 生效
        PlayerPrefs.SetFloat("vol_sfx", v);          // 存盘
    }

    public void SaveAll()
    {
        PlayerPrefs.SetFloat("vol_master",_master);
        PlayerPrefs.SetFloat("vol_bgm",    _bgm);
        PlayerPrefs.SetFloat("vol_sfx",    _sfx);
        PlayerPrefs.Save(); //落盘
    }

    public void PlayBGM(AudioClip clip)
    {
        if(bgmSource ==null ||clip ==null)return;
        if(bgmSource.clip==clip&&bgmSource.isPlaying)return;

        bgmSource.clip =clip;// 换曲目
        bgmSource.loop =true;// 循环播放
        bgmSource.Play();// 开始播
    }

    public void PlaySFX(AudioClip clip ,float volume =1f)
    {
        if(sfxSource ==null||clip ==null)return ;

        sfxSource.PlayOneShot(clip,volume);// 叠加播放，最终音量 = volume × sfxSource.volume
        
    }
}
