using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerAttackState : TowerBaseState
{
    Enemy _target;
    
    
    public override void OnEnter(Tower tower)
    {
      currentTower = tower;                     // 保存塔引用
      _target = tower.FindTarget();             // 进入攻击状态时索敌一次
    }

    public override void LogicUpdate()
    {
            // 只有目标死了 / 出范围，才重新索敌
        if (_target == null || !currentTower.InRange(_target.transform.position)||!_target.IsAlive)
        {
            _target = currentTower.FindTarget();

            if (_target == null)
            {
                currentTower.SwitchState(TowerState.Patrol);
                return;
            }
        }

        currentTower.FaceTarget(_target.transform.position);

        if(!currentTower.InCoolDown())
        {
            currentTower.Fire(_target);// 在范围内就开火 
            currentTower.fireCooldownTime=currentTower.fireGap; 
        }
        else
        {
            currentTower.fireCooldownTime -=Time.deltaTime;
        }
                      
    }

    public override void PhysicsUpdate()
    {
        
    }

    public override void OnExit()
    {
        _target = null; 
    }
}

   

  
