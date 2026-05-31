using UnityEngine;
using UnityEngine.InputSystem;

public class AerialView : MonoBehaviour
{
    public static AerialView Instance { get; private set; }

    [Header("References")]
    public Camera mainCamera;
    public Transform cameraHolder;
    public Transform playerTransform;
    public GameObject ceilingObject;
    public GameObject playerIndicator; 
    [Header("Settings")]
    public float aerialHeight = 25f;
    public float orthographicSize = 16f;

    private bool isAerial = false;
    private bool cheatActive = false;
    private float savedFOV = 60f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (!isAerial && Keyboard.current.pageUpKey.wasPressedThisFrame)
        {
            if (GameManager.Instance.Points < 10)
                Debug.Log("Score insuffisant pour la vue aérienne.");
            else
                EnterAerial();
        }

        if (isAerial && Keyboard.current.pageDownKey.wasPressedThisFrame)
            ExitAerial();

        // Ctrl + Shift + Space - cheat toggle (aerial only)
        if (isAerial &&
            Keyboard.current.leftCtrlKey.isPressed &&
            Keyboard.current.leftShiftKey.isPressed &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ToggleCheat();
        }

        if (isAerial && playerIndicator != null && playerTransform != null)
        {
            playerIndicator.transform.position = new Vector3(
                playerTransform.position.x,
                aerialHeight - 0.5f,
                playerTransform.position.z);
            playerIndicator.transform.rotation =
                Quaternion.Euler(0f, playerTransform.eulerAngles.y, 0f);
        }
    }

    public void EnterAerial()
    {
        isAerial = true;
        cheatActive = false;

        GameManager.Instance?.SetAerialView(true);

        savedFOV = mainCamera.fieldOfView;
        mainCamera.transform.SetParent(null);
        mainCamera.transform.position = new Vector3(0f, aerialHeight, 0f);
        mainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        mainCamera.orthographic = true;
        mainCamera.orthographicSize = orthographicSize;

        if (ceilingObject != null) ceilingObject.SetActive(false);
        SetSpawnedObjectsVisible(false);

        if (playerIndicator != null) playerIndicator.SetActive(true);

        SetPlayerScripts(false);
    }

    public void ExitAerial()
    {
        if (!isAerial) return; // prevents running on game start

        isAerial = false;
        cheatActive = false;

        mainCamera.transform.SetParent(cameraHolder);
        mainCamera.transform.localPosition = Vector3.zero;
        mainCamera.transform.localRotation = Quaternion.identity;
        mainCamera.orthographic = false;
        mainCamera.fieldOfView = savedFOV;

        if (ceilingObject != null) ceilingObject.SetActive(true);
        SetSpawnedObjectsVisible(true);

        if (playerIndicator != null) playerIndicator.SetActive(false);

        SetPlayerScripts(true);

        GameManager.Instance?.SetAerialView(false);
    }

    void ToggleCheat()
    {
        cheatActive = !cheatActive;
        SetSpawnedObjectsVisible(cheatActive);

        // Activating cheat starts the timer even if player hasn't moved
        if (cheatActive)
            GameManager.Instance?.OnPlayerMoved();
    }

    void SetSpawnedObjectsVisible(bool visible)
    {
        if (GameManager.Instance == null) return;
        foreach (var obj in GameManager.Instance.SpawnedObjects)
        {
            if (obj == null) continue;
            foreach (var r in obj.GetComponentsInChildren<Renderer>())
                r.enabled = visible;
        }
    }

    void SetPlayerScripts(bool active)
    {
        if (playerTransform == null) return;

        var pm = playerTransform.GetComponent<PlayerMovement>();
        var pi = playerTransform.GetComponent<PlayerInteract>();
        var ml = mainCamera.GetComponent<MouseLook>();
        var pr = playerTransform.GetComponent<Renderer>();

        if (pm != null) pm.enabled = active;
        if (pi != null) pi.enabled = active;
        if (ml != null) ml.enabled = active;
        if (pr != null) pr.enabled = active;
    }
}