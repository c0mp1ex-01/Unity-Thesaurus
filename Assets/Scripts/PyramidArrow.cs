using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PyramidArrow : MonoBehaviour
{
    void Awake()
    {
        GetComponent<MeshFilter>().mesh = BuildPyramid();
    }

    Mesh BuildPyramid()
    {
        Mesh mesh = new Mesh();
        mesh.name = "SquarePyramid";

        // Tip points in +Z (forward) so IndicatorArrow rotation works correctly
        Vector3 apex = new Vector3( 0.0f,  0.0f,  0.5f);
        Vector3 bl   = new Vector3(-0.5f, -0.5f, -0.5f); // base bottom-left
        Vector3 br   = new Vector3( 0.5f, -0.5f, -0.5f); // base bottom-right
        Vector3 tr   = new Vector3( 0.5f,  0.5f, -0.5f); // base top-right
        Vector3 tl   = new Vector3(-0.5f,  0.5f, -0.5f); // base top-left

        mesh.vertices = new Vector3[]
        {
            apex, bl, br,   // bottom face
            apex, br, tr,   // right face
            apex, tr, tl,   // top face
            apex, tl, bl,   // left face
            bl, tl, tr, br, // base (4 vertices)
        };

        mesh.triangles = new int[]
        {
            0,  1,  2,  // bottom face
            3,  4,  5,  // right face
            6,  7,  8,  // top face
            9,  10, 11, // left face
            12, 13, 14, // base triangle 1
            12, 14, 15, // base triangle 2
        };

        mesh.uv = new Vector2[]
        {
            // Side faces - tip at top-center, base corners at bottom
            new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), // bottom
            new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), // right
            new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), // top
            new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), // left
            // Base
            new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f),
        };

        mesh.RecalculateNormals();
        return mesh;
    }
}