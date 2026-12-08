using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Vector3 initialPosition, finalDestination;
    public Vector3 endPosition;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool movingToEnd;
    private bool hasJumpParameter;
    private bool isDead;

    [SerializeField] private float velocity = 2f;
    [SerializeField] private int damage = 1;
    [SerializeField] private GameObject deathEffectPrefab;

    void Awake()
    {
    }

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        initialPosition = transform.position;
        movingToEnd = true;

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

    void Update()
    {
        MoveEnemy();
    }

    void LateUpdate()
    {
        spriteRenderer.flipX = !movingToEnd;

        if (hasJumpParameter)
        {
            animator.SetBool("isJumping", movingToEnd);
        }
    }

    private void MoveEnemy()
    {
        finalDestination = movingToEnd ? endPosition : initialPosition;
        transform.position = Vector3.MoveTowards(transform.position, finalDestination, velocity * Time.deltaTime);

        if (transform.position == endPosition) movingToEnd = false;
        else if (transform.position == initialPosition) movingToEnd = true;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (deathEffectPrefab != null)
        {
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

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.TryGetComponent(out PlayerController player))
            {
                player.TakeDamage(damage);
            }
        }
    }
}