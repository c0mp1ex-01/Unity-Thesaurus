using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    private List<Vector2Int> validCells = new List<Vector2Int>();

    // Cells already taken this level - shared across ALL object types
    private HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        BuildValidCellList();
    }

    void BuildValidCellList()
    {
        validCells.Clear();
        for (int row = 0; row < MazeLayout.SIZE; row++)
            for (int col = 0; col < MazeLayout.SIZE; col++)
                if (MazeLayout.GetCell(row, col) == MazeLayout.CORRIDOR)
                    validCells.Add(new Vector2Int(col, row)); // x = col, z = row

        Debug.Log($"SpawnManager : {validCells.Count} cellules de couloir trouvées.");
    }

    public void ResetOccupied() => occupied.Clear();

    public bool TryGetFreeCell(out Vector2Int cell)
    {
        List<Vector2Int> free = new List<Vector2Int>(validCells.Count);
        foreach (var c in validCells)
            if (!occupied.Contains(c))
                free.Add(c);

        if (free.Count == 0) { cell = Vector2Int.zero; return false; }

        cell = free[Random.Range(0, free.Count)];
        occupied.Add(cell);
        return true;
    }

    public GameObject SpawnAtRandom(GameObject prefab, float y)
    {
        if (!TryGetFreeCell(out Vector2Int cell))
        {
            Debug.LogWarning($"Aucune cellule libre pour {prefab.name}");
            return null;
        }
        Vector3 worldPos = CellToWorld(cell, y);
        return Instantiate(prefab, worldPos, Quaternion.identity);
    }

    // +0.5 offset centers objects within each grid cell
    public Vector3 CellToWorld(Vector2Int cell, float y = 0f)
    => new Vector3(14f - cell.x, y, 14f - cell.y);

    public Vector2Int WorldToCell(Vector3 pos)
    => new Vector2Int(Mathf.RoundToInt(14f - pos.x), Mathf.RoundToInt(14f - pos.z));
}