using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetBGMSource : MonoBehaviour
{
    public AudioClip defultBGM;
    public AudioClip fightBGM1;
    public AudioClip fightBGM2;
    public AudioClip fightBGM3;
    public AudioClip fightBGM4;
    public AudioClip fightBGM5;

    void Start()
    {
        AudioManager.Instance.PlayBGM(defultBGM);
        WaveManager.Instance.OnWaveStart +=HandleWaveStart;
        WaveManager.Instance.OnWaveOver += HandleWaveOver;
    }

    void OnDestroy()                         
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStart -= HandleWaveStart;
            WaveManager.Instance.OnWaveOver  -= HandleWaveOver;
        }
    }

    void HandleWaveStart(int currentWave ,int totalWave)
    {
        switch(10*currentWave/totalWave)
        {   
            case 0: AudioManager.Instance.PlayBGM(fightBGM1);break;
            case 1: AudioManager.Instance.PlayBGM(fightBGM1);break;
            case 2: AudioManager.Instance.PlayBGM(fightBGM1);break;
            case 3: AudioManager.Instance.PlayBGM(fightBGM2);break;
            case 4: AudioManager.Instance.PlayBGM(fightBGM2);break;
            case 5: AudioManager.Instance.PlayBGM(fightBGM2);break;
            case 6: AudioManager.Instance.PlayBGM(fightBGM3);break;
            case 7: AudioManager.Instance.PlayBGM(fightBGM3);break;
            case 8: AudioManager.Instance.PlayBGM(fightBGM4);break;
            case 9: AudioManager.Instance.PlayBGM(fightBGM4);break;
            case 10: AudioManager.Instance.PlayBGM(fightBGM5);break;
            default: AudioManager.Instance.PlayBGM(fightBGM1);break;
        }
    }

    void HandleWaveOver(int currentWave ,int totalWave)
    {
        AudioManager.Instance.PlayBGM(defultBGM);
    }
   
}
