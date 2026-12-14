using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("参数")]
    public float baseDamage;//基础伤害
    public float firingV;//飞行速度
    public float lifetime;//生命周期
    public string attackEffect;
    public float spriteOffset = 0;
    [Header("附着")]
    public AttachConfig attach;
    [Range(1, 3)] public int attachLevel = 1;  

    [Header("特效")]
    public GameObject hitVfx;//命中特效
    [Header("音效")]
    public AudioClip HitSFX;

    Vector3 dir=Vector3.zero;//飞行方向，默认为零

    Enemy _target;//敌人引用
    bool isHited;//判断是否击中\

    float _angle;

    void Start()
    {   
         float target = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg+spriteOffset;
         _angle = Mathf.MoveTowardsAngle(_angle, target, 360);
        // 用 MoveTowardsAngle 而不是 Lerp，因为它会正确处理 359°→1° 的跨越

        transform.rotation =Quaternion.Euler(0f, 0f, _angle);
    }

    public void Update()
    {
        if (isHited) return; //击中过就直接reutrn
        BeFired();
    }


    public void BeFired()
    {   
        // if (_target != null)//追踪效果
        //     dir = (_target.transform.position - transform.position).normalized;

        transform.position = new Vector3(transform.position.x +  firingV*dir.x * Time.deltaTime,transform.position.y+dir.y *firingV * Time.deltaTime,transform.position.z);//位移
        
    } 

    public void InitBullet(Enemy target)
    {
        _target =target;//敌人引用赋值
        isHited =false;
        dir =(_target.transform.position - transform.position).normalized;//向敌人方向
         Destroy(gameObject, lifetime); //到点自动销毁，防止子弹永远存在
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(isHited)return;// 已经命中过，直接忽略

        Enemy enemy = other.GetComponent<Enemy>();//获取碰撞的敌人的组件
        if(enemy ==null)return;
        enemy.TakeDamage(baseDamage);//敌人扣血

        if(attach.type!=AttachType.None)
        {
            var status = enemy.GetComponent<EnemyStatus>();
            status.Apply(attach, attachLevel);//把附着给敌人
        }


        isHited =true;
        if(hitVfx !=null)Instantiate(hitVfx, transform.position, Quaternion.identity);
        // 在子弹当前位置生成一个独立的特效物体;
        AudioManager.Instance.PlaySFX(HitSFX);
        Destroy(gameObject); //销毁自己，先销毁，后使用对象池，减少性能消耗

    }

}
