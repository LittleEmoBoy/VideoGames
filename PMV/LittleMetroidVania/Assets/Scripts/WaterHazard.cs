using UnityEngine;

public class WaterHazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    private PlayerController playerInWater;

    private void Update()
    {
        if (playerInWater != null)
        {
            playerInWater.TakeDamage(damage);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") &&
            collision.gameObject.TryGetComponent(out PlayerController player))
        {
            playerInWater = player;
            playerInWater.TakeDamage(damage);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerInWater = null;
        }
    }
}