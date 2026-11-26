using UnityEngine;

public class Generator : MonoBehaviour
{
    public static Generator gen;

    public GameObject piece;
    public int width, heigth, bombsNumber;

    public GameObject[][] map;

    private void Awake()
    {
        gen = this;
    }

    private void Start()
    {
        map = new GameObject[width][];
        for (int i = 0; i < map.Length; i++)
        {
            map[i] = new GameObject[heigth];
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < heigth; j++)
            {
                map[i][j] = Instantiate(piece, new Vector2(i, j), Quaternion.identity);
                map[i][j].GetComponent<Piece>().x = i;
                map[i][j].GetComponent<Piece>().y = j;
            }
        }

        Camera.main.transform.position =
            new Vector3(((float)width / 2) - 0.5f, ((float)heigth / 2) - 0.5f, -10);

        for (int i = 0; i < bombsNumber; i++)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, heigth);
            if (!map[x][y].GetComponent<Piece>().bomb)
            {
                map[x][y].GetComponent<Piece>().bomb = true;
            }
            else
            {
                i--;
            }
        }
    }

    public int GetBombsAround(int x, int y)
    {
        int cont = 0;
        if (x > 0 && y < heigth - 1 && map[x - 1][y + 1].GetComponent<Piece>().bomb)
            cont++;
        if (y < heigth - 1 && map[x][y + 1].GetComponent<Piece>().bomb)
            cont++;
        if (x < width - 1 && y < heigth - 1 && map[x + 1][y + 1].GetComponent<Piece>().bomb)
            cont++;
        if (x > 0 && map[x - 1][y].GetComponent<Piece>().bomb)
            cont++;
        if (x < width - 1 && map[x + 1][y].GetComponent<Piece>().bomb)
            cont++;
        if (x > 0 && y > 0 && map[x - 1][y - 1].GetComponent<Piece>().bomb)
            cont++;
        if (y > 0 && map[x][y - 1].GetComponent<Piece>().bomb)
            cont++;
        if (x < width - 1 && y > 0 && map[x + 1][y - 1].GetComponent<Piece>().bomb)
            cont++;

        return cont;
    }
}