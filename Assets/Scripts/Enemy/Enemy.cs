using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// 敌人移动：流场给方向，Steering 给速度
/// </summary>
public class Enemy : MonoBehaviour, IPoolable
{  
    public AudioClip ReachStrongHoldSFX;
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
    public bool IsAlive=> !_isDead && !_isArrived && gameObject.activeInHierarchy;

    float _abilityCooldown;//技能冷却计时
    Coroutine PlaySpinTower;
    bool isStrong  =false;
    float StrongTime ;


    void Awake()
    {   
        
        sr =GetComponent<SpriteRenderer>();//取渲染器
        if(sr != null)originColor =sr.color;
        _col = GetComponent<CircleCollider2D>(); 
        status =GetComponent<EnemyStatus>();

    }

    void Update()
    {   
        if (_abilityCooldown > 0f) _abilityCooldown -= Time.deltaTime;
        if (isStrong) StrongTime -= Time.deltaTime;
        if(StrongTime<=0f)
        {
            isStrong =false;
            StrongTime =enemy.strongTime;
        }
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
         StrongTime =enemy.strongTime;
         if (sr != null && p.sprite != null)sr.sprite = p.sprite;// 贴图也要跟着换，否则外观还是同一种

        if (_col != null)// 碰撞体也要跟着换
        {
        _col.radius = p.colliderRadius;
        _col.offset = p.colliderOffset;
        }

        _angle = 0f;                                         // 朝向角复位
        transform.rotation = Quaternion.identity;            // 旋转复位

        if (sr != null) sr.color = originColor;              // 颜色复位（防止残留闪红）
        if (flashRoutine != null)                            // 有协程在跑
        {
            StopCoroutine(flashRoutine);                     //   停掉
            flashRoutine = null;                             //   清句柄
        }

        status.ResetStatus();//清空附着
        _abilityCooldown = 0f;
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
        if(_isDead||isStrong)return ;//已经死亡就直接返回
        currentHp -=damage*status._vulnScale;

        // 特殊能力：受击时让范围内的塔旋转
        if (enemy != null && enemy.ability == EnemyAbility.SpinTowers)
        {
            TrySpinTowers();
            isStrong =true;
        }
        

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
        
        ReleaseToPool();//回收
    }

    public void ReachStrongHold()
    {
        AudioManager.Instance.PlaySFX(ReachStrongHoldSFX,1f,1f);
        _isArrived=true;
        if (WaveManager.Instance != null) WaveManager.Instance.OnEnemyRemoved(this);//通知波次管理器，敌人到达终点
        OnReachedStrongHold?.Invoke();//唤醒到达事件
        ReleaseToPool();//回收
        return;
    }

    public void ReleaseToPool()
    {
        var po = GetComponent<PooledObject>();// 取池标记
        if (po != null && PoolManager.Instance != null)
            PoolManager.Instance.Despawn(po);//   回收
        else
            Destroy(gameObject); //   没池就销毁
    }


     public void OnSpawned()   { } 
     public void OnDeSpawned()
    {
        _flowField = null;
        _velocity = Vector2.zero;
        _smoothDir = Vector2.zero;
        if (PlaySpinTower != null)
        {
            StopCoroutine(PlaySpinTower);
            PlaySpinTower = null;
        }
        var line = GetComponent<LineRenderer>();
        if (line != null) line.enabled = false;
    }

    //-------------技能--------------------
    void TrySpinTowers()
    {
        if (_abilityCooldown > 0f) return;                 // 还在冷却
        _abilityCooldown = enemy.abilityCooldown;          // 起冷却



        if (enemy.abilitySFX != null)
        AudioManager.Instance.PlaySFX(enemy.abilitySFX, 1f, 0f);

        // 找范围内的所有碰撞体
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, enemy.abilityRadius);

        //播放特效
        StartCoroutine(PlaySpinTowerTX());

        foreach (var h in hits)
        {
            var tower = h.GetComponent<Tower>();           // 是塔吗
            if (tower != null)
                tower.ApplySpin(enemy.abilityDuration);    // 让它转
        }
    }

    public bool TryReflect(Bullet bullet)
    {
        if(enemy ==null)return false;
        if(enemy.ability!=EnemyAbility.ReflectPhysics)return false;
        if (bullet.attach.type != AttachType.None) return false;// 不是物理弹
        
        return true;
    }

    public IEnumerator PlaySpinTowerTX()
    {   
        LineRenderer line ;
        line = GetComponent<LineRenderer>();
        if(line ==null) line = this.AddComponent<LineRenderer>();


        int segments = 96;      // 段数：越高越圆
        float width = 0.1f;     // 线宽（世界单位）

        Color normalColor  = new Color(0.2f, 1f, 0.6f, 0.8f);
        
        line.useWorldSpace   = true;                       // 忽略物体缩放
        line.loop            = true;                       // 首尾相连
        line.alignment       = LineAlignment.View;         //始终面向相机，线宽均匀
        line.textureMode     = LineTextureMode.Stretch;
        line.numCapVertices  = 0;                          // 端点圆角
        line.numCornerVertices = 2;                        // 拐角圆角
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows  = false;
        line.enabled = true;

        // 每次调用都重设，防止 Inspector 里的值把它改坏
        line.widthMultiplier = width;
        line.positionCount   = segments;

        float z = transform.position.z;                    // 统一 z，保证在 2D 平面

        Vector3 center = transform.position;// 扩散中心固定
        for(float r =0;r<enemy.abilityRadius;r+=Time.deltaTime*10)
        {   
            for (int i = 0; i < segments; i++)
            {
                float a = (float)i / segments * Mathf.PI * 2f; // 0 ~ 2π，均分
                line.SetPosition(i, new Vector3(center.x + Mathf.Cos(a) * r,center.y + Mathf.Sin(a) *r,z));
            }
            Color c =normalColor;
            line.startColor = c;
            line.endColor   = c;

            yield return null;
        }

        line.enabled = false; 



        
    }
}
