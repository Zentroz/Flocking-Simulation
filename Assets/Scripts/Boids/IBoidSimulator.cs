using UnityEngine;

[System.Serializable]
public struct FlockRuleParamters
{
    public float range;
    // [Range(0f, 2f)]
    [Min(0f)]
    public float weight;
}
public struct Boid
{
    public Vector2 position;
    public Vector2 velocity;
    public float rotation;

    public Boid(Vector2 position, Vector2 velocity, float rotation)
    {
        this.position = position;
        this.velocity = velocity;
        this.rotation = rotation;
    }
}
public struct BoidSetupData
{
    public uint boidCount;
    public Bounds worldBounds;
}
public struct BoidUpdateData
{
    public Bounds worldBounds;

    // Target
    public Vector2 targetPosition;
    public bool moveToTarget;
    public FlockRuleParamters targetFollow;

    // Time
    public float deltaTime;

    // Boids Paramter
    public float maxSpeed;
    public float maxForce;
    public float viewDistance;
    public FlockRuleParamters seperation;
    public FlockRuleParamters alignment;
    public FlockRuleParamters cohension;
}

public abstract class BoidSimulator
{
    // Boid Data
    protected Vector2[] m_Positions;
    protected Vector2[] m_Velocities;
    protected float[] m_Rotations;

    // Boid Buffers
    public ComputeBuffer PositionBuffer { get; protected set; }
    public ComputeBuffer VelocityBuffer { get; protected set; }
    public ComputeBuffer RotationBuffer { get; protected set; }

    public abstract void Setup(BoidSetupData data);
    public abstract void Update(BoidUpdateData data);
    public virtual void Dispose()
    {
        m_Positions = null;
        m_Velocities = null;
        m_Rotations = null;

        PositionBuffer.Dispose();
        VelocityBuffer.Dispose();
        RotationBuffer.Dispose();
    }
    public abstract void DrawGizmos();
}