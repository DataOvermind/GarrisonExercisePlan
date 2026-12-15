using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>全局音频管理：音量设置 + 播放接口</summary>
public class AudioManager : MonoBehaviour
{
   public static AudioManager Instance;

   readonly Dictionary<AudioClip,float> _lastPlayTime =new Dictionary<AudioClip, float>();


   [Header("音源")]
   public AudioSource bgmSource;
   public AudioSource sfxSource;
   [Header("淡入淡出")]
   public float bgmFadeTime=1.4f;//淡入淡出时间

   Coroutine _bgmFade; // 当前淡入淡出协程的句柄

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
        if(bgmSource !=null||_bgmFade == null)bgmSource.volume = Mathf.Clamp01(_bgm); 
        if(sfxSource !=null)sfxSource.volume = Mathf.Clamp01(_sfx);//   音效音量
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

    public void PlayBGM(AudioClip clip,float fadeTime =-1f)
    {
        if(bgmSource ==null ||clip ==null)return;
        if(bgmSource.clip==clip&&bgmSource.isPlaying)return;

        if(fadeTime<0)fadeTime = bgmFadeTime;
        if(_bgmFade != null)StopCoroutine(_bgmFade);
        _bgmFade = StartCoroutine(SwitchBGM(clip, fadeTime));

        bgmSource.clip =clip;// 换曲目
        bgmSource.loop =true;// 循环播放
        bgmSource.Play();// 开始播
    }

    public void PlaySFX(AudioClip clip ,float volume =1f,float cooldown =0f)
    {
        if(sfxSource ==null||clip ==null)return ;

        if(cooldown >0f)
        {
            if(_lastPlayTime.TryGetValue(clip,out float last)&&Time.unscaledTime-last<cooldown)return;
            _lastPlayTime[clip] =Time.unscaledTime;
            
        }
        sfxSource.PlayOneShot(clip,volume);// 叠加播放，最终音量 = volume × sfxSource.volume

        
    }

    IEnumerator SwitchBGM(AudioClip clip ,float t)
    {
        float half = t*0.5f;//淡出时间，淡入时间对半分

        //淡出
        if(bgmSource.isPlaying&&half>0f)
        {
            float from = bgmSource.volume;//当前音量
            float time = 0f;
            while(time <half)
            {
                time +=Time.unscaledDeltaTime;
                bgmSource.volume = Mathf.Lerp(from,0f,time/half);
                yield return null;
            }
        }

        //换曲
        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.volume = 0f;
        bgmSource.Play();

        //淡出
        float time2 = 0f;
        while(time2<half)
        {
            time2 += Time.unscaledDeltaTime;
            bgmSource.volume =Mathf.Lerp(0f,_bgm,time2/half);
            yield return null;
        }

        bgmSource.volume =_bgm;
        _bgmFade =null;
    }
}
