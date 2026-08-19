using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class MultiPointTrail : MonoBehaviour
{
    [Header("Trail Points (local space)")]
    public Transform[] points;  // titik di sepanjang bilah — drag dari editor

    [Header("Config")]
    public float duration = 0.3f;
    public int maxSegments = 40;

    [Header("Runtime")]
    public bool emitting = false;

    Mesh mesh;
    MeshFilter mf;
    Queue<PositionSnapshot> snapshots = new Queue<PositionSnapshot>();

    struct PositionSnapshot
    {
        public Vector3[] positions;
        public float time;
    }

    void Awake()
    {
        mf = GetComponent<MeshFilter>();
        mesh = new Mesh();
        mesh.MarkDynamic();
        mf.mesh = mesh;
    }

    void LateUpdate()
    {
        // Buang snapshot lama (expired)
        while (snapshots.Count > 0 && Time.time - snapshots.Peek().time > duration)
            snapshots.Dequeue();

        if (emitting)
        {
            // Record posisi world semua point sekarang
            var snap = new PositionSnapshot
            {
                positions = new Vector3[points.Length],
                time = Time.time
            };
            for (int i = 0; i < points.Length; i++)
                snap.positions[i] = points[i].position;

            snapshots.Enqueue(snap);

            // Limit segment count
            while (snapshots.Count > maxSegments) snapshots.Dequeue();
        }

        RebuildMesh();
    }

    void RebuildMesh()
    {
        mesh.Clear();
        if (snapshots.Count < 2 || points.Length < 2) return;

        int snapCount = snapshots.Count;
        int pointCount = points.Length;

        // Vertices: snapCount × pointCount grid
        var verts = new Vector3[snapCount * pointCount];
        var uvs = new Vector2[snapCount * pointCount];
        var colors = new Color[snapCount * pointCount];

        var snapArr = snapshots.ToArray();
        for (int s = 0; s < snapCount; s++)
        {
            float ageT = s / (float)(snapCount - 1); // 0 = tertua, 1 = terbaru
            for (int p = 0; p < pointCount; p++)
            {
                int idx = s * pointCount + p;
                verts[idx] = snapArr[s].positions[p];
                uvs[idx] = new Vector2(p / (float)(pointCount - 1), ageT);
                colors[idx] = new Color(1, 1, 1, ageT); // fade alpha ke tertua
            }
        }

        // Triangles: 2 per quad, (snapCount-1) × (pointCount-1) quads
        var tris = new List<int>();
        for (int s = 0; s < snapCount - 1; s++)
        {
            for (int p = 0; p < pointCount - 1; p++)
            {
                int bl = s * pointCount + p;
                int br = s * pointCount + p + 1;
                int tl = (s + 1) * pointCount + p;
                int tr = (s + 1) * pointCount + p + 1;

                tris.Add(bl); tris.Add(tl); tris.Add(br);
                tris.Add(br); tris.Add(tl); tris.Add(tr);
            }
        }

        // Karena verts udah dalam world space, matiin transform impact
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        mesh.vertices = verts;
        mesh.triangles = tris.ToArray();
        mesh.uv = uvs;
        mesh.colors = colors;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    public void EnableTrail()
    {
        snapshots.Clear();
        emitting = true;
    }

    public void DisableTrail()
    {
        emitting = false;
    }
}