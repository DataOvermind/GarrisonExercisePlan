using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPoolable
{
    public void OnSpawned();//取出

    public void OnDeSpawned();//放回
}

public class PooledObject : MonoBehaviour
{
    public GameObject sourcePrefab;
    
    public void Release()//回收自己
    {
        if(PoolManager.Instance !=null) PoolManager.Instance.Despawn(this);
        else Destroy(gameObject);
    }
}
