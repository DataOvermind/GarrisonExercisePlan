using UnityEngine;

public class EnemySpawnTest : MonoBehaviour
{
    [Header("引用")]
    public FlowFieldManager flow;
    public MapGrid grid;
    public Camera cam;
    public GameObject enemyPrefab;
    public EnemyParameter enemy; 

    [Header("生成限制")]
    public float cooldown = 0.5f;     // 两次生成的最小间隔（秒）
    float _nextSpawnTime;             // 下一次允许生成的时间点

    void Update()
    {
        // ① 冷却中，直接返回（放在最前面，省掉后面所有计算）
        if (Time.time < _nextSpawnTime) return;

        // ② 没有点击 / 没拖引用，也不生成
        if (!Input.GetMouseButtonDown(0) || flow == null) return;

        // ③ 预约下一次生成的时间
        _nextSpawnTime = Time.time + cooldown;

        // ④ 屏幕 → 世界 → 格子 → 格心
        Vector3 sp = Input.mousePosition;
        sp.z = -cam.transform.position.z;
        Vector3 wp = cam.ScreenToWorldPoint(sp);

        Vector2Int cell = grid.WorldToCell(wp);
        Vector3 pos = grid.CellCenterToWorld(cell.x, cell.y);
        pos.z = 0f;

        // ⑤ 生成并注入流场
        var go = Instantiate(enemyPrefab, pos, Quaternion.identity);
        go.GetComponent<Enemy>().InitandSetField(flow.Field,enemy);
    }
}