using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [System.Serializable]
    public struct LevelConfig
    {
        public int wallBreakUses;
        public int arrowCount;
        public int transmitterCount;
        public int receiverCount;
    }

    [Header("Player")]
    public Transform playerTransform;
    public Vector3 spawnPosition = new Vector3(0, 1.5f, 0);

    private bool playerHasMoved = false;
    private bool isGameOver = false;

    public List<GameObject> SpawnedObjects => spawnedObjects;
    public int Points => points;

    [Header("Level Configs")]
    public LevelConfig[] levels = new LevelConfig[]
    {
        new LevelConfig { wallBreakUses = 4, arrowCount = 18, transmitterCount = 0, receiverCount = 0 },
        new LevelConfig { wallBreakUses = 4, arrowCount = 16, transmitterCount = 1, receiverCount = 1 },
        new LevelConfig { wallBreakUses = 3, arrowCount = 14, transmitterCount = 1, receiverCount = 2 },
        new LevelConfig { wallBreakUses = 3, arrowCount = 12, transmitterCount = 2, receiverCount = 3 },
        new LevelConfig { wallBreakUses = 2, arrowCount = 10, transmitterCount = 2, receiverCount = 4 },
        new LevelConfig { wallBreakUses = 2, arrowCount =  8, transmitterCount = 3, receiverCount = 5 },
        new LevelConfig { wallBreakUses = 1, arrowCount =  6, transmitterCount = 3, receiverCount = 6 },
        new LevelConfig { wallBreakUses = 1, arrowCount =  4, transmitterCount = 4, receiverCount = 7 },
        new LevelConfig { wallBreakUses = 0, arrowCount =  2, transmitterCount = 4, receiverCount = 8 },
        new LevelConfig { wallBreakUses = 0, arrowCount =  0, transmitterCount = 5, receiverCount = 9 },
    };

    [Header("Prefabs")]
    public GameObject treasurePrefab;
    public GameObject arrowPrefab;
    public GameObject transmitterPrefab;
    public GameObject receiverPrefab;

    [Header("Enclos")]
    public GameObject enclosExitWall;
    private bool hasLeftEnclos = false;

    [Header("Spawn Heights")]
    public float groundY = 0.5f;
    public float ceilingY = 5f;

    [Header("Breakable Walls Folder")]
    public Transform breakableWallsParent;

    [Header("UI")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI wallUsesText;
    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI countdownText;

    private int currentLevel = 0;
    private int wallUsesRemaining = 0;
    private int points = 300;
    private float countdown = 60f;
    private bool aerialViewActive = false;
    private float aerialTimer = 0f;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<Receiver> activeReceivers = new List<Receiver>();
    private BreakableWall[] breakableWalls;

    void Awake()
    {

        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        foreach (Transform child in breakableWallsParent)
            if (!child.GetComponent<BreakableWall>())
                child.gameObject.AddComponent<BreakableWall>();

        breakableWalls = breakableWallsParent.GetComponentsInChildren<BreakableWall>(true);
    }

    void Start() => LoadLevel(0);
    void Update()
    {

        if (isGameOver) return;

        if (playerHasMoved)
        {
            countdown -= Time.deltaTime;

            if (countdown <= 0)
            {
                countdown = 0;
                UpdateUI();
                OnTimeOut();
                return;
            }
        }

        if (aerialViewActive && playerHasMoved)
        {
            aerialTimer += Time.deltaTime;
            if (aerialTimer >= 1f)
            {
                points -= 10;
                aerialTimer = 0f;
            }
        }

        UpdateUI();
    }

    public void OnPlayerMoved()
    {
        playerHasMoved = true;
    }

    void OnTimeOut()
    {
        if (points < 200)
            GameOver();
        else
        {
            AudioManager.Instance?.PlayTimeOut();
            RestartLevel();
        }
    }

    void GameOver()
    {
        AudioManager.Instance?.PlayGameOver();
        isGameOver = true;

        if (playerTransform != null)
        {
            var pm = playerTransform.GetComponent<PlayerMovement>();
            var pi = playerTransform.GetComponent<PlayerInteract>();
            if (pm != null) pm.enabled = false;
            if (pi != null) pi.enabled = false;
        }

        Debug.Log("PARTIE TERMINÉE");
    }

    public void SealEnclos()
    {
        if (hasLeftEnclos) return;
        hasLeftEnclos = true;
        if (enclosExitWall != null)
            enclosExitWall.SetActive(true);
    }

    public void LoadLevel(int index)
    {
        AudioManager.Instance?.PlayLevelStart();
        hasLeftEnclos = false;
        if (enclosExitWall != null) enclosExitWall.SetActive(false);
        AerialView.Instance?.ExitAerial();
        isGameOver = false;
        playerHasMoved = false; // timer pauses until player moves again

        if (playerTransform != null)
        {
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            var pm = playerTransform.GetComponent<PlayerMovement>();
            var pi = playerTransform.GetComponent<PlayerInteract>();
            if (pm != null) pm.enabled = true;
            if (pi != null) pi.enabled = true;
            if (cc != null) cc.enabled = false;
            playerTransform.position = spawnPosition;
            playerTransform.rotation = Quaternion.identity;
            if (cc != null) cc.enabled = true;
        }

        LevelConfig config = levels[Mathf.Min(index, levels.Length - 1)];

        foreach (var obj in spawnedObjects)
            if (obj != null) Destroy(obj);
        spawnedObjects.Clear();
        activeReceivers.Clear();

        currentLevel = Mathf.Min(index, levels.Length - 1);
        wallUsesRemaining = config.wallBreakUses;
        countdown = 60f;

        foreach (var wall in breakableWalls)
            if (wall != null) wall.gameObject.SetActive(true);

        SpawnManager.Instance.ResetOccupied();

        // Spawn order matters - each type excludes already-occupied cells
        Spawn(treasurePrefab, 1, groundY);
        Spawn(arrowPrefab, config.arrowCount, ceilingY);
        SpawnReceivers(config.receiverCount);
        Spawn(transmitterPrefab, config.transmitterCount, groundY - 0.499f); // slightly lower so player can step on them more easily

        UpdateUI();
    }

    void Spawn(GameObject prefab, int count, float y)
    {
        for (int i = 0; i < count; i++)
        {
            var obj = SpawnManager.Instance.SpawnAtRandom(prefab, y);
            if (obj != null) spawnedObjects.Add(obj);
        }
    }

    void SpawnReceivers(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var obj = SpawnManager.Instance.SpawnAtRandom(receiverPrefab, groundY - 0.499f);
            if (obj == null) continue;

            spawnedObjects.Add(obj);

            Receiver r = obj.GetComponent<Receiver>();
            if (r != null) activeReceivers.Add(r);
        }
    }

    public Receiver GetRandomReceiver()
    {
        if (activeReceivers.Count == 0) return null;
        return activeReceivers[Random.Range(0, activeReceivers.Count)];
    }

    public Transform GetTreasure()
    {
        foreach (var obj in spawnedObjects)
            if (obj != null && obj.GetComponent<Treasure>() != null)
                return obj.transform;
        return null;
    }

    public bool TryUseWallBreak()
    {
        if (wallUsesRemaining <= 0) return false;
        if (points < 50) return false;

        AudioManager.Instance?.PlayWallOpened();
        wallUsesRemaining--;
        points -= 50;
        UpdateUI();
        return true;
    }

    public void SetAerialView(bool active)
    {
        if (active && points < 10) return;

        aerialViewActive = active;
        if (!active) aerialTimer = 0f;
    }

    public void OnTreasureCollected()
    {
        AudioManager.Instance?.PlayTreasureFound();
        points += Mathf.CeilToInt(countdown) * 10;
        UpdateUI();

        if (currentLevel >= levels.Length - 1)
        {
            GameComplete();
            return;
        }

        LoadLevel(currentLevel + 1);
    }

    void GameComplete()
    {
        isGameOver = true; // reuses existing flag - blocks all input
        AudioManager.Instance?.PlayGameComplete();
        if (playerTransform != null)
        {
            var pm = playerTransform.GetComponent<PlayerMovement>();
            var pi = playerTransform.GetComponent<PlayerInteract>();
            if (pm != null) pm.enabled = false;
            if (pi != null) pi.enabled = false;
        }

        Debug.Log($"Partie complète ! Score final : {points}");
    }
    public void RestartGame()
    {
        points = 300;
        LoadLevel(0);
    }
    public void RestartLevel()
    {
        // Check BEFORE deducting - if already below 200, game over
        if (points < 200)
        {
            GameOver();
            return;
        }
        hasLeftEnclos = false;
        if (enclosExitWall != null) enclosExitWall.SetActive(false);
        points -= 200;
        playerHasMoved = false;
        countdown = 60f;
        wallUsesRemaining = levels[currentLevel].wallBreakUses;

        foreach (var wall in breakableWalls)
            if (wall != null) wall.gameObject.SetActive(true);

        if (playerTransform != null)
        {
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            playerTransform.position = spawnPosition;
            playerTransform.rotation = Quaternion.identity;
            if (cc != null) cc.enabled = true;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (levelText)
            levelText.text = $"Niveau: {currentLevel + 1}";

        if (wallUsesText)
            wallUsesText.text = $"Ouvreurs: {wallUsesRemaining}";

        if (pointsText)
            pointsText.text = $"Score: {points}";

        if (countdownText)
            countdownText.text = $"Temps: {Mathf.Max(0, Mathf.CeilToInt(countdown))}s";

        points = Mathf.Max(0, points);
    }
}