using UnityEngine;

public class Generator : MonoBehaviour
{

    public GameObject piece;
    public int width, height;
    public GameObject[][] map;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        map = new GameObject[width][];
        for (int x = 0; x < map.Length; x++)
        {
            map[x] = new GameObject[height];

            for (int y = 0; y < height; y++)
            {
                map[x][y] = Instantiate(piece, new Vector3(x, y, 0), Quaternion.identity);
            }
        }

        Camera.main.transform.position =
         new Vector3(((float)width / 2)-0.5f, ((float)height / 2) - 0.5f, -10);

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
