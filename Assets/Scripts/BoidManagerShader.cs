using UnityEngine;
/*
public class BoidManagerShader : MonoBehaviour
{
    struct Boid
    {
        public Vector3 worldPos;
        public Vector3 direction;
        public Vector3 velocity;
        public Vector4 worldRot;
    }

    struct HitData
    {
        public Vector3 position;
        public Vector3 hitPoint;
        public Vector3 right;
    }

    [Header("Boids")]
    public int boidCount = 100;
    public float viewDistance = 2.5f;
    public float avoidDistance = 6f;

    [Header("Boids Settings")]
    public float minSpeed = 2f;
    public float maxSpeed = 6f;
    public float steerForce = 2f;

    [Header("Shader")]
    private Mesh mesh;
    public Material mat;
    [SerializeField] private ComputeShader boidComputeShader;
    private ComputeBuffer boidsBuffer;
    private ComputeBuffer argsBuffer;
    // private ComputeBuffer hitBuffer;
    private Bounds bounds;

    // private HitData[] hitData;

    private uint[] args = new uint[5];
    private int kernelIndex;

    private Camera cam;

    [Header("ObstacleMap")]
    public Grid grid;
    public Vector2Int size;
    private Texture obstacleMap;


    Boid[] boidsArr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kernelIndex = boidComputeShader.FindKernel("CSMain");

        cam = Camera.main;

        mesh = CreateTriangleMesh();

        args[0] = mesh.GetIndexCount(0);
        args[1] = (uint)boidCount;
        args[2] = mesh.GetIndexStart(0);
        args[3] = mesh.GetBaseVertex(0);
        args[4] = 0;

        argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);

        argsBuffer.SetData(args);

        // Create initial boid matrices
        Boid[] boids = new Boid[boidCount];

        boidsBuffer = new ComputeBuffer(boidCount, sizeof(float) * 13);

        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector2(0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

        for (int i = 0; i < boidCount; i++)
        {
            Boid boid = new Boid();

            Vector3 randomPos = new Vector3(Random.Range(bottomLeft.x, topRight.x), Random.Range(bottomLeft.y, topRight.y), 0f);
            boid.worldPos = randomPos;

            Vector3 randomDirection = Random.insideUnitCircle.normalized;
            boid.direction = randomDirection;

            boid.velocity = randomDirection * minSpeed;

            Quaternion rotationToSend = Quaternion.Euler(0, 0, 150);
            boid.worldRot = new Vector4(rotationToSend.x, rotationToSend.y, rotationToSend.z, rotationToSend.w); ;
            boids[i] = boid;
        }

        boidsBuffer.SetData(boids);

        boidComputeShader.SetBuffer(0, "_Boids", boidsBuffer);
        mat.SetBuffer("_Boids", boidsBuffer);

        boidComputeShader.SetFloat("_MinSpeed", minSpeed);
        boidComputeShader.SetFloat("_MaxSpeed", maxSpeed);
        boidComputeShader.SetFloat("_ViewDist", viewDistance);
        boidComputeShader.SetFloat("_AvoidDist", avoidDistance);
        boidComputeShader.SetFloat("_SteerForce", steerForce);
        boidComputeShader.SetInt("_Size", boidCount);
        boidComputeShader.SetFloats("_MapGridSizeX", size.x);
        boidComputeShader.SetFloats("_MapGridSizeY", size.y);
        boidComputeShader.SetFloat("_CellSize", grid.cellSize.x);

        bounds = new Bounds(Vector3.zero, new Vector3(500, 500, 500));

        obstacleMap = ObstacleMapGenerator.Generate(grid, size);

        boidComputeShader.SetTexture(0, "_ObstacleMap", obstacleMap);

        // hitBuffer = new ComputeBuffer(boidCount, sizeof(float) * 9);
        // hitData = new HitData[boidCount];

        // hitBuffer.SetData(hitData);

        // boidComputeShader.SetBuffer(0, "_HitData", hitBuffer);
    }

    // Update is called once per frame
    void Update()
    {
        boidComputeShader.SetFloat("_DeltaTime", Time.deltaTime);

        int threadGroups = Mathf.CeilToInt(boidCount / 64f);
        boidComputeShader.Dispatch(kernelIndex, threadGroups, 1, 1);

        // hitBuffer.GetData(hitData);

        Graphics.DrawMeshInstancedIndirect(mesh, 0, mat, bounds, argsBuffer);
    }

    private void OnDestroy()
    {
        if (boidsBuffer != null) boidsBuffer.Release();
        if (argsBuffer != null) argsBuffer.Release();
        // if (hitBuffer != null) hitBuffer.Release();
    }
    Mesh CreateTriangleMesh()
    {
        Mesh mesh = new Mesh();
        mesh.vertices = new Vector3[]
        {
        new Vector3(0, 0.1f, 0),
        new Vector3(-0.05f, -0.05f, 0),
        new Vector3(0.05f, -0.05f, 0)
        };
        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateNormals();
        return mesh;
    }

    void OnDrawGizmos()
    {
        // if (hitBuffer != null)
        // {
        //     for (int i = 0; i < boidCount; i++)
        //     {
        //         HitData hit = hitData[i];
        //         Gizmos.DrawLine(hit.position, hit.hitPoint);
        //         // Gizmos.DrawLine(hit.position, hit.position + hit.right * 0.1f);
        //         // Gizmos.DrawLine(hit.position, hit.position - hit.right * 0.1f);
        //     }
        // }
    }
}
*/