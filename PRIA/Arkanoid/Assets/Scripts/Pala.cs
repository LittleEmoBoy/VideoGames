using UnityEngine;

public class Pala : MonoBehaviour
{
    public float velocidad = 10f;
    private float limiteX;

    void Start()
    {
        float anchoCamara = Camera.main.orthographicSize * Camera.main.aspect;
        limiteX = anchoCamara - transform.localScale.x / 2;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Vector3 pos = transform.position;
        pos.x += h * velocidad * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -limiteX, limiteX); // que no se salga de la pantalla
        transform.position = pos;
    }
}
