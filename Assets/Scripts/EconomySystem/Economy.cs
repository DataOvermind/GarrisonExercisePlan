using System.Collections;
using System;
using UnityEngine;

public class Economy : MonoBehaviour
{
    public static Economy Instance;//单例模式，全局唯一,方便调用；

    [Header("初始金币数量")]
    public int baseCoins=150;

    public int currentCoins{get;private set;}

    /// <summary>金币变化时触发，参数是当前总值</summary>//用于UI实时显示金币数量
    public event Action<int> OnCoinsChanged;

    void Awake()
    {   
        Instance =this;
        currentCoins =baseCoins;
    }

    void Start()
    {
        OnCoinsChanged?.Invoke(currentCoins);//启动时通知一次，让UI显示初始金币数量
    }


    //////////////// <summary>方法函数，作为接口供外部调用
    public bool isEnoughToSpend(int amount)//金币是否足够支持花费
        =>(currentCoins>=amount);

    public void EconomyAdd(int amount)//添加金币
    {
        if (amount <= 0) return;
        currentCoins += amount;
        OnCoinsChanged?.Invoke(currentCoins);
    }

    public void EconomyDecrease(int amount)//减少金币
    {
        currentCoins -= amount;
        if(currentCoins<0)currentCoins =0;
        OnCoinsChanged?.Invoke(currentCoins);
    }


}
