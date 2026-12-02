using UnityEngine; 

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
}