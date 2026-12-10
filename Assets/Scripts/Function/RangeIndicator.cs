using UnityEngine;

/// <summary>在世界坐标画圆形范围线</summary>
public class RangeIndicator : MonoBehaviour
{
    public static RangeIndicator Instance;

    [Header("线条")]
    public LineRenderer line;
    [Range(24, 160)] public int segments = 96;      // 段数：越高越圆
    public float width = 0.06f;                     // 线宽（世界单位）

    [Header("颜色")]
    public Color normalColor  = new Color(0.2f, 1f, 0.6f, 0.8f);
    public Color blockedColor = new Color(1f, 0.3f, 0.3f, 0.8f);

    void Awake()
    {
        Instance = this;

        if (line == null) line = GetComponent<LineRenderer>();

        if (line == null)
        {
            Debug.LogError("[Range] 没有 LineRenderer 组件", this);
            enabled = false;
            return;
        }

        ApplyLineSettings();
        Hide();
    }

    /// <summary>把所有会影响形状的设置强制写一遍</summary>
    void ApplyLineSettings()
    {
        line.useWorldSpace   = true;                       // ★ 关键：忽略物体缩放
        line.loop            = true;                       // ★ 关键：首尾相连
        line.alignment       = LineAlignment.View;          // ★ 关键：始终面向相机，线宽均匀
        line.textureMode     = LineTextureMode.Stretch;
        line.numCapVertices  = 0;                          // 端点圆角
        line.numCornerVertices = 2;                        // 拐角圆角
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows  = false;
    }

    /// <summary>显示圆</summary>
    public void Show(Vector3 center, float radius, bool blocked = false)
    {
        if (line == null || radius <= 0f) return;

        line.enabled = true;

        // 每次调用都重设，防止 Inspector 里的值把它改坏
        line.widthMultiplier = width;
        line.positionCount   = segments;

        float z = transform.position.z;                    // 统一 z，保证在 2D 平面

        for (int i = 0; i < segments; i++)
        {
            float a = (float)i / segments * Mathf.PI * 2f; // 0 ~ 2π，均分
            line.SetPosition(i, new Vector3(
                center.x + Mathf.Cos(a) * radius,
                center.y + Mathf.Sin(a) * radius,
                z));
        }

        Color c = blocked ? blockedColor : normalColor;
        line.startColor = c;
        line.endColor   = c;
    }

    public void Hide()
    {
        if (line != null) line.enabled = false;
    }
}