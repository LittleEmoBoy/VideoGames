using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Animator animator;

    private float horizontalInput;
    private bool jumpPressed;
    private bool shootPressed;
    private bool isGrounded;
    private GameDataControl gameData;

    [SerializeField] private int numLives = 3;
    [SerializeField] private int maxLives = 4;
    private LivesUI livesUI;
    [SerializeField] private float timeLevel = 60f;
    private float timeWasted = 0f;
    private int score = 0;

    [SerializeField] private float invulnerabilityTime = 1.5f;
    private float invulnerabilityTimer = 0f;

    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashInterval = 0.1f;
    private Color originalColor;
    private float flashTimer = 0f;
    private bool isFlashingRed = false;

    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.25f;
    [SerializeField] private float shootAnimDuration = 0.35f;
    private float fireTimer = 0f;
    private float shootAnimTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        gameData = GameObject.Find("GameDataControl").GetComponent<GameDataControl>();
        originalColor = spriteRenderer.color;
        livesUI = FindObjectOfType<LivesUI>();
        UpdateLivesUI();
    }

    void Update()
    {
        ReadInput();
        timeWasted += Time.deltaTime;

        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }

        if (fireTimer > 0f)
        {
            fireTimer -= Time.deltaTime;
        }

        if (shootPressed)
        {
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireCooldown;
            }
            shootPressed = false;
        }
        if (shootAnimTimer > 0f)
        {
            shootAnimTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        isGrounded = TouchingGround();
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            if (isGrounded)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            jumpPressed = false;
        }
    }

    void LateUpdate()
    {
        if (horizontalInput > 0f)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0f)
        {
            spriteRenderer.flipX = true;
        }

        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isRunning", horizontalInput != 0f);
        animator.SetBool("isShooting", shootAnimTimer > 0f);

        HandleDamageFlash();
    }

    private void Shoot()
    {
        shootAnimTimer = shootAnimDuration;

        if (shotPrefab == null || firePoint == null) return;

        float direction = spriteRenderer.flipX ? -1f : 1f;
        Vector3 localOffset = firePoint.localPosition;
        Vector3 spawnPos = transform.position + new Vector3(Mathf.Abs(localOffset.x) * direction, localOffset.y, 0f);

        GameObject bullet = Instantiate(shotPrefab, spawnPos, Quaternion.identity);
        if (bullet.TryGetComponent(out ShotController shot))
        {
            shot.Launch(direction);
        }
    }

    private void HandleDamageFlash()
    {
        if (invulnerabilityTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                isFlashingRed = !isFlashingRed;
                spriteRenderer.color = isFlashingRed ? damageColor : originalColor;
                flashTimer = flashInterval;
            }
        }
        else if (spriteRenderer.color != originalColor)
        {
            spriteRenderer.color = originalColor;
            isFlashingRed = false;
            flashTimer = 0f;
        }
    }

    public void WinGame()
    {
        score = numLives * 100 + (int)(timeLevel - timeWasted);
        gameData.Score = score;
        gameData.HasWon = true;
        SceneManager.LoadScene("EndLevel");
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                horizontalInput = 1f;
            }
            else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                horizontalInput = -1f;
            }

            if (keyboard.spaceKey.wasPressedThisFrame ||
                keyboard.wKey.wasPressedThisFrame ||
                keyboard.upArrowKey.wasPressedThisFrame)
            {
                jumpPressed = true;
            }

            if (keyboard.fKey.wasPressedThisFrame)
            {
                shootPressed = true;
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            shootPressed = true;
        }
    }

    private bool TouchingGround()
    {
        Vector2 origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f);

        return hit.collider != null && hit.collider.CompareTag("Ground");
    }

    public void EndGame()
    {
        gameData.HasWon = false;
        SceneManager.LoadScene("EndLevel");
    }

    public void TakeDamage(int damage = 1)
    {
        if (invulnerabilityTimer > 0f) return;

        numLives = Mathf.Max(0, numLives - damage);
        invulnerabilityTimer = invulnerabilityTime;
        isFlashingRed = true;
        spriteRenderer.color = damageColor;
        flashTimer = flashInterval;
        shootAnimTimer = 0f;
        animator.SetTrigger("Hurt");
        UpdateLivesUI();
        Debug.Log("Vidas restantes: " + numLives);

        if (numLives <= 0)
        {
            EndGame();
        }
    }

    public void AddLife(int amount = 1)
    {
        numLives += amount;
        UpdateLivesUI();
        Debug.Log("¡Vida extra! Vidas actuales: " + numLives);
    }

    private void UpdateLivesUI()
    {
        if (livesUI != null)
        {
            livesUI.UpdateLives(numLives, maxLives);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal"))
        {
            WinGame();
        }
    }
}