using System;
using System.Collections;
using UnityEngine;


/// <summary>
/// 敌人移动：流场给方向，Steering 给速度
/// </summary>
public class Enemy : MonoBehaviour
{  
    public EnemyParameter enemy;      // 这一只怪属于哪种类型（运行时由 Init 赋值）
    public EnemyStatus status;//附着状态
    CircleCollider2D _col;      // 缓存碰撞体，避免每次 GetComponent
   
    public float currentHp;
    Vector2 _smoothDir;              // 平滑后的方向
    public float dirSmooth = 12f;    // 平滑强度，越大越跟手、越小越稳
    Color originColor ;//初始颜色
    SpriteRenderer sr;
    Coroutine flashRoutine; // 当前闪红协程的句柄，用来停掉 
    Vector2 _velocity;//速度
    int _bount;//赏金，击败敌人后掉落的金币数量
    float _angle;
    FlowField _flowField;//流场引用，由 InitandSetField函数引入
    bool _isArrived;
    bool _isDead;


    void Awake()
    {
        sr =GetComponent<SpriteRenderer>();//取渲染器
        if(sr != null)originColor =sr.color;
        _col = GetComponent<CircleCollider2D>(); 
        status =GetComponent<EnemyStatus>();

    }

    void Update()
    {
        EnemySteering();
    }

     /// <summary>到达终点时触发事件（漏怪扣血接这里）</summary>
    public static event Action OnReachedStrongHold;
    /// <summary>死亡时触发（计分、掉落金币接这里）</summary>
    public static event Action OnDied;


    public void InitandSetField(FlowField flowField,EnemyParameter p)
    {
        this.enemy = p;   
        _flowField =flowField;
         currentHp = enemy.maxHp; // 开局满血
        _isArrived =false;
        _bount =enemy.bounty;
        _isDead =false;
        _velocity =Vector2.zero;
         _smoothDir = Vector2.zero; 
         if (sr != null && p.sprite != null)sr.sprite = p.sprite;// 贴图也要跟着换，否则外观还是同一种

        if (_col != null)// 碰撞体也要跟着换
        {
        _col.radius = p.colliderRadius;
        _col.offset = p.colliderOffset;
        }
    }

    /// <summary>
    /// 
    public void EnemySteering()//敌人移动
    {
        if (_flowField == null || !_flowField.IsReady || _isArrived) return;
        
        var EnemyCellPos=_flowField._grid.WorldToCell(transform.position);

        if(_flowField._grid.IsEnd(EnemyCellPos.x,EnemyCellPos.y))//判断是否到达终点
        {
            ReachStrongHold();
            return;
        }

        //  原始方向（会跳）
        Vector2 rawDir = _flowField.GetDirection(transform.position);
        //  指数平滑：每帧只朝它靠拢一部分，与帧率无关
        float k = 1f - Mathf.Exp(-dirSmooth * Time.deltaTime);
        _smoothDir = Vector2.Lerp(_smoothDir, rawDir, k);

        //  太短就归零，避免归一化放大噪声
        if (_smoothDir.sqrMagnitude < 1e-6f)
            _smoothDir = Vector2.zero;

        //  期望速度
        Vector2 wantSpeed = _smoothDir.normalized * enemy.maxSpeed*status._slowScale;

        if(wantSpeed.sqrMagnitude<1e-6f) _velocity =Vector2.MoveTowards(_velocity,Vector2.zero,enemy.maxForce*Time.deltaTime);//速度太小就刹车
        else  _velocity += Vector2.ClampMagnitude(wantSpeed - _velocity, enemy.maxForce * Time.deltaTime);//将速度慢慢转换成期望速度

        _velocity = Vector2.ClampMagnitude(_velocity,enemy.maxSpeed);//避免转向力导致加速

        transform.position = new Vector3(transform.position.x +  _velocity.x * Time.deltaTime,transform.position.y +  _velocity.y * Time.deltaTime,transform.position.z);//位移

        if (_velocity.sqrMagnitude > 0.0004f)
        {
            float target = Mathf.Atan2(_velocity.y, _velocity.x) * Mathf.Rad2Deg + enemy.spriteOffset;
            // Atan2(y, x) 算出速度方向的角度（弧度），乘 Rad2Deg 转成度。
            // 加 spriteOffset 是因为贴图默认朝上，而 0° 在数学上是朝右

            _angle = Mathf.MoveTowardsAngle(_angle, target, enemy.turnSpeed * Time.deltaTime);
            // 平滑转向：每帧最多转 turnSpeed*deltaTime 度。
            // 用 MoveTowardsAngle 而不是 Lerp，因为它会正确处理 359°→1° 的跨越

            transform.rotation = Quaternion.Euler(0f, 0f, _angle);
            // 应用到物体旋转（2D 只转 Z 轴）
        }
        // 速度太小时不转，避免静止时来回抖动
    } 
     /// </summary>

    public void TakeDamage(float damage)
    {
        if(_isDead)return ;//已经死亡就直接返回
        currentHp -=damage*status._vulnScale;

        // 闪红反馈
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(HurtFlash());


        if(currentHp<=0) Die();
    }

    public IEnumerator HurtFlash()
    {
    

        sr.color = new Color(1f, 0.45f, 0.45f);;//变色
        yield return new WaitForSeconds(0.05f);
        sr.color =originColor;//恢复颜色
        flashRoutine =null;
    }

    public void Die()
    {
        _isDead =true;
        OnDied?.Invoke();//唤起死亡事件
        Economy.Instance.EconomyAdd(enemy.bounty);  // 敌人死亡，为玩家添加金币
        GameResultManager.Instance.killCount++;
        
        if (WaveManager.Instance != null) WaveManager.Instance.OnEnemyRemoved(this);//通知波次管理器，敌人死亡
        if(enemy.deathVfx!=null)Instantiate(enemy.deathVfx,transform.position,Quaternion.identity);//播放特效
        Destroy(gameObject);//先销毁对象，之后构建对象池
    }

    public void ReachStrongHold()
    {
        _isArrived=true;
        if (WaveManager.Instance != null) WaveManager.Instance.OnEnemyRemoved(this);//通知波次管理器，敌人到达终点
        OnReachedStrongHold?.Invoke();//唤醒到达事件
        Destroy(gameObject);//先销毁对象，之后构建对象池
        return;
    }

}
