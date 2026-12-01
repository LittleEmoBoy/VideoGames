using System.Collections.Generic;
using UnityEngine;

public class PyramidCubeGenerator : MonoBehaviour
{
    [Header("Pyramid Dimensions")]
    public float length = 10f; // Largo (eje Z)
    public float width = 10f;  // Ancho (eje X)
    public float height = 8f;  // Alto (eje Y)

    [Header("Resolution")]
    [Tooltip("Number of vertical layers. Higher values make the pyramid smoother (recommended: 10 to 20).")]
    [Range(2, 25)]
    public int resolution = 15;

    [Header("Prefab & Appearance")]
    [Tooltip("Drag your cube prefab here. If empty, default Unity cubes will be created.")]
    public GameObject cubePrefab;

    void Start()
    {
        GenerateCubePyramid();
    }

    public void GenerateCubePyramid()
    {
        int layers = Mathf.Max(2, resolution);
        int baseCubes = (layers * 2) - 1;

        // Tamaño exacto de cada cubito para encajar con length, width y height
        float stepX = width / baseCubes;
        float stepY = height / layers;
        float stepZ = length / baseCubes;
        Vector3 cubeScale = new Vector3(stepX, stepY, stepZ);

        List<GameObject> allCubes = new List<GameObject>();

        // 1. Generar la cuadrícula 3D simétrica de cubos
        for (int y = 0; y < layers; y++)
        {
            int halfSpan = (layers - 1) - y;
            float posY = (y + 0.5f) * stepY;

            for (int x = -halfSpan; x <= halfSpan; x++)
            {
                float posX = x * stepX;

                for (int z = -halfSpan; z <= halfSpan; z++)
                {
                    float posZ = z * stepZ;

                    GameObject cube;
                    if (cubePrefab != null)
                    {
                        cube = Instantiate(cubePrefab, transform);
                    }
                    else
                    {
                        cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cube.transform.SetParent(transform);
                    }

                    cube.transform.localPosition = new Vector3(posX, posY, posZ);
                    cube.transform.localRotation = Quaternion.identity;
                    cube.transform.localScale = cubeScale;
                    cube.name = $"PyramidCube_{x}_{y}_{z}";

                    if (cube.GetComponentInChildren<Collider>() == null)
                    {
                        cube.AddComponent<BoxCollider>();
                    }

                    allCubes.Add(cube);
                }
            }
        }

        // 2. Sincronizar los colliders antes de lanzar los Raycasts
        Physics.SyncTransforms();

        // 3. Direcciones y distancias exactas de Raycast por eje (adaptadas a la resolución)
        Vector3 worldScale = transform.lossyScale;
        float distX = stepX * Mathf.Abs(worldScale.x) * 0.9f;
        float distY = stepY * Mathf.Abs(worldScale.y) * 0.9f;
        float distZ = stepZ * Mathf.Abs(worldScale.z) * 0.9f;

        Vector3[] directions = new Vector3[]
        {
            transform.up,
            -transform.up,
            transform.right,
            -transform.right,
            transform.forward,
            -transform.forward
        };

        float[] distances = new float[]
        {
            distY, distY,
            distX, distX,
            distZ, distZ
        };

        List<GameObject> internalCubes = new List<GameObject>();

        foreach (GameObject cube in allCubes)
        {
            if (IsCompletelySurrounded(cube, directions, distances))
            {
                internalCubes.Add(cube);
            }
        }

        // 4. Eliminar los cubos internos detectados
        foreach (GameObject internalCube in internalCubes)
        {
            Destroy(internalCube);
        }

        Debug.Log($"Pirámide (Resolución {layers}): {allCubes.Count - internalCubes.Count} cubos exteriores | {internalCubes.Count} internos eliminados con Raycast.");
    }

    private bool IsCompletelySurrounded(GameObject currentCube, Vector3[] directions, float[] distances)
    {
        for (int i = 0; i < directions.Length; i++)
        {
            if (!HasNeighborInDirection(currentCube, directions[i], distances[i]))
            {
                return false;
            }
        }

        return true;
    }

    private bool HasNeighborInDirection(GameObject currentCube, Vector3 direction, float rayDistance)
    {
        RaycastHit[] hits = Physics.RaycastAll(currentCube.transform.position, direction, rayDistance);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform) && !hit.collider.transform.IsChildOf(currentCube.transform))
            {
                return true;
            }
        }

        return false;
    }
}