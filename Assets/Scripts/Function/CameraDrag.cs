using UnityEngine;

public enum DragButton { Left = 0, Right = 1, Middle = 2 }

public class CameraDrag : MonoBehaviour
{
    public static CameraDrag Instance;

    [Header("引用")]
    public Camera cam;

    [Header("拖动")]
    public DragButton dragButton = DragButton.Right;
    public float threshold = 6f;          // 像素，超过才算拖
    public bool clampToMap = false;
    public Vector2 minBounds = new Vector2(-20, -20);
    public Vector2 maxBounds = new Vector2(20, 20);

    [Header("缩放")]
    public float minSize = 3f;            // 最近
    public float maxSize = 14f;           // 最远
    public float zoomFactor = 0.9f;       // 每格滚轮缩放倍率（<1 表示向内）
    public float zoomSmooth = 10f;        // 缩放平滑速度，越大越快

    public bool IsDragging { get; private set; }
    public bool JustDragged { get; private set; }

    Vector3 _startScreen;
    Vector3 _startCamPos;
    bool _pressed;
    float _targetSize;

    int Btn => (int)dragButton;

    void Awake()
    {
        Instance = this;
        if (cam == null) cam = Camera.main;
        _targetSize = cam.orthographicSize;
    }

    // ★ 关键：相机移动放到 LateUpdate
    void LateUpdate()
    {
        HandleDrag();
        HandleZoom();
    }

    void HandleDrag()
    {
        if (Input.GetMouseButtonDown(Btn))
        {
            _pressed = true;
            IsDragging = false;
            JustDragged = false;
            _startScreen = Input.mousePosition;
            _startCamPos = transform.position;
        }

        if (Input.GetMouseButtonUp(Btn))
        {
            _pressed = false;
            IsDragging = false;
        }

        if (!_pressed) return;

        Vector3 cur = Input.mousePosition;

        if (!IsDragging && (cur - _startScreen).magnitude >= threshold)
            IsDragging = true;

        if (!IsDragging) return;

        JustDragged = true;

        Vector3 pos = _startCamPos + (ScreenToWorld(_startScreen) - ScreenToWorld(cur));
        pos.z = _startCamPos.z;

        if (clampToMap)
        {
            pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
            pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
        }

        transform.position = pos;      // 1:1 硬跟随，拖动最跟手
    }

    void HandleZoom()
    {
        if (cam == null || !cam.orthographic) return;

        // ① 滚轮改目标尺寸
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
            _targetSize = Mathf.Clamp(_targetSize * Mathf.Pow(zoomFactor, scroll), minSize, maxSize);

        // ② 已经到位就不动
        if (Mathf.Abs(cam.orthographicSize - _targetSize) < 0.0005f) return;

        // ③ 以"鼠标下的世界点"为锚，缩放时它不动
        Vector3 before = ScreenToWorld(Input.mousePosition);

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize, _targetSize, 1f - Mathf.Exp(-zoomSmooth * Time.deltaTime));

        Vector3 after = ScreenToWorld(Input.mousePosition);
        transform.position += before - after;      // 补偿，让鼠标下的点留在原地
    }

    Vector3 ScreenToWorld(Vector3 screen)
    {
        screen.z = -cam.transform.position.z;
        return cam.ScreenToWorldPoint(screen);
    }
}