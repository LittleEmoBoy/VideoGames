using UnityEngine;
using UnityEngine.Tilemaps;

public class TotemGoal : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.55f, 0.55f, 0.55f, 1f);
    [SerializeField] private Color unlockedColor = Color.white;

    private Tilemap tilemap;
    private bool isUnlocked = false;
    private bool hasWon = false;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        int enemiesLeft = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        isUnlocked = enemiesLeft == 0;
        tilemap.color = isUnlocked ? unlockedColor : lockedColor;
    }

    private void Update()
    {
        if (!isUnlocked && FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length == 0)
        {
            isUnlocked = true;
            tilemap.color = unlockedColor;
            Debug.Log("¡Todos los enemigos eliminados! El tótem está activo.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasWon || !collision.CompareTag("Player")) return;

        int enemiesLeft = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        if (enemiesLeft > 0)
        {
            Debug.Log("¡Tótem bloqueado! Te faltan " + enemiesLeft + " enemigos por eliminar.");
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
        if (collision.TryGetComponent(out PlayerController player))
        {
            hasWon = true;
            player.WinGame();
        }
    }
}