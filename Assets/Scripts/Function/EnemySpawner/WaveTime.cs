
using UnityEngine;

public class WaveTime : MonoBehaviour
{
    public static WaveTime Instance;//单例模式
    public float waveDuration = 180f;//波持续时间
    public float elapsedTime { get; private set; }//经过时间
    public float remainingTime;//剩余时间
    public bool isWaving { get; private set; }//是否在波次中

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        elapsedTime = 0f;
        remainingTime = waveDuration;
        isWaving = false;
        //订阅事件
        WaveManager.Instance.OnWaveStart += OnWaveStart;
        WaveManager.Instance.OnWaveOver += OnWaveOver;
    }

    void Update()
    {   
        if(!isWaving) return;

        elapsedTime += Time.deltaTime;
        remainingTime = waveDuration - elapsedTime;
        if(remainingTime <= 0)
        {
            remainingTime = 0;
            WaveManager.Instance.OnWaveTimeFinished();
        }
    }

    void OnDestroy()
    {
        //取消订阅事件
        WaveManager.Instance.OnWaveStart -= OnWaveStart;
        WaveManager.Instance.OnWaveOver -= OnWaveOver;
    }

    public void OnWaveStart(int currentWave, int totalWaves)
    {
        elapsedTime = 0f;
        remainingTime = waveDuration;
        isWaving = true;
    }

    public void OnWaveOver(int currentWave, int totalWaves)
    {
        elapsedTime = 0f;
        remainingTime = waveDuration;
        isWaving = false;
    }

    
}
