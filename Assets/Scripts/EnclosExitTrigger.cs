using UnityEngine;

public class EnclosExitTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance?.SealEnclos();
    }
}