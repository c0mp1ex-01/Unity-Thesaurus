using UnityEngine;

public class IndicatorArrow : MonoBehaviour
{
    void Update()
    {
        Transform treasure = GameManager.Instance?.GetTreasure();
        if (treasure == null) return;

        // Get direction but lock to Y axis only (no tilting up/down)
        Vector3 direction = treasure.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}