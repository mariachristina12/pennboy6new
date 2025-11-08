using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class CameraStartAnchor : MonoBehaviour
{
    // Assign your "Tilemap (Walls)" here in the Inspector
    public Tilemap target;

    // Extra space around the map (in world units)
    public float padding = 0.5f;

    void LateUpdate()
    {
        // Run once, after everything else (e.g., your builder) has placed tiles
        Fit();
        enabled = false;
    }

    void Fit()
    {
        if (target == null) {
            // Best-effort auto-find if you forgot to assign
            var grid = FindFirstObjectByType<Grid>();
            if (grid != null) target = grid.GetComponentInChildren<Tilemap>();
            if (target == null) return;
        }

        var cam = GetComponent<Camera>();
        if (cam == null || !cam.orthographic) return;

        // Bounds of placed tiles (in the tilemap's local space)
        Bounds b = target.localBounds;

        // Center the camera on the tilemap, keeping it at z=-10
        Vector3 centerWorld = target.transform.TransformPoint(b.center);
        cam.transform.position = new Vector3(centerWorld.x, centerWorld.y, -10);

        // Compute orthographic size so the whole map fits on screen
        float aspect = (float)Screen.width / (float)Screen.height;
        float halfHeight = b.size.y * 0.5f + padding;
        float halfWidth  = (b.size.x * 0.5f) / aspect + padding;
        cam.orthographicSize = (halfHeight > halfWidth) ? halfHeight : halfWidth;
    }
}
