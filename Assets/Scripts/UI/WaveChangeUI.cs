using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WaveChangeUI : MonoBehaviour
{
    public Button wave11Button;
    public Button wave5Button;

    public GameObject wave11image;
    public GameObject wave5image;

    void Start()
    {   
        //默认为11波
        Handle11Wave();


        wave11Button.onClick.AddListener(Handle11Wave);
        wave5Button.onClick.AddListener(Handle5Wave);
    }

    void Handle11Wave()
    {
        wave11image.SetActive(true);
        wave5image.SetActive(false);

        WaveData.is11Wave =true;
        WaveData.totalWave =11;
        WaveData.enemyGap =2;
        WaveData.valueGenth =1.2f;
    }

    void Handle5Wave()
    {
        wave5image.SetActive(true);
        wave11image.SetActive(false);

        WaveData.is11Wave =false;
        WaveData.totalWave =5;
        WaveData.enemyGap =1;
        WaveData.valueGenth =1.5f;
    }
}
