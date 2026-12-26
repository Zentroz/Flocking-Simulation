using UnityEngine;

public class BoidRenderer : MonoBehaviour
{
    [SerializeField] private float boidScale;
    [SerializeField] private Material boidMaterial;
    public Material BoidMaterial { get => boidMaterial; }
    private Mesh boidMesh;

    private Bounds bounds;

    private uint[] args = new uint[5];
    private ComputeBuffer argsBuffer;

    Mesh CreateTriangleMesh()
    {
        Mesh mesh = new Mesh();

        mesh.vertices = new Vector3[]
        {
            new Vector3(0, 2f, 0) * boidScale,
            new Vector3(-1f, -1f, 0) * boidScale,
            new Vector3(1f, -1f, 0) * boidScale
        };

        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateNormals();
        return mesh;
    }

    private void Awake()
    {
        boidMesh = CreateTriangleMesh();
        bounds = new Bounds(Vector3.zero, new Vector3(500, 500, 500));
    }

    public void Dispose()
    {
        argsBuffer?.Dispose();
    }

    public void Setup(uint boidCount, ComputeBuffer positionBuffer, ComputeBuffer rotationBuffer)
    {
        args[0] = boidMesh.GetIndexCount(0);
        args[1] = boidCount;
        args[2] = boidMesh.GetIndexStart(0);
        args[3] = boidMesh.GetBaseVertex(0);
        args[4] = 0;

        argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);

        argsBuffer.SetData(args);

        boidMaterial.SetBuffer("_BoidPositions", positionBuffer);
        boidMaterial.SetBuffer("_BoidRotations", rotationBuffer);
    }

    public void Draw()
    {
        Graphics.DrawMeshInstancedIndirect(boidMesh, 0, boidMaterial, bounds, argsBuffer);
    }
}