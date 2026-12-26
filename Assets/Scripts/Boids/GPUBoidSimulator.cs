using UnityEngine;

public class GPUBoidSimulator : BoidSimulator
{
    private uint boidCount;
    int mainFuncKernelIndex;
    int updateBufferFuncKernelIndex;
    private ComputeShader compute;

    // Double buffering
    private ComputeBuffer rPositionBuffer;
    private ComputeBuffer rVelocityBuffer;
    private ComputeBuffer rRotationBuffer;

    public GPUBoidSimulator(ComputeShader compute)
    {
        this.compute = compute;
        mainFuncKernelIndex = compute.FindKernel("CSMain");
        updateBufferFuncKernelIndex = compute.FindKernel("UpdateBuffer");
    }
    public override void Dispose()
    {
        base.Dispose();
        rPositionBuffer.Dispose();
        rVelocityBuffer.Dispose();
        rRotationBuffer.Dispose();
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

        // Initial Data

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
        compute.SetBuffer(mainFuncKernelIndex, "_Positions", PositionBuffer);
        compute.SetBuffer(mainFuncKernelIndex, "_Velocities", VelocityBuffer);
        compute.SetBuffer(mainFuncKernelIndex, "_Rotations", RotationBuffer);
        compute.SetBuffer(mainFuncKernelIndex, "_rPositions", rPositionBuffer);
        compute.SetBuffer(mainFuncKernelIndex, "_rVelocities", rVelocityBuffer);
        compute.SetBuffer(mainFuncKernelIndex, "_rRotations", rRotationBuffer);

        // SwapBufferKernel
        compute.SetBuffer(updateBufferFuncKernelIndex, "_Positions", PositionBuffer);
        compute.SetBuffer(updateBufferFuncKernelIndex, "_Velocities", VelocityBuffer);
        compute.SetBuffer(updateBufferFuncKernelIndex, "_Rotations", RotationBuffer);
        compute.SetBuffer(updateBufferFuncKernelIndex, "_rPositions", rPositionBuffer);
        compute.SetBuffer(updateBufferFuncKernelIndex, "_rVelocities", rVelocityBuffer);
        compute.SetBuffer(updateBufferFuncKernelIndex, "_rRotations", rRotationBuffer);

        compute.SetInt("_BoidCount", (int)boidCount);

        float[] screenMin = new float[2] { data.worldBounds.min.x, data.worldBounds.min.y };
        float[] screenMax = new float[2] { data.worldBounds.max.x, data.worldBounds.max.y };

        compute.SetFloats("_ScreenMin", screenMin);
        compute.SetFloats("_ScreenMax", screenMax);
    }

    public override void Update(BoidUpdateData data)
    {
        compute.SetFloats("_TargetPosition", new float[2] { data.targetPosition.x, data.targetPosition.y });
        compute.SetFloat("_MoveToTargetWeight", data.targetFollow.weight);
        compute.SetInt("_MoveToTarget", data.moveToTarget ? 1 : 0);
        compute.SetFloat("_DeltaTime", data.deltaTime);
        compute.SetFloat("_MaxSpeed", data.maxSpeed);
        compute.SetFloat("_MaxForce", data.maxForce);
        compute.SetFloat("_ViewDistance", data.viewDistance);
        compute.SetFloat("_SeperationWeigth", data.seperation.weight);
        compute.SetFloat("_AlignmentWeigth", data.alignment.weight);
        compute.SetFloat("_CohesionWeigth", data.cohension.weight);
        compute.SetFloat("_SeperationRange", data.seperation.range);
        compute.SetFloat("_AlignmentRange", data.alignment.range);
        compute.SetFloat("_CohesionRange", data.cohension.range);


        int threadGroups = Mathf.CeilToInt(boidCount / 64f);
        compute.Dispatch(updateBufferFuncKernelIndex, threadGroups, 1, 1);
        compute.Dispatch(mainFuncKernelIndex, threadGroups, 1, 1);
    }

    public override void DrawGizmos() { }
}
