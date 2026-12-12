
using UnityEngine;

/// <summary>附着类型</summary>
public enum AttachType
{
    None,//无
    Frost,//寒冷，减速
    Fire,//火焰，持续伤害
    Electricity,//电磁，易伤
}

/// <summary>某一级的数值</summary>
[System.Serializable]
public struct AttachLevel
{
    [Tooltip("附着层数")]
    public float value ;//附着层数
    [Tooltip("持续时间")]
    public float duration;
}

/// <summary>一种附着：类型 + 三级参数</summary>
[System.Serializable]
public struct AttachConfig          // class → struct
{
    public AttachType type;         // struct 字段不能有 = 初始值（C# 10 之前）
    public AttachLevel level1;
    public AttachLevel level2;
    public AttachLevel level3;
    public AttachLevel Get(int level)
    {
         switch (level)
        {
            case 1:  return level1;
            case 2:  return level2;
            case 3:  return level3;
            default: return level1;
        }
    }
}
