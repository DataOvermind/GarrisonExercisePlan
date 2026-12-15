using UnityEngine;

public class FXAutoDestroy : MonoBehaviour, IPoolable   
{
    /// <summary>由 Animation Event 在最后一帧调用</summary>
    public void DestroySelf() // 动画播完时被调用
    {
        var po = GetComponent<PooledObject>(); // 取池标记
        if (po != null && PoolManager.Instance != null)
            PoolManager.Instance.Despawn(po); // 放回池
        else
            Destroy(gameObject);  //没池就销毁
    }

    public void OnSpawned()// 从池里取出时
    {
        var anim = GetComponent<Animator>(); // 取动画组件
        if (anim != null) anim.Play(0, 0, 0f); //   ★ 从头播第 0 层第 0 个状
    }

    public void OnDeSpawned() { }
}