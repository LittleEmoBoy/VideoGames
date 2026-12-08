using UnityEngine;

public class PowerUpController : MonoBehaviour
{
    [SerializeField] private int extraLives = 1;
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent(out PlayerController player))
            {
                collected = true;
                player.AddLife(extraLives);
                Destroy(gameObject);
            }
        }
    }
}