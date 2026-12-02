using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerPatrolState : TowerBaseState
{
    public override void OnEnter(Tower tower)
    {
       currentTower =tower;
    }

    public override void LogicUpdate()
    {
      if (currentTower.FindTarget() != null)   // 范围里出现了敌人
        {
            currentTower.SwitchState(TowerState.Attack);   // 切到攻击状态
        }
    }

     public override void PhysicsUpdate()
    {
        
    }
    public override void OnExit()
    {
        
    }

   

}


