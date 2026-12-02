using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveTest : MonoBehaviour
{
    public EnemySpawn spawner;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) spawner.SpawnWave();
    }
}
