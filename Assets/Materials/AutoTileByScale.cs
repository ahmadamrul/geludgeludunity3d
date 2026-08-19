using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshRenderer))]
public class AutoTileByScale : MonoBehaviour
{
    void OnValidate() => Apply();
    void OnEnable() => Apply();
    void Update() { if (!Application.isPlaying) Apply(); }

    void Apply()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr == null) return;

        Material mat = mr.sharedMaterial;
        if (mat == null) return;

        // Force instance biar tiap object independen (editor + playmode)
        if (!mat.name.EndsWith("(Instance)"))
        {
            mat = new Material(mat) { name = mat.name + " (Instance)" };
            mr.sharedMaterial = mat;
        }

        var s = transform.lossyScale;
        float tileX = Mathf.Max(s.x, s.z);
        float tileY = Mathf.Max(s.y, Mathf.Min(s.x, s.z));

        mat.mainTextureScale = new Vector2(tileX, tileY);
    }
}