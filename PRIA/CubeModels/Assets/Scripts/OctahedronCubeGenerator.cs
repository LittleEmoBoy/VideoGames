using System.Collections.Generic;
using UnityEngine;

public class OctahedronCubeGenerator : MonoBehaviour
{
    public float length = 10f, width = 10f, height = 10f;
    [Range(2, 15)] public int resolution = 5;
    public GameObject cubePrefab;

    void Start() => Generate();

    public void Generate()
    {
        int totalLayers = resolution * 2 - 1;
        Vector3 scale = new Vector3(width / totalLayers, height / totalLayers, length / totalLayers);
        List<GameObject> cubes = new List<GameObject>();

        for (int y = -(resolution - 1); y < resolution; y++)
        {
            int span = (resolution - 1) - Mathf.Abs(y);
            for (int x = -span; x <= span; x++)
                for (int z = -span; z <= span; z++)
                {
                    Vector3 pos = new Vector3(x * scale.x, (y + resolution - 0.5f) * scale.y, z * scale.z);
                    cubes.Add(SpawnCube(pos, scale));
                }
        }

        RemoveInnerCubes(cubes, scale);
    }

    GameObject SpawnCube(Vector3 pos, Vector3 scale)
    {
        GameObject cube = cubePrefab ? Instantiate(cubePrefab, transform) : GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (!cubePrefab) cube.transform.SetParent(transform);
        cube.transform.localPosition = pos;
        cube.transform.localRotation = Quaternion.identity;
        cube.transform.localScale = scale;
        if (!cube.GetComponentInChildren<Collider>()) cube.AddComponent<BoxCollider>();
        return cube;
    }

    void RemoveInnerCubes(List<GameObject> cubes, Vector3 step)
    {
        Physics.SyncTransforms();
        Vector3 s = transform.lossyScale;
        Vector3[] dirs = { transform.right, -transform.right, transform.up, -transform.up, transform.forward, -transform.forward };
        float[] dists = { step.x * Mathf.Abs(s.x), step.x * Mathf.Abs(s.x), step.y * Mathf.Abs(s.y), step.y * Mathf.Abs(s.y), step.z * Mathf.Abs(s.z), step.z * Mathf.Abs(s.z) };

        List<GameObject> toDestroy = new List<GameObject>();
        foreach (GameObject cube in cubes)
            if (IsSurrounded(cube, dirs, dists)) toDestroy.Add(cube);

        foreach (GameObject cube in toDestroy) Destroy(cube);
    }

    bool IsSurrounded(GameObject cube, Vector3[] dirs, float[] dists)
    {
        for (int i = 0; i < 6; i++)
        {
            bool hitNeighbor = false;
            foreach (RaycastHit hit in Physics.RaycastAll(cube.transform.position, dirs[i], dists[i] * 0.9f))
                if (hit.collider.transform.IsChildOf(transform) && !hit.collider.transform.IsChildOf(cube.transform))
                {
                    hitNeighbor = true;
                    break;
                }
            if (!hitNeighbor) return false;
        }
        return true;
    }
}