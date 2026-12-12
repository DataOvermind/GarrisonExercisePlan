using UnityEngine;

public class FXAutoDestroy : MonoBehaviour
{
    /// <summary>由 Animation Event 在最后一帧调用</summary>
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}