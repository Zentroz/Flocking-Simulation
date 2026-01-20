using UnityEngine;

public class GPUBoidSimulator : BoidSimulator
{
    private uint boidCount;
    int kernelIndex;
    int updateBufferKernelIndex;
    private ComputeShader compute;

    // Double buffering
    private ComputeBuffer rPositionBuffer;
    private ComputeBuffer rVelocityBuffer;
    private ComputeBuffer rRotationBuffer;
    private ComputeBuffer gridCells;
    private ComputeBuffer cellBoids;

    private Vector2Int[] grid;

    public GPUBoidSimulator(ComputeShader compute)
    {
        this.compute = compute;
        kernelIndex = compute.FindKernel("CSMain");
        updateBufferKernelIndex = compute.FindKernel("UpdateBuffer");
    }
    public override void Dispose()
    {
        base.Dispose();
        rPositionBuffer.Dispose();
        rVelocityBuffer.Dispose();
        rRotationBuffer.Dispose();
        gridCells.Dispose();
        cellBoids.Dispose();
    }

    public override void Setup(BoidSetupData data)
    {
        boidCount = data.boidCount;

        m_Positions = new Vector2[data.boidCount];
        m_Velocities = new Vector2[data.boidCount];
        m_Rotations = new float[data.boidCount];

        // Buffers
        PositionBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        VelocityBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        RotationBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float), ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        rPositionBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        rVelocityBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        rRotationBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float), ComputeBufferType.Structured, ComputeBufferMode.Immutable);

        // Spatial Grid
        gridCells = new ComputeBuffer((int)data.boidCount, sizeof(int) * 2, ComputeBufferType.Structured, ComputeBufferMode.Immutable);
        cellBoids = new ComputeBuffer((int)data.boidCount, sizeof(uint), ComputeBufferType.Structured, ComputeBufferMode.Immutable);

        // Initial Data

        // Grid data
        BuildGrid();

        // Boids data
        for (uint i = 0; i < data.boidCount; i++)
        {
            m_Positions[i] = new Vector2(Random.Range(-1f, 1f) * 17, Random.Range(-1f, 1f) * 10);
            m_Velocities[i] = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            m_Rotations[i] = 0;
        }

        PositionBuffer.SetData(m_Positions);
        VelocityBuffer.SetData(m_Velocities);
        RotationBuffer.SetData(m_Rotations);
        rPositionBuffer.SetData(m_Positions);
        rVelocityBuffer.SetData(m_Velocities);
        rRotationBuffer.SetData(m_Rotations);

        // Simulation Kernal
        compute.SetBuffer(kernelIndex, "_Positions", PositionBuffer);
        compute.SetBuffer(kernelIndex, "_Velocities", VelocityBuffer);
        compute.SetBuffer(kernelIndex, "_Rotations", RotationBuffer);
        compute.SetBuffer(kernelIndex, "_rPositions", rPositionBuffer);
        compute.SetBuffer(kernelIndex, "_rVelocities", rVelocityBuffer);
        compute.SetBuffer(kernelIndex, "_rRotations", rRotationBuffer);

        // SwapBufferKernel
        compute.SetBuffer(updateBufferKernelIndex, "_Positions", PositionBuffer);
        compute.SetBuffer(updateBufferKernelIndex, "_Velocities", VelocityBuffer);
        compute.SetBuffer(updateBufferKernelIndex, "_Rotations", RotationBuffer);
        compute.SetBuffer(updateBufferKernelIndex, "_rPositions", rPositionBuffer);
        compute.SetBuffer(updateBufferKernelIndex, "_rVelocities", rVelocityBuffer);
        compute.SetBuffer(updateBufferKernelIndex, "_rRotations", rRotationBuffer);

        compute.SetInt("_BoidCount", (int)boidCount);
        Bounds screenBound = new Bounds(Vector3.zero, new Vector3(36, 20, 0));

        float[] screenMin = new float[2] { screenBound.min.x, screenBound.min.y };
        float[] screenMax = new float[2] { screenBound.max.x, screenBound.max.y };

        compute.SetFloats("_ScreenMin", screenMin);
        compute.SetFloats("_ScreenMax", screenMax);
    }

    public override void Update(BoidUpdateData data)
    {
        compute.SetFloat("_DeltaTime", data.deltaTime);
        compute.SetFloat("_MaxSpeed", data.maxForce);
        compute.SetFloat("_MaxForce", data.maxForce);
        compute.SetFloat("_ViewDistance", data.viewDistance);
        compute.SetFloat("_SeperationWeigth", data.seperation.weight);
        compute.SetFloat("_AlignmentWeigth", data.alignment.weight);
        compute.SetFloat("_CohesionWeigth", data.cohension.weight);
        compute.SetFloat("_SeperationRange", data.seperation.range);
        compute.SetFloat("_AlignmentRange", data.alignment.range);
        compute.SetFloat("_CohesionRange", data.cohension.range);


        int threadGroups = Mathf.CeilToInt(boidCount / 64f);
        compute.Dispatch(updateBufferKernelIndex, threadGroups, 1, 1);
        compute.Dispatch(kernelIndex, threadGroups, 1, 1);
    }

    private void BuildGrid()
    {
        int cellCountX = 9;
        int cellCountY = 5;

        grid = new Vector2Int[cellCountX * cellCountY * 4];

        for (int x = -cellCountX; x <= cellCountX; x++)
        {
            for (int y = -cellCountY; y <= cellCountY; y++)
            {
                int index = (y + cellCountY) * cellCountX + (x + cellCountX);
                grid[index] = new Vector2Int(x, y);
            }
        }
    }

    private Vector2Int WorldToCell(Vector3 position)
    {
        int cellSize = 2;

        int x = Mathf.FloorToInt(position.x / cellSize);
        int y = Mathf.FloorToInt(position.y / cellSize);

        return new Vector2Int(x, y);
    }

    private Vector2Int WorldCellToArray(Vector2Int cell)
    {
        int cellCountX = 9;
        int cellCountY = 5;
        return new Vector2Int(cell.x + cellCountX, cell.y + cellCountY);
    }

    public override void DrawGizmos()
    {
        int cellCountX = 9;
        int cellCountY = 5;
        int cellSize = 2;

        for (int x = -cellCountX; x <= cellCountX; x++)
        {
            for (int y = -cellCountY; y <= cellCountY; y++)
            {
                int index = y * cellCountX + x;
                Gizmos.DrawWireCube(new Vector3(x, y, 0) * cellSize, Vector3.one * cellSize);
            }
        }
    }
}
