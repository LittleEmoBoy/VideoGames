using UnityEngine;

public class Bola : MonoBehaviour
{
    public float velocidad = 7f;
    public Transform pala;

    private Rigidbody2D rb;
    private bool enJuego = false;
    private bool parada = false;
    private float limiteInferior;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;                                           
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 

        PhysicsMaterial2D mat = new PhysicsMaterial2D();
        mat.bounciness = 1;
        mat.friction = 0;
        GetComponent<Collider2D>().sharedMaterial = mat;

        limiteInferior = -Camera.main.orthographicSize - 1;
        Resetear();
    }

    void Update()
    {
        if (parada) return;

        if (!enJuego)
        {
            // La bola espera encima de el cuadrado
            transform.position = pala.position + Vector3.up * 0.5f;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                enJuego = true;
                rb.linearVelocity = new Vector2(1, 1).normalized * velocidad;
            }
        }
        else if (transform.position.y < limiteInferior)
        {
            // Se ha caído por abajo
            GameManager.gm.PerderVida();
        }
    }

    void FixedUpdate()
    {
        if (!enJuego) return;
        Vector2 v = rb.linearVelocity;

        if (Mathf.Abs(v.y) < 0.5f)
            v.y = v.y < 0 ? -0.5f : 0.5f;

        rb.linearVelocity = v.normalized * velocidad;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.GetComponent<Pala>() != null)
        {
            float diferencia = (transform.position.x - col.transform.position.x) / (col.transform.localScale.x / 2);
            rb.linearVelocity = new Vector2(diferencia, 1).normalized * velocidad;
        }
    }

    public void Resetear()
    {
        enJuego = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void Parar()
    {
        parada = true;
        enJuego = false;
        rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
