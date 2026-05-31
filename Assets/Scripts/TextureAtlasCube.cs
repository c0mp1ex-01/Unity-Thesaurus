using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TextureAtlasCube : MonoBehaviour
{
    [Header("Assign which cell (0–5) appears on each face")]
    // Cell layout (left to right, top to bottom):
    //  [0][1][2]  ← top row
    //  [3][4][5]  ← bottom row
    [Range(0,5)] public int front  = 0;
    [Range(0,5)] public int back   = 1;
    [Range(0,5)] public int left   = 2;
    [Range(0,5)] public int right  = 3;
    [Range(0,5)] public int top    = 4;
    [Range(0,5)] public int bottom = 5;

    void Awake()
    {
        GetComponent<MeshFilter>().mesh = BuildMesh();
    }

    Mesh BuildMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "AtlasCube";

        Vector3[] vertices = new Vector3[24];
        Vector2[] uvs      = new Vector2[24];
        int[]     tris     = new int[36];

        // Each entry: 4 corners of the face + which atlas cell to use
        (Vector3[] corners, int cell)[] faces =
        {
            // Front (+Z)
            (new[]{ new Vector3(-0.5f,-0.5f, 0.5f), new Vector3( 0.5f,-0.5f, 0.5f),
                    new Vector3( 0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f, 0.5f) }, front),
            // Back (-Z)
            (new[]{ new Vector3( 0.5f,-0.5f,-0.5f), new Vector3(-0.5f,-0.5f,-0.5f),
                    new Vector3(-0.5f, 0.5f,-0.5f), new Vector3( 0.5f, 0.5f,-0.5f) }, back),
            // Left (-X)
            (new[]{ new Vector3(-0.5f,-0.5f,-0.5f), new Vector3(-0.5f,-0.5f, 0.5f),
                    new Vector3(-0.5f, 0.5f, 0.5f), new Vector3(-0.5f, 0.5f,-0.5f) }, left),
            // Right (+X)
            (new[]{ new Vector3( 0.5f,-0.5f, 0.5f), new Vector3( 0.5f,-0.5f,-0.5f),
                    new Vector3( 0.5f, 0.5f,-0.5f), new Vector3( 0.5f, 0.5f, 0.5f) }, right),
            // Top (+Y)
            (new[]{ new Vector3(-0.5f, 0.5f, 0.5f), new Vector3( 0.5f, 0.5f, 0.5f),
                    new Vector3( 0.5f, 0.5f,-0.5f), new Vector3(-0.5f, 0.5f,-0.5f) }, top),
            // Bottom (-Y)
            (new[]{ new Vector3(-0.5f,-0.5f,-0.5f), new Vector3( 0.5f,-0.5f,-0.5f),
                    new Vector3( 0.5f,-0.5f, 0.5f), new Vector3(-0.5f,-0.5f, 0.5f) }, bottom),
        };

        for (int f = 0; f < 6; f++)
        {
            int vBase = f * 4;
            int tBase = f * 6;

            for (int v = 0; v < 4; v++)
                vertices[vBase + v] = faces[f].corners[v];

            Vector2[] cellUVs = GetCellUVs(faces[f].cell);
            for (int v = 0; v < 4; v++)
                uvs[vBase + v] = cellUVs[v];

            tris[tBase + 0] = vBase;     tris[tBase + 1] = vBase + 1; tris[tBase + 2] = vBase + 2;
            tris[tBase + 3] = vBase;     tris[tBase + 4] = vBase + 2; tris[tBase + 5] = vBase + 3;
        }

        mesh.vertices  = vertices;
        mesh.uv        = uvs;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        return mesh;
    }

    Vector2[] GetCellUVs(int cell)
    {
        int col = cell % 3;
        int row = 1 - (cell / 3); // flip so cell 0 = top-left

        float uMin = col / 3f;
        float uMax = (col + 1) / 3f;
        float vMin = row / 2f;
        float vMax = (row + 1) / 2f;

        return new Vector2[]
        {
            new Vector2(uMin, vMin),
            new Vector2(uMax, vMin),
            new Vector2(uMax, vMax),
            new Vector2(uMin, vMax),
        };
    }
}