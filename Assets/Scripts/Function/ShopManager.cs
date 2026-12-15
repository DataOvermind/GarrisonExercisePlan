
using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class TowerCard
{
    public string cardName;

    public GameObject towerPrefab;   // 实际要建的塔
    public Sprite icon;              // 卡面
    public int tier;                 // 0 = 1阶, 1 = 2阶, 2 = 3阶
    public int weight = 10;          // 同阶内的相对权重（不是百分比）
}

[System.Serializable]
public class LevelConfig
{
    public int level;                // 1,2,3...
    public int levelUpCost;          // 升到下一级要多少金币
    public int shopSlots = 3;        // 这一级商店显示几张
    public float[] tierWeights;      // 各阶权重，索引 = tier。0 = 未解锁
}

public class ShopManager : MonoBehaviour
{
   public static ShopManager Instance;

    [Header("牌池")]
    public TowerCard[] allCards;// 12 张牌
     [Header("等级表")]
    public LevelConfig[] levels;// 1~5 级
    public int currentLevel = 1;
     [Header("商店")]
    public int refreshCost = 2;           // 手动刷新花费
    public TowerCard[] offers { get; private set; }   // 当前货架
    public event Action OnShopChanged;// UI 订阅

    public AudioClip clip;

    void Awake() => Instance = this;

    LevelConfig Cfg => levels[Mathf.Clamp(currentLevel - 1, 0, levels.Length - 1)];


    void Start()
    {
        RollShop();
    }



     // ---------------- 抽取 ----------------
    public void RollShop()
    {
        LevelConfig cfg =Cfg;//阶级
        offers =new TowerCard[cfg.shopSlots];//抽几张

        for(int  i =0;i<offers.Length;i++)
        {
            offers[i]=PickOne(cfg);
        }
        OnShopChanged?.Invoke();
    }

    public TowerCard PickOne(LevelConfig cfg)//抽一张牌
    {
        int tier =PickTier(cfg);//定阶

        var pool = new List<TowerCard>();//临时牌库
        foreach(var c in allCards)
        {
           if (c != null && c.tier == tier) pool.Add(c);//添加选中阶的牌到临时牌库
        }
        if (pool.Count == 0) return null;             // 这一阶没有牌返回空
        return WeightedPick(pool); 
    }

    public int PickTier(LevelConfig cfg)//>按等级权重决定"这次出几阶",定阶
    {
        float total =0;
        foreach(float w in cfg.tierWeights)//遍历权重
        {
            total +=Mathf.Max(0,w);
        }

        float r = UnityEngine.Random.value *total;// 在 [0, total) 里取一个随机点
        for(int  t =0;t<cfg.tierWeights.Length;t++)//逐次减去每阶权重，判断随机值在哪一阶
        {
            r -= Mathf.Max(0,cfg.tierWeights[t]);
            if (r <= 0f) return t;
        }
        return 0;
    }

    public TowerCard WeightedPick(List<TowerCard> pool)
    {
        float total = 0f;                             // 权重总和
        foreach (var c in pool)                       // 先累加
            total += Mathf.Max(1, c.weight);          //   至少按 1 算，避免权重填 0 导致抽不到

        float r = UnityEngine.Random.value * total;   // 取随机点
        foreach (var c in pool)                       // 再逐张累减
        {
            r -= Mathf.Max(1, c.weight);              //   减去这张的权重
            if (r <= 0f) return c;                    //   减到 0 以下 → 命中这张
        }                                            
        return pool[pool.Count - 1];                  // 兜底：返回最后一张
    }

     // ---------------- 升本 ----------------          // 等级提升相关

    /// <summary>尝试升一级；钱不够返回 false</summary>
    public bool TryLevelUp() // 供升级按钮调用
    {
        if (currentLevel >= levels.Length) // 已经是最高级 不能再升
        {
            Debug.Log("已经是最高级，不能再升本");
            return false;// 金币不足 失败
        }

        int cost = Cfg.levelUpCost; // 读当前等级配置里的升级费用
        if (Economy.Instance.currentCoins < cost) 
        {
            Debug.Log(" 金币不足，升本失败");
            return false;// 金币不足 失败
        }

        Economy.Instance.EconomyDecrease(cost); // 扣金币
        currentLevel++;// 等级 +1
        RollShop(); // 升级后立刻按新概率重抽
        return true;// 返回成功
    }

    // ---------------- 刷新 ----------------    
     /// <summary>花钱刷新货架</summary>
    public bool TryRefresh()                          // 供刷新按钮调用
    {
        if (Economy.Instance.currentCoins < refreshCost)// 钱不够 → 失败
        {
            Debug.Log("金币不足，刷新失败");
            return false;// 金币不足 失败
        }

        Economy.Instance.EconomyDecrease(refreshCost); // 扣刷新费
        RollShop();// 重抽
        return true;// 成功
    } 

    public bool TryBuy(int shopslot)
    {
        TowerCard card = offers[shopslot];// 取出这一格的牌
        if (card == null || card.towerPrefab == null) return false;

        var proto = card.towerPrefab.GetComponent<Tower>();//取Tower组件
        int cost = proto.buyCost;

        if (Economy.Instance.currentCoins < cost) return false;//钱不够 失败
        Economy.Instance.EconomyDecrease(cost);// 扣钱
        BuildTower.Instance.AddStock(card.towerPrefab, 1);//把这张牌对应的塔入库+1
        offers[shopslot] = null;// 买走的格子空出来
        OnShopChanged?.Invoke();// 通知 UI 把这一格变暗
        AudioManager.Instance.PlaySFX(clip);
        return true;// 成功
    }
                                              

}
