using TMPro;
using UnityEngine;

public class OwlNPC : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactionCooldown = 1.5f;

    [Header("Ceiling Relocation")]
    [SerializeField] private Transform ceilingPoint;
    [SerializeField] private bool flipVerticallyOnCeiling = true;

    [Header("Optional UI Feedback")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private float messageDuration = 3f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float nextInteractionTime;
    private float hideMessageTimer;
    private bool isOnCeiling;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }

        if (LevelManager.Instance != null)
        {
            if (LevelManager.Instance.AllEnemiesDefeated)
            {
                MoveToCeiling();
            }
            else
            {
                LevelManager.Instance.OnAllEnemiesDefeated += MoveToCeiling;
            }
        }
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnAllEnemiesDefeated -= MoveToCeiling;
        }
    }

    private void Update()
    {
        if (hideMessageTimer > 0f)
        {
            hideMessageTimer -= Time.deltaTime;
            if (hideMessageTimer <= 0f && dialogueBox != null)
            {
                dialogueBox.SetActive(false);
            }
        }
    }

    private void MoveToCeiling()
    {
        if (isOnCeiling) return;
        isOnCeiling = true;

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
            hideMessageTimer = 0f;

            Vector3 bubblePos = dialogueBox.transform.localPosition;
            bubblePos.y = -Mathf.Abs(bubblePos.y);
            dialogueBox.transform.localPosition = bubblePos;

        }

        if (ceilingPoint != null)
        {
            transform.position = ceilingPoint.position;
            transform.localScale = ceilingPoint.localScale;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipY = flipVerticallyOnCeiling;
        }

        if (animator != null)
        {
            animator.SetBool("isOnCeiling", true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (Time.time < nextInteractionTime) return;

        nextInteractionTime = Time.time + interactionCooldown;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayOwl();
        }

        ShowEnemyStatus();
    }

    private void ShowEnemyStatus()
    {
        int remaining = LevelManager.Instance != null ? LevelManager.Instance.EnemiesRemaining : 0;
        string message;

        if (remaining > 0)
        {
            string enemyWord = remaining == 1 ? "enemy" : "enemies";
            message = $"Defeat all enemies first! {remaining} {enemyWord} remaining.";
        }
        else
        {
            message = "All enemies defeated! Touch the totem to win!";
        }

        Debug.Log(message);

        if (dialogueText != null)
        {
            dialogueText.text = message;
        }

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(true);
            hideMessageTimer = messageDuration;
        }
    }
}