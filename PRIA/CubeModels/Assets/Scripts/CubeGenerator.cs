using UnityEngine;

public class CubeGenerator : MonoBehaviour
{
    [Header("Cube Settings")]
    [Tooltip("Number of small cubes per side (e.g., 5 creates a 5x5x5 cube).")]
    public int cubesPerSide = 5;

    [Tooltip("Size of each individual cube.")]
    public float cubeSize = 1f;

    [Tooltip("Extra gap between cubes (0 = touching).")]
    public float spacing = 0.05f;

    [Tooltip("If enabled, skips interior cubes to improve performance.")]
    public bool hollowInside = true;

    [Header("Prefab (Optional)")]
    [Tooltip("Assign your own cube prefab here. If left empty, default Unity cubes will be created.")]
    public GameObject cubePrefab;

    void Start()
    {
        GenerateCube();
    }

    public void GenerateCube()
    {
        float step = cubeSize + spacing;
        // Center the giant cube relative to this GameObject's position
        float offset = (cubesPerSide - 1) * step * 0.5f;

        for (int x = 0; x < cubesPerSide; x++)
        {
            for (int y = 0; y < cubesPerSide; y++)
            {
                for (int z = 0; z < cubesPerSide; z++)
                {
                    // Skip inner cubes if hollowInside is enabled
                    if (hollowInside &&
                        x > 0 && x < cubesPerSide - 1 &&
                        y > 0 && y < cubesPerSide - 1 &&
                        z > 0 && z < cubesPerSide - 1)
                    {
                        continue;
                    }

                    Vector3 localPosition = new Vector3(
                        x * step - offset,
                        y * step - offset,
                        z * step - offset
                    );

                    GameObject smallCube;

                    if (cubePrefab != null)
                    {
                        smallCube = Instantiate(cubePrefab, transform);
                    }
                    else
                    {
                        smallCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        smallCube.transform.SetParent(transform);
                    }

                    smallCube.transform.localPosition = localPosition;
                    smallCube.transform.localScale = Vector3.one * cubeSize;
                    smallCube.name = $"Cube_{x}_{y}_{z}";
                }
            }
        }
    }
}