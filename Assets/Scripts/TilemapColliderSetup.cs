using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class TilemapCompositeColliderSetup : MonoBehaviour
{
    void Awake()
    {
        // Ensure Rigidbody2D (Static) + TilemapCollider2D + CompositeCollider2D
        var rb = GetComponent<Rigidbody2D>();
        if (!rb) {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Static;

        var tmc = GetComponent<TilemapCollider2D>();
        if (!tmc) {
            tmc = gameObject.AddComponent<TilemapCollider2D>();
        }
        tmc.compositeOperation = Collider2D.CompositeOperation.Merge;

        var comp = GetComponent<CompositeCollider2D>();
        if (!comp) {
            comp = gameObject.AddComponent<CompositeCollider2D>();
        }
        comp.geometryType = CompositeCollider2D.GeometryType.Polygons;
        comp.generationType = CompositeCollider2D.GenerationType.Synchronous;

        // If any changes are made, this will ensure the tilemap is synced
        // Performance not too bad because only run on "awake"
        tmc.ProcessTilemapChanges();
    }
}
