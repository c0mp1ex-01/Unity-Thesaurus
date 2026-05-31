using UnityEngine;
using UnityEditor;

public class MazeDiagnostic
{
    [MenuItem("Tools/Diagnose Maze Alignment")]
    static void Diagnose()
    {
        Debug.Log("========== MAZE ALIGNMENT DIAGNOSTIC ==========");

        // --- Find wall parents ---
        string[] parentNames = { "Murs Indestructibles", "Murs Destructibles" };
        foreach (string parentName in parentNames)
        {
            GameObject parent = GameObject.Find(parentName);
            if (parent == null) continue;

            Transform[] children = parent.GetComponentsInChildren<Transform>(true);
            Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            int reported = 0;
            foreach (Transform child in children)
            {
                if (child == parent.transform) continue;

                Vector3 p = child.position;
                if (p.x < min.x) min.x = p.x;
                if (p.y < min.y) min.y = p.y;
                if (p.z < min.z) min.z = p.z;
                if (p.x > max.x) max.x = p.x;
                if (p.y > max.y) max.y = p.y;
                if (p.z > max.z) max.z = p.z;

                if (reported < 5)
                {
                    Debug.Log($"[{parentName}] '{child.name}' position: {p}");
                    reported++;
                }
            }

            Debug.Log($"[{parentName}] Total children: {children.Length - 1}");
            Debug.Log($"[{parentName}] Bounds MIN: {min}");
            Debug.Log($"[{parentName}] Bounds MAX: {max}");
            Debug.Log($"[{parentName}] Bounds SIZE: {max - min}");
        }

        // --- Find SpawnManager and log its current settings ---
        SpawnManager sm = Object.FindFirstObjectByType<SpawnManager>();
        if (sm != null)
        {
            // Debug.Log($"[SpawnManager] Current mazeOrigin: {sm.mazeOrigin}");
            // Debug.Log($"[SpawnManager] Current cellSize: {sm.cellSize}");
            Debug.Log($"[SpawnManager] Cell (0,0) maps to world: {sm.CellToWorld(new Vector2Int(0, 0))}");
            Debug.Log($"[SpawnManager] Cell (1,0) maps to world: {sm.CellToWorld(new Vector2Int(1, 0))}");
            Debug.Log($"[SpawnManager] Cell (0,1) maps to world: {sm.CellToWorld(new Vector2Int(0, 1))}");
        }
        else
        {
            Debug.LogWarning("[SpawnManager] Not found in scene.");
        }

        // --- Find Floor ---
        GameObject floor = GameObject.Find("Plancher");
        if (floor != null)
        {
            Debug.Log($"[Floor] Position: {floor.transform.position}");
            Debug.Log($"[Floor] Scale: {floor.transform.localScale}");
        }

        Debug.Log("========== END DIAGNOSTIC ==========");
    }
}