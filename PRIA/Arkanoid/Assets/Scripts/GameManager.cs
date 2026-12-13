using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager gm;

    [Header("Ladrillos")]
    public GameObject prefabLadrillo;
    public int columnas = 8;
    public int filas = 5;
    public float anchoLadrillo = 1.5f;
    public float altoLadrillo = 0.5f;
    public float separacion = 0.1f;
    public float alturaPrimeraFila = 3.5f;

    [Header("Partida")]
    public Bola bola;
    public int vidas = 3;

    private int puntos = 0;
    private int ladrillosRestantes = 0;
    private bool fin = false;
    private string mensaje = "";

    private Color[] colores = { Color.red, new Color(1f, 0.5f, 0f), Color.yellow, Color.green, Color.cyan };

    private void Awake()
    {
        gm = this;
    }

    void Start()
    {
        CrearParedes();
        CrearLadrillos();
    }

    void CrearLadrillos()
    {
        float anchoTotal = columnas * (anchoLadrillo + separacion) - separacion;
        float inicioX = -anchoTotal / 2 + anchoLadrillo / 2;

        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                Vector2 pos = new Vector2(
                    inicioX + c * (anchoLadrillo + separacion),
                    alturaPrimeraFila - f * (altoLadrillo + separacion));

                GameObject ladrillo = Instantiate(prefabLadrillo, pos, Quaternion.identity, transform);
                ladrillo.transform.localScale = new Vector3(anchoLadrillo, altoLadrillo, 1);
                ladrillo.GetComponent<SpriteRenderer>().color = colores[f % colores.Length];

                ladrillosRestantes++;
            }
        }
    }

    void CrearParedes()
    {
        float alto = Camera.main.orthographicSize;
        float ancho = alto * Camera.main.aspect;

        CrearPared(new Vector2(-ancho - 0.5f, 0), new Vector2(1, alto * 2 + 2));  // izquierda
        CrearPared(new Vector2(ancho + 0.5f, 0), new Vector2(1, alto * 2 + 2));   // derecha
        CrearPared(new Vector2(0, alto + 0.5f), new Vector2(ancho * 2 + 2, 1));   // arriba
    }

    void CrearPared(Vector2 pos, Vector2 tamano)
    {
        GameObject pared = new GameObject("Pared");
        pared.transform.position = pos;
        pared.AddComponent<BoxCollider2D>().size = tamano;
    }

    public void LadrilloRoto()
    {
        puntos += 10;
        ladrillosRestantes--;

        if (ladrillosRestantes <= 0)
        {
            fin = true;
            mensaje = "¡HAS GANADO!";
            bola.Parar();
        }
    }

    public void PerderVida()
    {
        vidas--;

        if (vidas <= 0)
        {
            fin = true;
            mensaje = "GAME OVER";
            bola.Parar();
        }
        else
        {
            bola.Resetear();
        }
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(10, 10, 300, 40), "Puntos: " + puntos);
        GUI.Label(new Rect(10, 40, 300, 40), "Vidas: " + vidas);

        if (fin)
        {
            GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 40, 300, 40), mensaje);

            if (GUI.Button(new Rect(Screen.width / 2 - 75, Screen.height / 2, 150, 40), "Reiniciar"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
