using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class InfiniteMapGenerator : MonoBehaviour
{
    public Tilemap tilemap;
    public TileBase groundTile;
    public Transform virtualCameraTransform;

    [Header("Cài đặt tầm nhìn")]
    public int viewDistanceX = 20; 
    public int viewDistanceY = 15; // Khoảng cách vẽ thêm phía trên/dưới
    public int cleanupBuffer = 10;

    // Dùng Vector2Int để lưu cả tọa độ X và Y đã vẽ
    private HashSet<Vector2Int> activeTiles = new HashSet<Vector2Int>();

    void Update()
    {
        if (virtualCameraTransform == null) return;

        // Lấy tọa độ trung tâm của Virtual Camera
        int camX = Mathf.FloorToInt(virtualCameraTransform.position.x);
        int camY = Mathf.FloorToInt(virtualCameraTransform.position.y);

        // 1. VẼ THÊM: Quét cả vùng X và Y xung quanh Camera
        for (int x = camX - viewDistanceX; x <= camX + viewDistanceX; x++)
        {
            for (int y = camY - viewDistanceY; y <= camY + viewDistanceY; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!activeTiles.Contains(pos))
                {
                    tilemap.SetTile((Vector3Int)pos, groundTile);
                    activeTiles.Add(pos);
                }
            }
        }

        // 2. XÓA THỪA: Dọn dẹp dựa trên khoảng cách Euclid hoặc khoảng cách trục
        List<Vector2Int> toRemove = new List<Vector2Int>();
        foreach (Vector2Int pos in activeTiles)
        {
            // Nếu Tile nằm quá xa Camera theo bất kỳ hướng nào
            if (Mathf.Abs(pos.x - camX) > viewDistanceX + cleanupBuffer || 
                Mathf.Abs(pos.y - camY) > viewDistanceY + cleanupBuffer)
            {
                tilemap.SetTile((Vector3Int)pos, null);
                toRemove.Add(pos);
            }
        }

        foreach (Vector2Int pos in toRemove)
        {
            activeTiles.Remove(pos);
        }
    }
}