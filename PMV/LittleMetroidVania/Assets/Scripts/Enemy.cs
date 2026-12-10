using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public Vector3 endPosition;
    [SerializeField] private float velocity = 2f;

    [Header("Combat")]
    [SerializeField] private int damage = 1;
    [SerializeField] private int scoreValue = 150;
    [SerializeField] private GameObject deathEffectPrefab;

    private Vector3 initialPosition;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool movingToEnd = true;
    private bool hasJumpParameter;
    private bool isDead;

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        initialPosition = transform.position;

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "isJumping")
                {
                    hasJumpParameter = true;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        MoveEnemy();
    }

    private void LateUpdate()
    {
        spriteRenderer.flipX = !movingToEnd;

        if (hasJumpParameter)
        {
            animator.SetBool("isJumping", movingToEnd);
        }
    }

    private void MoveEnemy()
    {
        Vector3 destination = movingToEnd ? endPosition : initialPosition;
        transform.position = Vector3.MoveTowards(transform.position, destination, velocity * Time.deltaTime);

        if (transform.position == endPosition) movingToEnd = false;
        else if (transform.position == initialPosition) movingToEnd = true;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayExplosion();
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.NotifyEnemyDefeated(scoreValue);
        }

        SpawnDeathEffect();
        Destroy(gameObject);
    }

    private void SpawnDeathEffect()
    {
        if (deathEffectPrefab == null) return;

        GameObject effect = Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        float destroyDelay = 0.45f;

        if (effect.TryGetComponent(out Animator fxAnimator) &&
            fxAnimator.runtimeAnimatorController != null &&
            fxAnimator.runtimeAnimatorController.animationClips.Length > 0)
        {
            destroyDelay = fxAnimator.runtimeAnimatorController.animationClips[0].length;
        }

        Destroy(effect, destroyDelay);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") &&
            collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.TakeDamage(damage);
        }
    }
}