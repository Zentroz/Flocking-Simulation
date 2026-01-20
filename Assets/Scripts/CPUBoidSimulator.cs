using System.Collections.Generic;
using UnityEngine;

public class CPUBoidSimulator : BoidSimulator
{
    private uint boidCount;
    private Bounds screenBound;

    private float cellSize = 2;
    private SpatialGrid<uint> spatialGrid;

    private List<uint> nearbyIndices = new(12);
    private List<uint> queryResult = new();

    public override void DrawGizmos()
    {
        spatialGrid?.DrawGizmos();
    }

    public override void Setup(BoidSetupData data)
    {
        boidCount = data.boidCount;

        m_Positions = new Vector2[data.boidCount];
        m_Velocities = new Vector2[data.boidCount];
        m_Rotations = new float[data.boidCount];

        PositionBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
        VelocityBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
        RotationBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float), ComputeBufferType.Structured, ComputeBufferMode.Dynamic);

        for (uint i = 0; i < data.boidCount; i++)
        {
            m_Positions[i] = new Vector2(Random.Range(-1f, 1f) * 17, Random.Range(-1f, 1f) * 10);
            m_Velocities[i] = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            m_Rotations[i] = 0;
        }

        PositionBuffer.SetData(m_Positions);
        VelocityBuffer.SetData(m_Velocities);
        RotationBuffer.SetData(m_Rotations);

        spatialGrid = new SpatialGrid<uint>(cellSize);
        screenBound = new Bounds(Vector3.zero, new Vector3(36, 20, 0));
    }
    public override void Update(BoidUpdateData data)
    {
        SortBoidSpaces();

        for (uint i = 0; i < boidCount; i++)
        {
            SimulateBoid(i, data);
        }

        PositionBuffer.SetData(m_Positions);
        VelocityBuffer.SetData(m_Velocities);
        RotationBuffer.SetData(m_Rotations);
    }
    public override void Dispose()
    {
        base.Dispose();
    }

    private void GetNearbyBoids(uint index, float radius)
    {
        nearbyIndices.Clear();

        int range = Mathf.FloorToInt(radius / cellSize);
        spatialGrid.Query(m_Positions[index], queryResult, range);

        for (int i = 0; i < queryResult.Count; i++)
        {
            uint boidIndex = queryResult[i];

            if (boidIndex == index) continue;
            if (nearbyIndices.Count >= nearbyIndices.Capacity) break;

            Vector2 v = m_Positions[index] - m_Positions[boidIndex];
            float sqrDst = v.x * v.x + v.y * v.y;
            
            if (sqrDst < (radius * radius))
            {
                nearbyIndices.Add(boidIndex);
            }
        }
        
    }

    private Vector2 ScreenWrap(Vector2 position)
    {
        if (screenBound.Contains(position)) return position;

        Vector2 newPosition = position;

        if (screenBound.min.x > position.x) newPosition.x = screenBound.max.x;
        else if (screenBound.max.x < position.x) newPosition.x = screenBound.min.x;

        if (screenBound.min.y > position.y) newPosition.y = screenBound.max.y;
        else if (screenBound.max.y < position.y) newPosition.y = screenBound.min.y;

        return newPosition;
    }

    private void SimulateBoid(uint index, BoidUpdateData data)
    {
        GetNearbyBoids(index, data.viewDistance);

        Boid boid = new Boid(m_Positions[index], m_Velocities[index], m_Rotations[index]);

        Vector2 totalSeperation = Vector3.zero;
        Vector2 totalAlignment = Vector3.zero;
        Vector2 totalCohesion = Vector3.zero;

        int seperationCount = 0;
        int alignmentCount = 0;
        int cohesionCount = 0;

        foreach (uint i in nearbyIndices)
        {
            Boid item = new Boid(m_Positions[i], m_Velocities[i], m_Rotations[i]);

            Vector2 offset = item.position - boid.position;
            float sqrDst = offset.x * offset.x + offset.y * offset.y;

            if (sqrDst <= (data.seperation.range * data.seperation.range))
            {
                totalSeperation += boid.position - item.position;
                seperationCount++;
            }
            if (sqrDst <= (data.alignment.range * data.alignment.range))
            {
                totalAlignment += item.velocity;
                alignmentCount++;
            }
            if (sqrDst <= (data.cohension.range * data.cohension.range))
            {
                totalCohesion += item.position;
                cohesionCount++;
            }
        }

        Vector2 steerForce = Vector3.zero;

        if (alignmentCount > 0)
        {
            Vector2 avgAlignment = totalAlignment / alignmentCount;

            steerForce += avgAlignment * data.alignment.weight;
        }
        if (seperationCount > 0)
        {
            Vector2 avgSeperation = totalSeperation / seperationCount;

            steerForce += avgSeperation * data.seperation.weight;
        }
        if (cohesionCount > 0)
        {
            Vector2 avgCohesion = totalCohesion / cohesionCount;

            steerForce += (avgCohesion - boid.position) * data.cohension.weight;
        }

        steerForce = Vector2.ClampMagnitude(steerForce, data.maxForce);

        float mass = 1f;
        Vector2 acceleration = steerForce / mass;

        boid.velocity += acceleration * data.deltaTime;
        boid.velocity = Vector2.ClampMagnitude(boid.velocity, data.maxSpeed);

        boid.position += boid.velocity * data.deltaTime;
        boid.position = ScreenWrap(boid.position);

        Vector2 rotationDir = boid.velocity.normalized;
        boid.rotation = Mathf.Atan2(rotationDir.y, rotationDir.x) - (90f * Mathf.Deg2Rad);

        m_Positions[index] = boid.position;
        m_Velocities[index] = boid.velocity;
        m_Rotations[index] = boid.rotation;
    }

    private void SortBoidSpaces()
    {
        spatialGrid.Clear();

        for (uint i = 0; i < boidCount; i++)
        {
            spatialGrid.Add(m_Positions[i], i);
        }
    }
}