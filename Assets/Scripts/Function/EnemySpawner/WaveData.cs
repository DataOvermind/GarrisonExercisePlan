using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WaveData 
{
   public static bool is11Wave ;
   public static int totalWave;
   public static int enemyGap;
   public static float valueGenth;

    public static void GameDataReset()
    {
       is11Wave = true;
       totalWave =11;
       enemyGap =2;
       valueGenth =1.2f;
    }
}
