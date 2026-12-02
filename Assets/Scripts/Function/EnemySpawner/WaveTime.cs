
using UnityEngine;

public class WaveTime : MonoBehaviour
{
    public static WaveTime Instance;//单例模式
    public float waveDuration = 180f;//波持续时间
    public float elapsedTime { get; private set; }//经过时间
    public float remainingTime;//剩余时间

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        remainingTime = waveDuration - elapsedTime;
    }



    
}
