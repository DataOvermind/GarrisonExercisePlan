using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BasePlot", menuName = "BasePlot")]

public class BasePlot : ScriptableObject
{
    [Header("标识")]
    public string id ="ground";

    [Header("规则")]
    public bool walkAble;
    public bool buildAble;
    public bool isEnd;
    public bool isTarget;
    public bool isEnemySpawnPoint;

    [Header("显示")]
    public Sprite sprite;
    public Color tint = Color.white;
}
