using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    public void TryBreak()
    {
        if (GameManager.Instance.TryUseWallBreak())
        {
            gameObject.SetActive(false);
            Debug.Log("Mur ouvert !");
        }
        else
        {
            Debug.Log("Plus d'ouvreurs disponibles !");
        }
    }
}