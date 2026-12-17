using UnityEngine; 

/// <summary>敌人特殊能力枚举</summary>
public enum EnemyAbility
{
    None,              // 无
    ReflectPhysics,    // 反弹物理子弹
    SpinTowers,        // 受击时让范围内的塔旋转
    ALL,
}

[CreateAssetMenu( menuName = "EnemyParamter")]
public class EnemyParameter : ScriptableObject 
{
    [Header("显示")]                         
    public Sprite sprite;                           // 这只怪用的贴图

    [Header("移动")]
    public float maxSpeed = 2f;                     // 最大速度（单位/秒）
    public float maxForce = 5f;                     // 转向加速度上限
    public float turnSpeed = 720f;                  // 模型旋转速度（度/秒）
    public float spriteOffset = -90f;               // 贴图朝向补偿：图朝上填 -90

    [Header("生命")]
    public float maxHp = 30f;                       // 最大血量
    public GameObject deathVfx;                     // 死亡特效 Prefab

    [Header("刷怪")]
    public int value = 1;                           // 价值：占多少预算（1=炮灰，5=精英）
    public float weight = 5f;                       // 权重：被抽中的相对概率

    [Header("经济")]
    public int bounty = 10;                         // 击杀奖励金币

    [Header("碰撞体")]
    public float colliderRadius = 0.35f;        // 碰撞半径
    public Vector2 colliderOffset = Vector2.zero;// 碰撞体相对物体的偏移，留0

    [Header("特殊能力")]
    public EnemyAbility ability = EnemyAbility.None;    // 能力类型
    public float abilityRadius = 3f;                    // 生效半径
    public float abilityDuration = 2f;                  // 持续时间
    public float abilityCooldown = 1f;                  // 冷却
    public float strongTime =1f;

    [Header("能力音效")]
    public AudioClip reflectSFX; // 3 号：金属反弹
    public AudioClip abilitySFX;  // 4 号：大地震颤

    
}