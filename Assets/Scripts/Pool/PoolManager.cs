using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    readonly Dictionary<GameObject,Stack<GameObject>> _pools =new Dictionary<GameObject, Stack<GameObject>>();

    void Awake()
    {   
        if (Instance != null && Instance != this)   // 已经有一个常驻的了
        {
            Destroy(gameObject); // 销毁新的
            return;
        }
        Instance =this;
        DontDestroyOnLoad(gameObject);//跨场景常驻
    }

    void Start()
    {
        
    }

    GameObject Create(GameObject prefab)
    {
        if(!_pools.ContainsKey(prefab))//首次创建就专门开新栈
        {
            _pools[prefab]=new Stack<GameObject>();
        }

        var go = Instantiate(prefab,transform);

        var po =go.GetComponent<PooledObject>();
        if (po == null) po = go.AddComponent<PooledObject>();// 没有就自动加上

        po.sourcePrefab = prefab;
        return go;
    }

    /// <summary>取出一个对象</summary>
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null; //传空直接返回

        if (!_pools.TryGetValue(prefab, out var stack))  // 字典里没有这个 Prefab 的栈
        {
            stack = new Stack<GameObject>();//   建一个空栈
            _pools[prefab] = stack;//   并登记
        }

        GameObject go = null; // 准备取出

        while (stack.Count > 0)// 池里可能存着“已被外部销毁”的对象
        {
            var candidate = stack.Pop(); //   弹出一个
            if (candidate != null) { go = candidate; break;}// 还有效就采用，否则丢弃继续弹
        }

        if (go == null) go = Create(prefab);// 池里没货, 新建一个

        go.transform.SetPositionAndRotation(position, rotation);// 放到目标位置和朝向
        go.SetActive(true);// 激活（激活后 Start 不会重跑，靠 IPoolable 重置）

        foreach (var p in go.GetComponents<IPoolable>()) // 找出所有实现接口的组件
            p.OnSpawned();//逐个重置状态

        return go;                                        // 交给调用方
    }

    public void Despawn(PooledObject po)
    {
        var go = po.gameObject;
        if (!go.activeSelf) return;

        foreach (var p in go.GetComponents<IPoolable>())  p.OnDeSpawned();//   在这里停协程、清引用

        go.SetActive(false);                             // 失活
        go.transform.SetParent(transform, false);        // 挂回池物体下（false,不改局部坐标）

        if (po.sourcePrefab != null) // 知道来源 Prefab
        {
            if (!_pools.TryGetValue(po.sourcePrefab, out var stack))
            {
                stack = new Stack<GameObject>();//   没栈就建
                _pools[po.sourcePrefab] = stack;
            }
            stack.Push(go); // 压回空闲栈
        }
        else
        {
            Destroy(go); // 不知道来源 ,销毁
        }
    }
    
    public void ClearAll()
    {   
        Enemy[] remainingEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in remainingEnemies)
        {
            WaveManager.Instance.OnEnemyRemoved(enemy);
            enemy.ReleaseToPool(); 
        }
        foreach(var stack in _pools.Values)
        {
            while(stack.Count>0)
            {
                var go = stack.Pop();
                if(go !=null)Destroy(go);
            }
        }
        _pools.Clear();
    }
}
