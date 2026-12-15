
using System;
using System.Numerics;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("塔的预制体")]
    public GameObject TowerPrefab;
    [Header("攻击范围")]
    public float attackRadius;
    [Header("攻击对象")]
    public LayerMask EnemyLayer;
    [Header("寻路引用")]
    public FlowFieldManager flow;
    [Header("子弹引用")]
    public GameObject BulletPrefab;
    [Header("花费")]
    public int buildCost;
    public int buyCost;
    [Header("属性")]
    public float fireGap;//射速
    public float fireCooldownTime;
    [Header("存量")]
    public int number=0;
    [Header("异常状态")]
    public float spinSpeed =1440f;      // 自转速度（度/秒）

    float _spinTimer;                   // 剩余旋转时间


    public float turnSpeed;
    public float spriteOffset = 0;//定义炮塔贴图的正方向
    float _angle;

    readonly Collider2D[] _hits = new Collider2D[100];

    private TowerBaseState currentState;
    protected TowerBaseState patrolState;
    protected TowerBaseState attackState;
    protected TowerBaseState deadState;

    void Awake()
    {   
        if (flow == null) flow = FlowFieldManager.Instance;

        patrolState = new TowerPatrolState();     // 必须在 Start 之前创建
        attackState = new TowerAttackState();
        // deadState = new TowerDeadState();      // 还没写这个类就先注释掉
    }

    void Start()
    {   
        number =0;
        fireCooldownTime =0;
        SwitchState(TowerState.Patrol);//开始默认巡逻状态
    }

    void Update() 
    {   
         //旋转状态优先
        if (_spinTimer > 0f)
        {
            _spinTimer -= Time.deltaTime;
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }
        currentState?.LogicUpdate();    // 每帧驱动逻辑更新；?. 防空
    }
    void FixedUpdate()
    {
        currentState?.PhysicsUpdate();  // 固定帧驱动物理更新
    }



    public void SwitchState(TowerState state)//状态机状态转换函数
    {
        var newState = state switch
        {
            TowerState.Patrol => patrolState,
            TowerState.Attack => attackState,
            TowerState.Dead =>deadState,
            _ =>null
        };
        currentState?.OnExit();
        currentState = newState;
        currentState.OnEnter(this);
    }


    public bool FoundEnemy()//攻击范围内判断是否有敌人
    {
        return Physics2D.CircleCast(transform.position,attackRadius,UnityEngine.Vector2.right,0,EnemyLayer);
    }

 /// <summary>在攻击范围内找「离据点最近」的敌人；没有就返回 null</summary>
    public Enemy FindTarget()
    {
        // 前置条件：流场必须建好，否则查不到距离，直接返回
        if (flow == null || flow.Field == null || !flow.Field.IsReady) return null;
        if( _spinTimer>0)return null;

        // 圆形范围查询。NonAlloc 版本把结果写进我们自己的数组，
        // 不产生新的数组分配。返回值是实际查到的个数。
        int count = Physics2D.OverlapCircleNonAlloc(
            transform.position,   // 圆心：塔自己的位置（Vector3 会隐式转成 Vector2）
            attackRadius,         // 半径
            _hits,                // 结果写进_hits
            EnemyLayer);          // 只查敌人

        Enemy best = null;        // 目前找到的最佳目标
        float bestDist= float.MaxValue;  // 目前的最小代价。初值取"无穷大"，保证第一个一定比它小

        for (int i = 0; i < count; i++)   // 只遍历实际查到的个数
        {
            // 从碰撞体反查敌人组件
            var enemy = _hits[i].GetComponent<Enemy>();

            if (enemy == null||!enemy.IsAlive) continue;  // 这一层上可能有别的物体（比如障碍），跳过

            float dist = DistToStrongHold(enemy.transform.position);   // 算它到据点的路径距离

            if (dist < bestDist)          // 比当前最优还小 → 换目标
            {
                bestDist = dist;
                best = enemy;
            }
        }

        return best;                      // 可能为 null（范围内没敌人）
    }

    ///获得SrtongHold的距离，用于FindTarget函数
    public float DistToStrongHold(UnityEngine.Vector3 pos)
    {
        // 世界坐标 → 格子坐标。流场是按格子存的，必须先转换
        Vector2Int cellpos = flow.grid.WorldToCell(pos);

        // TryGetDistance 是流场提供的查询：这个格子能不能到据点？能的话代价是多少？
        if (flow.Field.TryGetDistance(cellpos, out float d))
            return d;                     // 查到了，直接用（10 = 一步直走，14 = 一步斜走）

        // 查不到（敌人在地图外 / 脚下是不可走格）→ 用直线距离兜底
        // 乘 10 是为了让单位和流场一致，否则两种距离混在一起比大小会失真
        return UnityEngine.Vector2.Distance(pos, flow.Field.StrongHoldWorldPos) * 10f;
    }

     /// <summary>目标是否还在攻击范围内</summary>
    public bool InRange(UnityEngine.Vector3 pos)
        => UnityEngine.Vector2.Distance(transform.position, pos) <= attackRadius;

    ///面向敌人///
    public void FaceTarget(UnityEngine.Vector3 targetPos)
    {   
        if (_spinTimer > 0f) return;//旋转期间不接管朝向
        var dir = targetPos- transform.position;
        if (dir.sqrMagnitude < 1e-6f) return; //重合直接返回
        float target = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + spriteOffset;
        // Atan2(y, x) 算出速度方向的角度（弧度），乘 Rad2Deg 转成度。
        // 加 spriteOffset 是因为贴图默认朝上，而 0° 在数学上是朝右
        _angle = Mathf.MoveTowardsAngle(_angle, target, 360*turnSpeed * Time.deltaTime);
        // 平滑转向：每帧最多转 turnSpeed*deltaTime 度。
        // 用 MoveTowardsAngle 而不是 Lerp，因为它会正确处理 359°→1° 的跨越

        transform.rotation = UnityEngine.Quaternion.Euler(0f, 0f, _angle);
        // 应用到物体旋转（2D 只转 Z 轴）
    }


    /// <summary>开火</summary>
    public void Fire(Enemy target)
    {   
        GameObject go;
        go = PoolManager.Instance.Spawn(BulletPrefab,transform.position,UnityEngine.Quaternion.identity);

        var bullet =go.GetComponent<Bullet>();
        bullet.InitBullet(target);
    }

    public bool InCoolDown()
    {
        return fireCooldownTime<=0? false:true;
    }

    public void ApplySpin(float duration)
    {
        _spinTimer = Mathf.Max(_spinTimer, duration);      // 取较长的那个
    }


}


    

