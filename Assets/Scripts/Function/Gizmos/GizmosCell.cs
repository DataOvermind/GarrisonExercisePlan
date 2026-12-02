
///暂时停用


using UnityEngine;

public class GizmosCell : MonoBehaviour
{   PosChange poschange ;
    public Vector2Int gridSize = new Vector2Int(10, 10);  // 格子数量，仅用于 Gizmos 绘制

    public Vector3Int mouseCell ;
    public Vector3  mouseWorld ;

    void Awake()
    {
        poschange = GetComponent<PosChange>();
    }

    void Update()
    {    
        mouseWorld = poschange.cam.ScreenToWorldPoint(poschange.screenPos);
        mouseCell =poschange.WorldToCell(mouseWorld);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1,1,1,0.25f);

        //绘制网格
        for(int x =0;x<=gridSize.x;x++)
        {
            Vector3 a =new Vector3 (poschange.gridOrigin.x+x*poschange.cellSize.x,poschange.gridOrigin.y,0);
            Vector3 b =new Vector3 (a.x,poschange.gridOrigin.y+gridSize.y*poschange.cellSize.y,0);
            Gizmos.DrawLine(a,b);
        }

        for(int x =0;x<=gridSize.y;x++)
        {
            Vector3 a =new Vector3 (poschange.gridOrigin.x,x*poschange.cellSize.y+poschange.gridOrigin.y,0);
            Vector3 b =new Vector3 (poschange.gridOrigin.x+gridSize.x*poschange.cellSize.x,a.y,0);
            Gizmos.DrawLine(a,b);
        }

        //高亮所选格
        Vector3 mousePos =poschange.CellToWorldCenter(mouseCell);
        Gizmos.color =Color.green;
        Gizmos.DrawWireCube(mousePos, new Vector3(poschange.cellSize.x, poschange.cellSize.y, 0.01f));

        //高亮鼠标
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(mouseWorld, 0.08f);
        

    }
   


}
