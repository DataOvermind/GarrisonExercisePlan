using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShopSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int slotIndex;// 这一格是货架的第几个
    public Image icon;// 卡面图标
    public TextMeshProUGUI AttackDamageText;//塔的数值
    public TextMeshProUGUI AttackRateText;
    public TextMeshProUGUI AttackEffectText;


    public TextMeshProUGUI costText;// 价格文字
    //public GameObject towerPrefab;   // 这个按钮对应哪种塔
    RectTransform RectTransform ;
    bool isEnter=false;
    Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        RectTransform = GetComponent<RectTransform>();
    }

    void Start()
    {
        
        btn.onClick.AddListener(() => ShopManager.Instance.TryBuy(slotIndex));
        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, -460);

        ShopManager.Instance.OnShopChanged += Refresh;   // 货架变化时刷新自己
        Refresh();//开局先刷一次
    }

    void Update()
    {
        if(isEnter)
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, -340, Time.deltaTime*5));
        }
        else
        {
            RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, Mathf.Lerp(RectTransform.anchoredPosition.y, -460, Time.deltaTime*5));
        }
    }

     void OnDestroy()                              
    {
        if (ShopManager.Instance != null)   ShopManager.Instance.OnShopChanged -= Refresh;//解绑
    } 

    // private void OnClick()
    // {
    //     if (towerPrefab == null) return;

    //     Tower tower = towerPrefab.GetComponent<Tower>();
    //     if (tower == null)
    //     {
    //         Debug.LogWarning($"[BuyTower] {towerPrefab.name} 上没有 Tower 组件", this);
    //         return;
    //     }

    //     int cost = tower.buyCost;
    //     if (Economy.Instance.currentCoins < cost)
    //     {
    //         Debug.Log($"金币不足（需要 {cost}）");
    //         return;
    //     }

    //     Economy.Instance.EconomyDecrease(cost);
    //     tower.number++;  // 增加存量

    //     Debug.Log($"购买成功，花费 {cost}，剩余 {Economy.Instance.currentCoins}");
    // }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isEnter =true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isEnter = false;
    }

    public void Refresh()
    {
        TowerCard card = null; 
        if (ShopManager.Instance != null &&ShopManager.Instance.offers != null &&slotIndex < ShopManager.Instance.offers.Length)
        {
             card = ShopManager.Instance.offers[slotIndex];//取出这一格的牌
        }                              

        bool has = card != null;                     // 有没有牌
        icon.enabled = has;                          // 没牌就把图标藏起来


        if (has && (card.towerPrefab == null
         || card.towerPrefab.GetComponent<Tower>() == null
         || card.towerPrefab.GetComponent<Tower>().BulletPrefab == null
         || card.towerPrefab.GetComponent<Tower>().BulletPrefab.GetComponent<Bullet>() == null))
{
    Debug.LogWarning($"[Shop] 卡片「{card.cardName}」配置不完整，请检查塔/子弹 Prefab", this);
}



        if (!has)
        {
            if (AttackDamageText != null) AttackDamageText.text = "";
            if (AttackRateText   != null) AttackRateText.text   = "";
            if (AttackEffectText != null) AttackEffectText.text = "";
            if (costText         != null) costText.text         = "";
            return;
        }
        
        if (has)// 有牌才填剩下的内容
        {
            icon.sprite = card.icon;// 填图标
            var proto = card.towerPrefab.GetComponent<Tower>();// 读价格
            costText.text = proto != null ? proto.buyCost.ToString() : "?";//   读不到就显示问号
        }
        else
        {
            costText.text = "";// 清空价格
        }            

        AttackDamageText.text = has ? $"伤害         {card.towerPrefab.GetComponent<Tower>().BulletPrefab.GetComponent<Bullet>().baseDamage.ToString():F1}" : "";    // 有牌显示塔伤害，没牌清空
        AttackRateText.text =has ? $"攻速         {card.towerPrefab.GetComponent<Tower>().fireGap.ToString():F2}s":"";
        AttackEffectText.text =has ? $"效果  {card.towerPrefab.GetComponent<Tower>().BulletPrefab.GetComponent<Bullet>().attackEffect:F1}":"";
        btn.interactable = has;// 没牌时按钮不可点

                          
    }
}
