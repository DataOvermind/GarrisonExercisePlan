using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>管理敌人身上的所有附着</summary>
public class EnemyStatus : MonoBehaviour
{
    class Entry
    {
        public AttachType type;
        public float value;//附着层数
        public float remainTime;//附着剩余时间
    }

    //readonly Dictionary<AttachType,Entry> _active = new Dictionary<AttachType, Entry>();

    Entry currentAttach;

    public float _slowScale =1;//移速倍率
    public float _vulnScale =1;//受伤倍率
    float _burnAccum;//燃烧伤害累加器

    Enemy _enemy;//缓存enemy，避免多次GetCompent


    void Awake()
    {
        currentAttach = new Entry();
        currentAttach.type =AttachType.None;
        _enemy =GetComponent<Enemy>();
        
    }

    void Update()
    {
        if(currentAttach.type ==AttachType.None)//无附着
        {
            _slowScale =1;
            _vulnScale =1;
        }

        currentAttach.remainTime -=Time.deltaTime;//附着持续时间减少

        if(currentAttach.remainTime<=0f)
        {
            currentAttach.type=AttachType.None;
            return;
        }

        

        if (currentAttach.type == AttachType.Fire) TickBurn(currentAttach.value);// 燃烧：每一帧结算持续伤害
        if (currentAttach.type == AttachType.Frost)TickSlow(currentAttach.value);
        if (currentAttach.type == AttachType.Electricity)TickVuln(currentAttach.value);
        
    }



    public void Apply(AttachConfig cfg ,int level)//被施加附着
    {
        if (cfg.type == AttachType.None) return;     // 附着为"无" ， 跳过
        AttachLevel data = cfg.Get(level);

        if(currentAttach.type==AttachType.None)
        {
            currentAttach.type =cfg.type;
            currentAttach.value =data.value;
            currentAttach.remainTime = data.duration;
            return;
        }

        if(cfg.type == currentAttach.type)
        {
            //已有同类附着
            if(data.value>currentAttach.value)
            {
                currentAttach.value =data.value;//替换为相同类型的更高级附着
            }
            currentAttach.remainTime = Mathf.Max(currentAttach.remainTime,data.duration);//重置附着持续时间
            Debug.Log($"施加了{level}级{currentAttach.type.ToString()}附着");
        }
        else
        {
            //不同类附着

            currentAttach.type = AttachType.None;//消除原有附着
            TickRefact(currentAttach,cfg);//触发反应

        }

    }

    void TickBurn(float level)
    {   
        float dps =0;
        switch(level)
        {
            case 1: dps =1f;break;
            case 2: dps =5;break;
            case 3: dps =10f;break;
        }

        _burnAccum +=dps*Time.deltaTime;
        if(_burnAccum>=1)
        {
            _burnAccum -=1;
            _enemy.TakeDamage(1);
        }
    }

    void TickSlow(float level)
    {
        switch(level)
        {
            case 1: _slowScale =0.6f;break;
            case 2: _slowScale =0.3f;break;
            case 3: _slowScale =0.05f;break;
        }
    }

    void TickVuln(float level)
    {
        switch(level)
        {
            case 1: _vulnScale =1.5f;break;
            case 2: _vulnScale =2f;break;
            case 3: _vulnScale =4f;break;
        }
    }

    void TickRefact(Entry e,AttachConfig cfg)
    {
        
    }

    public void ResetStatus()// 敌人从池里复用时调用
    {
        currentAttach.type = AttachType.None;// 附着类型清空
        currentAttach.value = 0f;// 强度清零
        currentAttach.remainTime = 0f;// 剩余时间清零

        _slowScale = 1f;// 减速倍率复位
        _vulnScale = 1f;// 易伤倍率复位
        _burnAccum = 0f;// 燃烧累加器复位
    }


}
