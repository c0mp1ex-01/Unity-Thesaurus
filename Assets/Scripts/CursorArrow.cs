using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteInEditMode]
public class CursorArrow : MonoBehaviour
{
    [Range(0.1f, 2f)] public float size = 1f;
    [Range(0f, 1f)] public float indent = 1/3f;

    void Awake() => Rebuild();
    void OnValidate() => Rebuild();

    void Rebuild()
    {
        var mf = GetComponent<MeshFilter>();
        if (mf != null) mf.mesh = BuildMesh();
    }

    Mesh BuildMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "CursorArrow";

        float halfW = 0.4f * size;
        float tipZ = 0.5f * size;  // front
        float baseZ = -0.5f * size;  // back
        float midZ = Mathf.Lerp(baseZ, tipZ, indent);

        Vector3 tip = new Vector3(0f, 0f, tipZ);
        Vector3 left = new Vector3(-halfW, 0f, baseZ);
        Vector3 mid = new Vector3(0f, 0f, midZ);
        Vector3 right = new Vector3(halfW, 0f, baseZ);

        mesh.vertices = new Vector3[]
        {
        tip, left, mid, right,
        tip, left, mid, right,
        };

        mesh.normals = new Vector3[]
        {
        Vector3.up,   Vector3.up,   Vector3.up,   Vector3.up,
        Vector3.down, Vector3.down, Vector3.down, Vector3.down,
        };

        mesh.triangles = new int[]
        {
        0, 1, 2,  0, 2, 3,  // top
        4, 6, 5,  4, 7, 6,  // bottom
        };

        mesh.uv = new Vector2[]
        {
        new Vector2(0.5f, 1f), new Vector2(0f, 0f),
        new Vector2(0.5f, indent), new Vector2(1f, 0f),
        new Vector2(0.5f, 1f), new Vector2(0f, 0f),
        new Vector2(0.5f, indent), new Vector2(1f, 0f),
        };

        return mesh;
    }
}