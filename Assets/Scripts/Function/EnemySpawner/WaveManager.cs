using System;
using System.Collections.Generic;
using UnityEngine;

public enum SpawnRule
{
    All,        // 本波使用全部刷怪点
    RandomOne,  // 本波随机挑 1 个刷怪点
    RandomN     // 本波随机挑 N 个刷怪点
}

public class WaveManager :MonoBehaviour
{
    public static WaveManager Instance ;//单例模式 
    public int totalWaves;//总波数
    [field:SerializeField]public int currentWave { get; set; } //当前波数
    [field:SerializeField]public int aliveCount{get; set;}//当前存活敌人数量

    public event Action<int,int> OnWaveStart;//波数开始事件
    public event Action<int,int> OnWaveOver;//波数结束事件
    public event Action<int> OnWaveTimeOver;//波数时间结束事件
    public event Action<int> OnAliveCountChanged;//存活敌人数量改变事件

    [Header("引用")]
    public EnemySpawn spawner;

    [Header("价值曲线")]
    public int baseValue = 1000;//基础价值
    public float valueMultiplier ;//价值倍数
    public int maxValue = 10000;//最大价值
    public int currentWaveValue;//当前波次剩余价值
    
    
    [Header("怪物池")]         //本波可能出现的怪
    public EnemyParameter[] pool;   // 拖多个 EnemyDef 进来，空位会被跳过
    public int maxCount = 10000000;  // 数量上限，防止单个怪过多

    [Header("刷怪点规则")]
    public SpawnRule spawnRule = SpawnRule.All; // 默认全部
    public int randomCount = 2;   // RandomN 时用：挑几个点

    bool _waveEnded;// 本波是否已结束

    void Awake()
    {
        Instance = this;
        totalWaves = WaveData.totalWave;
        valueMultiplier  =WaveData.valueGenth;
        currentWave = 1;
        aliveCount = 0;
    }


        /// <summary>开下一波（按空格、按钮都调这个）</summary>
    public void StartNextWave()
    {
        if (currentWave > totalWaves) return;
        if (spawner == null) { Debug.LogError("[WaveManager] 没拖 spawner", this); return; }

        
        _waveEnded = false; 
        aliveCount = 0;
        OnWaveStart?.Invoke(currentWave, totalWaves);
        Debug.Log($"当前第 { currentWave } 波");
        spawner.gapBetweenEnemies =6f;
        spawner.gapBetweenPoints =6f;

        spawner.SpawnWave();                              // ← 关键：真正开始
    }
   

    public void OnEnemySpawned()
    {
        OnAliveCountChanged?.Invoke(aliveCount);
    }//敌人生成时调用

    public void OnEnemyRemoved(Enemy _enemy)
    {   
        currentWaveValue =currentWaveValue - _enemy.enemy.value; // 减少当前波次剩余价值
        if (aliveCount <= 0) return;                    // 已经是 0，忽略
        aliveCount--;
        OnAliveCountChanged?.Invoke(aliveCount);  
    }//敌人销毁时调用

    public int GetWaveBudget(int wave)
    {
        if (wave <= 0) return baseValue;

        float v = baseValue * Mathf.Pow(valueMultiplier, wave - 1);
        return Mathf.Clamp(Mathf.RoundToInt(v), baseValue, maxValue);
    }

    public void OnWaveFinished()
    {   
        // List<EnemyParameter> list = new List<EnemyParameter>();
        // StopCoroutine(spawner.SpawnRoutine(list));
        if (_waveEnded) return; 
         _waveEnded = true;
        NextWaveButtonUI.instance.ThisWaveOver();//下一波按钮下移
        OnWaveOver?.Invoke(currentWave, totalWaves);
        currentWave++;
    }

    public void OnWaveTimeFinished()
    {   
        OnWaveTimeOver?.Invoke(aliveCount);
    }

}