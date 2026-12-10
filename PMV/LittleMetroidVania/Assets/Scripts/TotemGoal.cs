using UnityEngine;
using UnityEngine.Tilemaps;

public class TotemGoal : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.55f, 0.55f, 0.55f, 1f);
    [SerializeField] private Color unlockedColor = Color.white;

    private Tilemap tilemap;
    private bool isUnlocked;
    private bool hasWon;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            isUnlocked = LevelManager.Instance.AllEnemiesDefeated;
            LevelManager.Instance.OnAllEnemiesDefeated += UnlockTotem;
        }
        else
        {
            isUnlocked = true;
        }

        tilemap.color = isUnlocked ? unlockedColor : lockedColor;
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnAllEnemiesDefeated -= UnlockTotem;
        }
    }

    private void UnlockTotem()
    {
        isUnlocked = true;
        tilemap.color = unlockedColor;
        Debug.Log("All enemies defeated! The totem is now active.");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasWon || !collision.CompareTag("Player")) return;

        if (!isUnlocked)
        {
            int left = LevelManager.Instance != null ? LevelManager.Instance.EnemiesRemaining : 0;
            Debug.Log("Totem locked! " + left + " enemies remaining.");
            return;
        }

        TriggerWin(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (hasWon || !isUnlocked || !collision.CompareTag("Player")) return;

        TriggerWin(collision);
    }

    private void TriggerWin(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player) && LevelManager.Instance != null)
        {
            hasWon = true;
            LevelManager.Instance.WinLevel(player.NumLives);
        }
    }
}