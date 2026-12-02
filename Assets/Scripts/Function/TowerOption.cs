using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerOption : MonoBehaviour
{
    public string towerName;
    public Sprite towerIcon;
    public GameObject towerPrefab;
    public int buildCost;

    [Tooltip("卡面显示的效果标签，如：减速 / 穿透 / 范围")]
    public string effectTag = "单体";
    [TextArea] public string desc;
}
