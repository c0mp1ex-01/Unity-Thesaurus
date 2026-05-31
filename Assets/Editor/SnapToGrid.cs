using UnityEngine;
using UnityEditor;

public class SnapToGrid
{
    [MenuItem("Tools/Snap Selected to Grid")]
    static void SnapSelected()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected.");
            return;
        }

        int count = 0;
        foreach (GameObject obj in Selection.gameObjects)
        {
            Undo.RecordObject(obj.transform, "Snap to Grid");
            Vector3 pos = obj.transform.position;
            obj.transform.position = new Vector3(
                Mathf.Round(pos.x),
                Mathf.Round(pos.y),
                Mathf.Round(pos.z)
            );
            count++;
        }

        Debug.Log($"Snapped {count} object(s) to grid.");
    }

    [MenuItem("Tools/Snap All Children to Grid")]
    static void SnapAllChildren()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("Select a parent object first.");
            return;
        }

        int count = 0;
        foreach (GameObject parent in Selection.gameObjects)
        {
            foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
            {
                if (child == parent.transform) continue; // skip the parent itself

                Undo.RecordObject(child, "Snap Children to Grid");
                Vector3 pos = child.position;
                child.position = new Vector3(
                    Mathf.Round(pos.x),
                    Mathf.Round(pos.y),
                    Mathf.Round(pos.z)
                );
                count++;
            }
        }

        Debug.Log($"Snapped {count} child object(s) to grid.");
    }
}