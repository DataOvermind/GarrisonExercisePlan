using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenUAudio : MonoBehaviour
{   
    public AudioClip MainMenuBGM;
    void Start()
    {   
        AudioManager.Instance.PlayBGM(MainMenuBGM);
    }
}
