using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverAudio : MonoBehaviour
{
   
    public AudioClip VBGM;
    public AudioClip FBGM;
    void Start()
    {   
        
        if(GameResultData.isVictory)AudioManager.Instance.PlayBGM(VBGM);
        else AudioManager.Instance.PlayBGM(FBGM);
        
    }
}
