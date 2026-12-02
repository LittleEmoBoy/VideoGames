using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Vector3 initialPosition, finalDestination;
    public Vector3 endPosition;
    private SpriteRenderer spriteRenderer;
    private bool movingToEnd;

    [SerializeField] private float velocity = 2f;
    [SerializeField] private int damage = 1;

    void Awake()
    {
    }

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        initialPosition = transform.position;
        movingToEnd = true;
    }

    void Update()
    {
        MoveEnemy();
    }

    void LateUpdate()
    {
        spriteRenderer.flipX = !movingToEnd;
    }

    private void MoveEnemy()
    {
        finalDestination = movingToEnd ? endPosition : initialPosition;
        transform.position = Vector3.MoveTowards(transform.position, finalDestination, velocity * Time.deltaTime);

        if (transform.position == endPosition) movingToEnd = false;
        else if (transform.position == initialPosition) movingToEnd = true;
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