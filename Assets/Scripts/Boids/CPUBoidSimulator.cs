using System.Collections.Generic;
using UnityEngine;

public class CPUBoidSimulator : BoidSimulator
{
    private const int MaxBoidsSampleCount = 12;

    private SpatialGrid<uint> boidGrid;
    private SpatialGrid<bool> obstacleGrid;
    private const float BoidSpatialGridCellSize = 8;
    private const float SpatialGridCellSize = 4;

    private List<uint> boidsQueryResult;

    private uint boidCount;

    public override void DrawGizmos() { }

    public override void Setup(BoidSetupData data)
    {
        boidGrid = new(BoidSpatialGridCellSize);
        obstacleGrid = new(SpatialGridCellSize);

        boidsQueryResult = new();

        boidCount = data.boidCount;

        m_Positions = new Vector2[data.boidCount];
        m_Velocities = new Vector2[data.boidCount];
        m_Rotations = new float[data.boidCount];

        PositionBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
        VelocityBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float) * 2, ComputeBufferType.Structured, ComputeBufferMode.Dynamic);
        RotationBuffer = new ComputeBuffer((int)data.boidCount, sizeof(float), ComputeBufferType.Structured, ComputeBufferMode.Dynamic);

        for (uint i = 0; i < data.boidCount; i++)
        {
            m_Positions[i] = Vector2.zero;
            m_Velocities[i] = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
            m_Rotations[i] = 0;
        }

        PositionBuffer.SetData(m_Positions);
        VelocityBuffer.SetData(m_Velocities);
        RotationBuffer.SetData(m_Rotations);

        int cellCountX = Mathf.RoundToInt((data.worldBounds.extents.x + SpatialGridCellSize) / SpatialGridCellSize);
        int cellCountY = Mathf.RoundToInt((data.worldBounds.extents.y + SpatialGridCellSize) / SpatialGridCellSize);

        for (int x = -cellCountX; x < cellCountX; x++)
        {
            for (int y = -cellCountY; y < cellCountY; y++)
            {
                Vector2 center = new Vector2(x, y) * SpatialGridCellSize;

                RaycastHit2D hit = Physics2D.BoxCast(center, Vector2.one * SpatialGridCellSize * 0.5f, 0f, Vector2.down);

                bool hasObstacle = hit.collider != null;

                obstacleGrid.Add(center, hasObstacle);
            }
        }
    }
    public override void Update(BoidUpdateData data)
    {
        for (uint i = 0; i < boidCount; i++)
        {
            boidGrid.Add(m_Positions[i], i);
        }

        SimulateBoids(data);

        PositionBuffer.SetData(m_Positions);
        VelocityBuffer.SetData(m_Velocities);
        RotationBuffer.SetData(m_Rotations);

        boidGrid.Clear();
    }
    public override void Dispose()
    {
        base.Dispose();
    }

    private Vector2 ScreenWrap(Vector2 position, Bounds worldBounds)
    {
        if (worldBounds.Contains(position)) return position;

        Vector2 newPosition = position;

        if (worldBounds.min.x > position.x) newPosition.x = worldBounds.max.x;
        else if (worldBounds.max.x < position.x) newPosition.x = worldBounds.min.x;

        if (worldBounds.min.y > position.y) newPosition.y = worldBounds.max.y;
        else if (worldBounds.max.y < position.y) newPosition.y = worldBounds.min.y;

        return newPosition;
    }

    private void SimulateBoids(BoidUpdateData data)
    {
        for (uint index = 0; index < boidCount; index++)
        {
            boidsQueryResult.Clear();
            boidGrid.Query(m_Positions[index], boidsQueryResult, data.viewDistance);

            Boid boid = new Boid(m_Positions[index], m_Velocities[index], m_Rotations[index]);

            Vector2 totalSeperation = Vector3.zero;
            Vector2 totalAlignment = Vector3.zero;
            Vector2 totalCohesion = Vector3.zero;

            int seperationCount = 0;
            int alignmentCount = 0;
            int cohesionCount = 0;

            int nearbySampleCount = 0;

            foreach (uint i in boidsQueryResult)
            {
                if (i == index) continue;
                if (nearbySampleCount >= MaxBoidsSampleCount) break;
                if (Vector2.SqrMagnitude(m_Positions[i] - m_Positions[index]) >= data.viewDistance * data.viewDistance) continue;

                nearbySampleCount++;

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
            if (data.moveToTarget)
            {
                Vector2 dirToTarget = (data.targetPosition - m_Positions[index]).normalized;
                steerForce += dirToTarget * data.targetFollow.weight;
            }

            if (obstacleGrid.HasInRange(m_Positions[index], data.viewDistance) &&
                FindObstacleAvoidanceDirection(m_Positions[index], m_Velocities[index], m_Rotations[index], data.viewDistance, out Vector2 avoidDir, out float distanceFromObstacle)
                )
            {
                steerForce = avoidDir * data.maxForce;
            }

            steerForce = Vector2.ClampMagnitude(steerForce, data.maxForce);

            float mass = 1f;
            Vector2 acceleration = steerForce / mass;

            boid.velocity += acceleration * data.deltaTime;
            boid.velocity = Vector2.ClampMagnitude(boid.velocity, data.maxSpeed);

            boid.position += boid.velocity * data.deltaTime;
            boid.position = ScreenWrap(boid.position, data.worldBounds);

            Vector2 rotationDir = boid.velocity.normalized;
            boid.rotation = Mathf.Atan2(rotationDir.y, rotationDir.x) - (90f * Mathf.Deg2Rad);

            m_Positions[index] = boid.position;
            m_Velocities[index] = boid.velocity;
            m_Rotations[index] = boid.rotation;
        }
    }

    private bool FindObstacleAvoidanceDirection(Vector2 position, Vector2 velocity, float rotation, float viewDistance, out Vector2 avoidDir, out float distanceFromObstacle)
    {
        bool hasObstacle = false;
        float distance = 0;
        float obstacleLocalDirectionSign = 0;

        float fov = 30f;
        float angleStep = 30f;

        for (int i = 0; i < 3; i++)
        {
            float angle = fov - i * angleStep;
            float rad = rotation + angle * Mathf.Deg2Rad;

            Vector2 dir = new Vector2(Mathf.Cos(rad + Mathf.PI / 2f), Mathf.Sin(rad + Mathf.PI / 2f));

            RaycastHit2D hit = Physics2D.Raycast(position, dir, viewDistance);

            if (hit.collider != null)
            {
                Debug.DrawLine(position, position + dir * viewDistance, Color.red);

                if (angle != 0)
                {
                    // If obstacle is on either direction the avoid dir will be 90 deg to the boid in opposite side
                    hasObstacle = true;
                    obstacleLocalDirectionSign = Mathf.Sign(angle);
                    distance = hit.distance;
                    break;
                }
                else
                {
                    // If breaks at 0, the avoid direction will be -90 from the forward angle
                    // Checking directional obstacles raycast will give correct avoid direction

                    float radLeft = rotation + angle - 90 * Mathf.Deg2Rad;
                    float radRight = rotation + angle + 90 * Mathf.Deg2Rad;

                    Vector2 dirLeft = new Vector2(Mathf.Cos(radLeft + Mathf.PI / 2f), Mathf.Sin(radLeft + Mathf.PI / 2f));
                    Vector2 dirRight = new Vector2(Mathf.Cos(radRight + Mathf.PI / 2f), Mathf.Sin(radRight + Mathf.PI / 2f));

                    RaycastHit2D hitLeft = Physics2D.Raycast(position, dirLeft, viewDistance);
                    RaycastHit2D hitRight = Physics2D.Raycast(position, dirRight, viewDistance);

                    if ((hitLeft.collider != null && hitRight.collider != null) || (hitLeft.collider == null && hitRight.collider == null))
                        continue;

                    hasObstacle = true;
                    distance = hitLeft.distance;

                    if (hitLeft.collider != null)
                    {
                        obstacleLocalDirectionSign = -1;
                    }
                    else if (hitLeft.collider != null)
                    {
                        obstacleLocalDirectionSign = 1;
                    }
                }
            }
        }

        if (!hasObstacle)
        {
            avoidDir = Vector2.zero;
            distanceFromObstacle = 0;

            return false;
        }

        // Goes to the perpendicular of forward angle
        // goes either left or right based on which direction obstacle is
        float avoidAngle = rotation - 90f * obstacleLocalDirectionSign * Mathf.Deg2Rad;
        avoidDir = new Vector2(Mathf.Cos(avoidAngle + Mathf.PI / 2f), Mathf.Sin(avoidAngle + Mathf.PI / 2f));
        distanceFromObstacle = distance;

        Debug.DrawLine(position, position + avoidDir * viewDistance, Color.yellow);
        return true;
    }
}