using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResultManager : MonoBehaviour
{   
    public static GameResultManager Instance ;
    public int killCount=0;
    [Header("基地生命值")]
    public int baseHealth =100; // 基地的初始生命值
    public int currentHealth; // 当前生命值
    public int LastWaveHealth;//上一波剩余生命值

    void Awake()
    {       
        Instance = this;
        GameResultData.GameDataReset();
        currentHealth = baseHealth; // 初始化当前生命值
        LastWaveHealth =currentHealth;
    }

    void Start()
    {
        // 订阅的事件
        Enemy.OnReachedStrongHold += HandleEnemyReachedStrongHold;
        WaveManager.Instance.OnWaveOver += HandleWaveOver;
        WaveManager.Instance.OnWaveTimeOver += HandleWaveTimeOver;
        WaveManager.Instance.OnAliveCountChanged += HandleAliveCountChanged;
    }

    void OnDestroy()
    {
        // 取消订阅的事件
        Enemy.OnReachedStrongHold -= HandleEnemyReachedStrongHold;
        WaveManager.Instance.OnWaveOver -= HandleWaveOver;
        WaveManager.Instance.OnWaveTimeOver -= HandleWaveTimeOver;
        WaveManager.Instance.OnAliveCountChanged -= HandleAliveCountChanged;
    }

    void HandleEnemyReachedStrongHold()
    {
        currentHealth--; // 每次有敌人到达基地，生命值减1
        Debug.Log("基地生命值：" + currentHealth);

        if (WaveManager.Instance.aliveCount <= 0)
        {
            Debug.Log("当前波次敌人已全部消灭，波次结束，基地生命值：" + currentHealth);
            WaveManager.Instance.OnWaveFinished();//通知波次管理器，波次结束
            LastWaveHealth =currentHealth;
        }


        if (currentHealth <= 0)
        {  
            WaveManager.Instance.OnWaveFinished();//通知波次管理器，波次结束
            LastWaveHealth =currentHealth;
        }
    }

    void HandleAliveCountChanged(int aliveCount)
    {
        if (aliveCount <= 0&&currentHealth == LastWaveHealth&&WaveManager.Instance.currentWaveValue<=0)
        {
            Debug.Log("当前波次敌人已全部消灭，完美作战，！！！！！波次结束，基地生命值：" + currentHealth);
            WaveManager.Instance.OnWaveFinished();//通知波次管理器，波次结束
        }
        LastWaveHealth =currentHealth;
    }
   


    void HandleWaveTimeOver(int aliveCount)
    {
        if (aliveCount > 0)
        {
            currentHealth -= aliveCount; // 波次时间结束时，存活敌人数量扣除生命值
            Debug.Log("波次时间结束，存活敌人数量：" + aliveCount + "，基地生命值：" + currentHealth);
        }
        WaveManager.Instance.OnWaveFinished();//通知波次管理器，波次结束 
        LastWaveHealth =currentHealth; 
    }
   

    void HandleWaveOver(int currentWave, int totalWaves)
    {   
        Enemy[] remainingEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in remainingEnemies)
        {
            Destroy(enemy.gameObject);//后面改为放回对象池
        }

        if (currentWave >= totalWaves && currentHealth > 0)
        {
            Debug.Log("游戏胜利！");
            // 在这里可以添加游戏胜利的逻辑，比如显示胜利界面、停止游戏等
            GoToResultScene(true);            // 胜利
        }
        else if (currentHealth <= 0)
        {
            Debug.Log("游戏失败！");
            // 在这里可以添加游戏失败的逻辑，比如显示失败界面、停止游戏等
             GoToResultScene(false);            // 胜利
        }
        else
        {
            Debug.Log("波次结束，基地生命值：" + currentHealth);
            // 如果游戏还没结束，进入休整期
          
            //TODO,底部UI重新开放
        }
       
    }

    /// <summary>把本局数据写进静态类，然后切到结算场景</summary>
void GoToResultScene(bool victory)
{
    // ① 填数据
    GameResultData.isVictory     = victory;
    GameResultData.wavesCleared  = WaveManager.Instance.currentWave - 1;   // 已在打的那波不算
    GameResultData.wavesTotal    = WaveManager.Instance.totalWaves;
    GameResultData.kills         = killCount;        // 需要一个累计变量，见下
    GameResultData.baseHealth    = currentHealth;
    GameResultData.baseHealthMax = baseHealth;

    // ② 恢复时间（结算场景不能被冻结）
    Time.timeScale = 1f;

    // ③ 切场景
    SceneManager.LoadScene("GameOver");
}

}
