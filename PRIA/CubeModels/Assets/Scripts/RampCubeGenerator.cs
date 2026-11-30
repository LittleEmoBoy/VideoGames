using UnityEngine;

public class RampCubeGenerator : MonoBehaviour
{
    [Header("Ramp Settings")]
    [Tooltip("Number of cubes along the length (Distance).")]
    public int length = 10;

    [Tooltip("Maximum number of cubes in height (Height).")]
    public int height = 5;

    [Tooltip("Number of cubes in width.")]
    public int width = 4;

    [Tooltip("Size of each individual cube.")]
    public float cubeSize = 1f;

    [Tooltip("Extra gap between cubes (0 = touching).")]
    public float spacing = 0.05f;

    [Tooltip("If enabled, skips interior cubes to improve performance.")]
    public bool hollowInside = true;

    [Header("Appearance (Optional)")]
    [Tooltip("Assign your own cube prefab. If empty, default URP cubes will be created.")]
    public GameObject cubePrefab;

    [Tooltip("URP Material to apply to all cubes (uses sharedMaterial for performance).")]
    public Material cubeMaterial;

    void Start()
    {
        GenerateRamp();
    }

    public void GenerateRamp()
    {
        float step = cubeSize + spacing;

        // Center the ramp on X and Z, keeping the base at Y = 0
        float offsetX = (width - 1) * step * 0.5f;
        float offsetZ = (length - 1) * step * 0.5f;

        int previousHeight = 0;

        for (int z = 0; z < length; z++)
        {
            // Calculate how many cubes tall this column should be
            int currentHeight = Mathf.CeilToInt(((float)(z + 1) / length) * height);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < currentHeight; y++)
                {
                    // Skip inner cubes only if they are completely hidden on all sides
                    if (hollowInside &&
                        x > 0 && x < width - 1 &&
                        y > 0 && y < currentHeight - 1 &&
                        z > 0 && z < length - 1 &&
                        y < previousHeight)
                    {
                        continue;
                    }

                    Vector3 localPosition = new Vector3(
                        x * step - offsetX,
                        y * step,
                        z * step - offsetZ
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
                    smallCube.name = $"RampCube_{x}_{y}_{z}";

                    if (cubeMaterial != null)
                    {
                        Renderer rend = smallCube.GetComponent<Renderer>();
                        if (rend != null)
                        {
                            rend.sharedMaterial = cubeMaterial;
                        }
                    }
                }
            }

            previousHeight = currentHeight;
        }
    }
}