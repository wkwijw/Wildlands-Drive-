using UnityEngine;

[DisallowMultipleComponent]
public class MountainWorldBuilder : MonoBehaviour
{
    [Header("World size")]
    [Min(100f)] public float worldSize = 600f;
    [Range(33, 257)] public int resolution = 129;
    [Min(0)] public int treeCount = 220;
    public int randomSeed = 27;

    private bool built;
    private Material groundMaterial;
    private Material roadMaterial;
    private Material treeMaterial;
    private Material trunkMaterial;
    private Material waterMaterial;

    public void Build()
    {
        if (built) return;
        built = true;

        groundMaterial =
            CreateMaterial(new Color(0.20f, 0.34f, 0.18f));

        roadMaterial =
            CreateMaterial(new Color(0.12f, 0.12f, 0.13f));

        treeMaterial =
            CreateMaterial(new Color(0.08f, 0.25f, 0.11f));

        trunkMaterial =
            CreateMaterial(new Color(0.24f, 0.15f, 0.08f));

        waterMaterial =
            CreateMaterial(new Color(0.08f, 0.30f, 0.42f));

        BuildTerrain();
        BuildRoad();
        BuildForest();
        BuildLake();
    }

    public float GetHeight(float x, float z)
    {
        float broad = Mathf.PerlinNoise(
            (x + 900f) * 0.0045f,
            (z + 900f) * 0.0045f
        );

        float detail = Mathf.PerlinNoise(
            (x + 170f) * 0.018f,
            (z + 170f) * 0.018f
        );

        float ridge = 1f - Mathf.Abs(
            2f * Mathf.PerlinNoise(
                (x - 300f) * 0.006f,
                (z + 500f) * 0.006f
            ) - 1f
        );

        float height =
            3f + broad * 19f + detail * 3f + ridge * 25f;

        float roadZ = GetRoadZ(x);

        float valley = Mathf.Exp(
            -Mathf.Pow((z - roadZ) / 34f, 2f)
        );

        height = Mathf.Lerp(
            height,
            5f + Mathf.Sin(x * 0.012f) * 1.5f,
            valley * 0.88f
        );

        return height;
    }

    public float GetRoadZ(float x)
    {
        return Mathf.Sin(x * 0.009f) * 25f +
               Mathf.Sin(x * 0.021f) * 7f;
    }

    private void BuildTerrain()
    {
        int side = Mathf.Max(33, resolution);

        Vector3[] vertices = new Vector3[side * side];
        Vector2[] uv = new Vector2[vertices.Length];

        int[] triangles =
            new int[(side - 1) * (side - 1) * 6];

        int index = 0;

        for (int z = 0; z < side; z++)
        {
            for (int x = 0; x < side; x++)
            {
                float worldX =
                    ((float)x / (side - 1) - 0.5f) * worldSize;

                float worldZ =
                    ((float)z / (side - 1) - 0.5f) * worldSize;

                int vertexIndex = z * side + x;

                vertices[vertexIndex] = new Vector3(
                    worldX,
                    GetHeight(worldX, worldZ),
                    worldZ
                );

                uv[vertexIndex] = new Vector2(
                    (float)x / (side - 1),
                    (float)z / (side - 1)
                );

                if (x < side - 1 && z < side - 1)
                {
                    int a = vertexIndex;
                    int b = vertexIndex + side;
                    int c = vertexIndex + 1;
                    int d = vertexIndex + side + 1;

                    triangles[index++] = a;
                    triangles[index++] = b;
                    triangles[index++] = c;

                    triangles[index++] = c;
                    triangles[index++] = b;
                    triangles[index++] = d;
                }
            }
        }

        Mesh mesh = new Mesh
        {
            name = "Generated Mountain Terrain"
        };

        mesh.indexFormat = vertices.Length > 65000
            ? UnityEngine.Rendering.IndexFormat.UInt32
            : UnityEngine.Rendering.IndexFormat.UInt16;

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject terrain =
            new GameObject("Mountain Terrain");

        terrain.transform.SetParent(transform, false);

        terrain.AddComponent<MeshFilter>().sharedMesh = mesh;

        terrain.AddComponent<MeshRenderer>()
            .sharedMaterial = groundMaterial;

        terrain.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private void BuildRoad()
    {
        const int segments = 240;
        const float roadWidth = 9f;

        Vector3[] vertices =
            new Vector3[(segments + 1) * 2];

        Vector2[] uv = new Vector2[vertices.Length];

        int[] triangles = new int[segments * 6];
        int triangleIndex = 0;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;

            float x = Mathf.Lerp(
                -worldSize * 0.48f,
                worldSize * 0.48f,
                t
            );

            float z = GetRoadZ(x);

            float nextZ = GetRoadZ(
                Mathf.Min(x + 1f, worldSize * 0.48f)
            );

            Vector3 forward = new Vector3(
                1f,
                0f,
                nextZ - z
            ).normalized;

            Vector3 side =
                Vector3.Cross(Vector3.up, forward).normalized;

            float y = GetHeight(x, z) + 0.28f;

            vertices[i * 2] =
                new Vector3(x, y, z) -
                side * (roadWidth * 0.5f);

            vertices[i * 2 + 1] =
                new Vector3(x, y, z) +
                side * (roadWidth * 0.5f);

            uv[i * 2] = new Vector2(0f, t * 25f);
            uv[i * 2 + 1] = new Vector2(1f, t * 25f);

            if (i < segments)
            {
                int a = i * 2;
                int b = a + 2;
                int c = a + 1;
                int d = a + 3;

                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;

                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = d;
            }
        }

        Mesh roadMesh = new Mesh
        {
            name = "Mountain Road Mesh"
        };

        roadMesh.vertices = vertices;
        roadMesh.uv = uv;
        roadMesh.triangles = triangles;

        roadMesh.RecalculateNormals();
        roadMesh.RecalculateBounds();

        GameObject road =
            new GameObject("Mountain Road");

        road.transform.SetParent(transform, false);

        road.AddComponent<MeshFilter>().sharedMesh = roadMesh;

        road.AddComponent<MeshRenderer>()
            .sharedMaterial = roadMaterial;

        road.AddComponent<MeshCollider>().sharedMesh = roadMesh;
    }

    private void BuildForest()
    {
        Random.State oldState = Random.state;

        Random.InitState(randomSeed);

        for (int i = 0; i < treeCount; i++)
        {
            float x = Random.Range(
                -worldSize * 0.47f,
                worldSize * 0.47f
            );

            float z = Random.Range(
                -worldSize * 0.47f,
                worldSize * 0.47f
            );

            if (Mathf.Abs(z - GetRoadZ(x)) < 17f)
                continue;

            float y = GetHeight(x, z);
            float height = Random.Range(3.5f, 7.5f);

            GameObject trunk =
                GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            trunk.name = "Tree Trunk";

            trunk.transform.SetParent(transform, true);

            trunk.transform.position =
                new Vector3(x, y + height * 0.35f, z);

            trunk.transform.localScale =
                new Vector3(0.35f, height * 0.35f, 0.35f);

            trunk.GetComponent<Renderer>().sharedMaterial =
                trunkMaterial;

            Collider trunkCollider =
                trunk.GetComponent<Collider>();

            if (trunkCollider != null)
                Destroy(trunkCollider);

            GameObject crown =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            crown.name = "Tree Crown";

            crown.transform.SetParent(transform, true);

            crown.transform.position =
                new Vector3(x, y + height * 0.85f, z);

            float crownSize = Random.Range(2.1f, 3.2f);

            crown.transform.localScale =
                new Vector3(
                    crownSize,
                    crownSize * 1.25f,
                    crownSize
                );

            crown.GetComponent<Renderer>().sharedMaterial =
                treeMaterial;

            Collider crownCollider =
                crown.GetComponent<Collider>();

            if (crownCollider != null)
                Destroy(crownCollider);
        }

        Random.state = oldState;
    }

    private void BuildLake()
    {
        GameObject lake =
            GameObject.CreatePrimitive(PrimitiveType.Plane);

        lake.name = "Mountain Lake";

        lake.transform.SetParent(transform, true);

        lake.transform.position =
            new Vector3(145f, 8f, 145f);

        lake.transform.localScale =
            new Vector3(18f, 1f, 13f);

        lake.GetComponent<Renderer>().sharedMaterial =
            waterMaterial;

        Collider lakeCollider =
            lake.GetComponent<Collider>();

        if (lakeCollider != null)
            Destroy(lakeCollider);
    }

    private static Material CreateMaterial(Color color)
    {
        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }
}