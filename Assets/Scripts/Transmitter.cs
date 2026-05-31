using UnityEngine;

public class Transmitter : MonoBehaviour
{
    private bool onCooldown = false;

    void OnTriggerEnter(Collider other)
    {
        if (onCooldown || !other.CompareTag("Player")) return;

        Receiver target = GameManager.Instance.GetRandomReceiver();
        if (target == null) return;

        // Must disable CharacterController before moving player
        CharacterController cc = other.GetComponent<CharacterController>();
        cc.enabled = false;
        other.transform.position = target.transform.position + Vector3.up * 0.5f;
        cc.enabled = true;
        
        AudioManager.Instance?.PlayTeleported();
        TriggerCooldown();
    }

    public void TriggerCooldown()
    {
        onCooldown = true;
        Invoke(nameof(Reset), 1.5f);
    }

    void Reset() => onCooldown = false;
}