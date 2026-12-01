using UnityEngine;

public class RampCubeGenerator : MonoBehaviour
{
    [Header("Ramp Dimensions")]
    public float length = 10f;
    public float width = 4f;
    public float height = 5f;

    [Header("Prefab & Appearance")]
    [Tooltip("Drag your cube prefab here to inherit its material, tag, layer, and scripts.")]
    public GameObject cubePrefab;


    void Start()
    {
        GenerateRamp();
    }

    public void GenerateRamp()
    {
        Mesh mesh = BuildRampMesh();

        GameObject rampObj;
        if (cubePrefab != null)
        {
            rampObj = Instantiate(cubePrefab, transform);
            rampObj.name = "DescendingRamp";
            rampObj.transform.localPosition = Vector3.zero;
            rampObj.transform.localRotation = Quaternion.identity;
            rampObj.transform.localScale = Vector3.one;

            // Replace BoxCollider from the cube prefab so physics match the slope
            BoxCollider boxCol = rampObj.GetComponent<BoxCollider>();
            if (boxCol != null)
            {
                boxCol.enabled = false;
                Destroy(boxCol);
            }
        }
        else
        {
            rampObj = new GameObject("DescendingRamp");
            rampObj.transform.SetParent(transform, false);
        }

        MeshFilter meshFilter = rampObj.GetComponent<MeshFilter>();
        if (meshFilter == null) meshFilter = rampObj.AddComponent<MeshFilter>();
        meshFilter.mesh = mesh;

        MeshCollider meshCollider = rampObj.GetComponent<MeshCollider>();
        if (meshCollider == null) meshCollider = rampObj.AddComponent<MeshCollider>();
        meshCollider.sharedMesh = mesh;

        MeshRenderer rend = rampObj.GetComponent<MeshRenderer>();
        if (rend == null) rend = rampObj.AddComponent<MeshRenderer>();

    }

    private Mesh BuildRampMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "DescendingRampMesh";

        float hw = width * 0.5f;
        float hl = length * 0.5f;

        Vector3 blb = new Vector3(-hw, 0f, -hl);
        Vector3 brb = new Vector3(hw, 0f, -hl);
        Vector3 blt = new Vector3(-hw, height, -hl);
        Vector3 brt = new Vector3(hw, height, -hl);
        Vector3 flb = new Vector3(-hw, 0f, hl);
        Vector3 frb = new Vector3(hw, 0f, hl);

        Vector3[] vertices = new Vector3[]
        {
            blt, flb, frb, brt, // Slope
            blb, blt, brt, brb, // Back wall
            blb, brb, frb, flb, // Bottom base
            blb, flb, blt,      // Left side
            brb, brt, frb       // Right side
        };

        Vector2[] uvs = new Vector2[]
        {
            new Vector2(0, 1), new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1),
            new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0),
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1),
            new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0)
        };

        int[] triangles = new int[]
        {
            0, 1, 2,   0, 2, 3,
            4, 5, 6,   4, 6, 7,
            8, 9, 10,  8, 10, 11,
            12, 13, 14,
            15, 16, 17
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}