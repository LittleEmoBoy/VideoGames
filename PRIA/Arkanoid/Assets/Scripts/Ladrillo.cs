using UnityEngine;

public class Ladrillo : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D col)
    {
        // Solo se rompe si le da la bola
        if (col.gameObject.GetComponent<Bola>() != null)
        {
            GameManager.gm.LadrilloRoto();
            Destroy(gameObject);
        }
    }
}
