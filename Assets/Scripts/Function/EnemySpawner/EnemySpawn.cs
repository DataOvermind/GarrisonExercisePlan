using System.Collections;
using System.Collections.Generic;                   // List<T>
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [Header("引用")]
    public FlowFieldManager flow;                   // 流场管理器，用来给敌人注入方向
    public MapGrid grid;                            // 地图，用来读刷怪点、算格心坐标
    public GameObject enemyPrefab;                  // 敌人模板（必须是 Project 里的 Prefab 资产）
    [Header("节奏")]
    public float gapBetweenEnemies = 6f;         // 同一个点连续刷怪的间隔（秒）
    public float gapBetweenPoints  = 6f;          // 两个刷怪点之间的间隔（秒）
    public float gapDown =0.6f;//每次生成gap减少的时间
    public float WaveDown ;
    [Header("解锁节奏")]
    public int startMaxIndex = 0;      // 第 1 波能用到第几个（0 = 只有第一个）
    public int wavesPerUnlock ;     // 每 2 波解锁一个新怪

    void Start()
    {
        wavesPerUnlock =WaveData.enemyGap;
        SortPool();  // 按价值升序,排序怪物池，保证"下标越大越强"
    }

    void SortPool()
    {
        if (WaveManager.Instance.pool == null || WaveManager.Instance.pool.Length == 0) return;

        // 过滤掉空位，再按 value 排序
        var list = new List<EnemyParameter>();
        foreach (var p in WaveManager.Instance.pool) if (p != null) list.Add(p);
        list.Sort((a, b) => a.value.CompareTo(b.value));
        WaveManager.Instance.pool = list.ToArray();
    }

    public int GetMaxIndex(int wave)
    {
        if (WaveManager.Instance.pool == null || WaveManager.Instance.pool.Length == 0) return -1;

        int idx = startMaxIndex + (wave - 1) / Mathf.Max(1, wavesPerUnlock);
        return Mathf.Clamp(idx, 0, WaveManager.Instance.pool.Length - 1);
    }

    /// <summary>外部调这个来开一波</summary>
    public void SpawnWave()
    {   
        int maxIndex = GetMaxIndex(WaveManager.Instance.currentWave);//波次下标
    
        int budget = WaveManager.Instance.GetWaveBudget(WaveManager.Instance.currentWave);//预算价值
        


        List<EnemyParameter> list = BuildWave(budget,maxIndex);      // 按预算组出"这一波有哪些怪"

        if (list.Count == 0)                        // 组不出怪（池子空 / 预算太低）
        {
            Debug.LogWarning($"[Spawner] {WaveManager.Instance.name} 组不出怪", this);
            return;                                 // 直接结束，不启动协程
        }

        int sum = 0;                                // 统计实际总价值
        foreach (var e in list) sum += e.value;     // 累加
        WaveManager.Instance.currentWaveValue = sum; // 更新当前波次剩余价值
        WaveManager.Instance.aliveCount =list.Count;

        Debug.Log($"[Spawner] 第{WaveManager.Instance.currentWave}波 "
        + $"预算={budget} 组出={list.Count}只 实际价值={sum} "
        + $"maxCount={WaveManager.Instance.maxCount}");

        WaveDown = Mathf.Clamp(WaveManager.Instance.currentWave,0,4);

        StartCoroutine(SpawnRoutine(list));   // 启动刷怪协程
    }

    // ---------------- 组波：预算 + 权重 ----------------

    /// <summary>按价值预算随机组出一波怪</summary>
    List<EnemyParameter> BuildWave(int budget, int maxIndex)
    {
        var result = new List<EnemyParameter>();          // 结果列表

        if (WaveManager.Instance.pool == null || WaveManager.Instance.pool.Length == 0)  return result;   //没配池子返回空列表，交给调用方处理

        while (budget > 0 && result.Count < WaveManager.Instance.maxCount)
        {
            // 条件依次是：还有钱 / 没超数量上限

            EnemyParameter pick = WeightedPick(budget,maxIndex);   // 从"买得起"的怪里按权重抽一个
            if (pick == null) break;                           // 一个都买不起，结束

            result.Add(pick);                       // 加入本波列表
            budget -= pick.value;                   // 扣掉它的价值
        }

        return result;                              // 返回组好的列表
    }

    /// <summary>在"买得起"的怪物里，按 weight 加权随机抽一个</summary>
    static EnemyParameter WeightedPick(int budget, int maxIndex)
    {
        int n = Mathf.Min(maxIndex + 1, WaveManager.Instance.pool.Length);
        float total = 0f;                           // 所有候选的权重之和

        for (int i = 0; i < n; i++)       // 第一遍：累加权重
        {
            if (WaveManager.Instance.pool[i] == null) continue;          // 池子里有空位，跳过
            if (WaveManager.Instance.pool[i].value > budget) continue;   // 买不起，跳过
            total += WaveManager.Instance.pool[i].weight;                // 累加权重
        }

        if (total <= 0f) return null;               // 没有候选，返回空

        float r = Random.value * total;             // 在 [0, total) 里随机落一个点

        for (int i = 0; i < n; i++)       // 第二遍：减权重，减到 ≤0 就命中
        {
            if (WaveManager.Instance.pool[i] == null) continue;          // 同样的过滤条件必须重复一遍
            if (WaveManager.Instance.pool[i].value > budget) continue;

            r -= WaveManager.Instance.pool[i].weight;                    // 减去当前候选的权重
            if (r <= 0f) return WaveManager.Instance.pool[i];            // 落点落在它身上
        }

        return null;                                // 理论上到不了这里，兜底
    }

    // ---------------- 刷怪 ----------------
    public IEnumerator SpawnRoutine( List<EnemyParameter> list)
    {
        List<Vector2Int> points = PickPoints(); // 按规则挑刷怪点

        if (points.Count == 0)                      // 地图上没刷怪点
        {
            Debug.LogWarning("[Spawner] 地图上没有刷怪点", this);
            yield break;                            // 结束协程
        }

        int index = 0;                              // 当前刷到列表第几只

        foreach (var p in points)                   // 轮流分配给每个刷怪点
        {
            int perPoint = Mathf.CeilToInt((float)list.Count / points.Count);
            // ↑ 平均分配；用 Ceil 保证不会漏掉最后几只

            for (int i = 0; i < perPoint && index < list.Count; i++)
            {
                SpawnOne(p, list[index]);           // 在第 p 个点刷第 index 只怪
                index++;                            // 指针后移
                gapBetweenEnemies -= gapDown;
                gapBetweenEnemies = Mathf.Clamp(gapBetweenEnemies,0.1f,5f);
                yield return new WaitForSeconds(gapBetweenEnemies);   // 间隔
            }
            gapBetweenPoints -=gapDown+WaveDown*0.5f;
            gapBetweenPoints = Mathf.Clamp(gapBetweenPoints,0.1f,5f);
            yield return new WaitForSeconds(gapBetweenPoints);        // 换点前多等一会
        }
    }

    void SpawnOne(Vector2Int cell, EnemyParameter def)
    {
        Vector3 pos = grid.CellCenterToWorld(cell.x, cell.y);// 格子转成格心世界坐标
        pos.z = 0f;// 和 2D 平面一致
        
        GameObject go;
        go = PoolManager.Instance.Spawn(enemyPrefab, pos, Quaternion.identity);// 生成
        var enemy = go.GetComponent<Enemy>();                  // 取组件

        // if (enemy == null)                                     // 模板上没挂 Enemy
        // {
        //     Debug.LogError("[Spawner] enemyPrefab 上没有 Enemy 组件", this);
        //     go.GetComponent<PooledObject>()?.Release();
        //     Destroy(go);                                       // 销毁半成品，避免残留
        //     return;
        // }

        enemy.InitandSetField( flow.Field,def);// ← 关键：套用配置 + 注入流场
        
        if (WaveManager.Instance != null)WaveManager.Instance.OnEnemySpawned(); 
    }

    // ---------------- 选点（沿用你原来的逻辑） ----------------

    /// <summary>按规则挑选本波要用的刷怪点</summary>
    List<Vector2Int> PickPoints()
    {
        var all = new List<Vector2Int>(grid.SpawnCells);    // 复制一份，避免打乱原列表
        if (all.Count == 0) return all;                     // 没有刷怪点，返回空

        switch (WaveManager.Instance.spawnRule)                             // 按规则分支
        {
            case SpawnRule.All:
                Shuffle(all);                             // 全部一起刷
                return all;

            case SpawnRule.RandomOne:                       // 随机一个
                return new List<Vector2Int> { all[Random.Range(0, all.Count)] };

            case SpawnRule.RandomN:                         // 随机 N 个
                Shuffle(all);                               // 先洗牌，随机分配EnemySpawnPoint在list中的下标
                return all.GetRange(0, Mathf.Clamp(WaveManager.Instance.randomCount, 1, all.Count));//取list中下标为0~N的EnemySpawnPoint
                // ↑ Clamp 防止填了 0 或超过实际数量

            default:                                        // 兜底
                return all;
        }
    }

    /// <summary>Fisher-Yates 洗牌，保证每种排列等概率</summary>
    static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)            // 从后往前
        {
            int j = Random.Range(0, i + 1);                 // 在 [0, i] 里随机选一个
            (list[i], list[j]) = (list[j], list[i]);        // 交换（C# 7 元组交换）
        }
    }
}