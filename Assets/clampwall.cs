using UnityEngine;
using UnityEngine.Tilemaps;

public class ClampToTilemap : MonoBehaviour
{
    public Tilemap tilemap;          
    public float padding = 0.3f;     
    private Vector3 min;
    private Vector3 max;

    void Start()
    {
        Bounds b = tilemap.localBounds;
        min = tilemap.transform.TransformPoint(b.min);
        max = tilemap.transform.TransformPoint(b.max);
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + padding, max.x - padding);
        pos.y = Mathf.Clamp(pos.y, min.y + padding, max.y - padding);
        transform.position = pos;
    }
}