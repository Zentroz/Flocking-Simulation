using UnityEngine;

public class BoidSimulationHandler : MonoBehaviour
{
    public enum SimulationMode { CPU, GPU };

    [Header("Boid Settings")]
    public uint boidCount;
    public float maxSpeed;
    public float maxForce;
    public float viewDistance;
    public FlockRuleParamters seperation;
    public FlockRuleParamters alignment;
    public FlockRuleParamters cohension;
    public bool followMouse;
    public FlockRuleParamters follow;

    private float _seperationStrength;
    private float _alignmentStrength;
    private float _cohesionStrength;
    public float SeperationStrength
    {
        get
        {
            return _seperationStrength;
        }
        set
        {
            _seperationStrength = Mathf.Clamp01(value);
        }
    }
    public float AlignmentStrength
    {
        get
        {
            return _alignmentStrength;
        }
        set
        {
            _alignmentStrength = Mathf.Clamp01(value);
        }
    }
    public float CohesionStrength
    {
        get
        {
            return _cohesionStrength;
        }
        set
        {
            _cohesionStrength = Mathf.Clamp01(value);
        }
    }

    [Header("Simulation Settings")]
    public SimulationMode simulationMode;
    public Bounds worldBounds;
    public GameObject obstacles;
    private BoidSimulator m_Simulator;

    private BoidRenderer m_Renderer;

    [Header("GPU Simulation Assets")]
    public ComputeShader computeShader;
    public ComputeShader preSimComputeShader;

    private void Awake()
    {
        m_Renderer = FindAnyObjectByType<BoidRenderer>();
    }

    private void Start()
    {
        SeperationStrength = 1f;
        AlignmentStrength = 1f;
        CohesionStrength = 1f;

        CreateSimulation();
    }

    public void ChangeSimulation()
    {
        if (simulationMode == SimulationMode.CPU) simulationMode = SimulationMode.GPU;
        else simulationMode = SimulationMode.CPU;


        CreateSimulation();
    }

    private void OnDisable()
    {
        m_Simulator?.Dispose();
        m_Renderer?.Dispose();
    }

    public void CreateSimulation()
    {
        m_Simulator?.Dispose();
        m_Renderer?.Dispose();

        obstacles.SetActive(simulationMode == SimulationMode.CPU);

        switch (simulationMode)
        {
            case SimulationMode.CPU:
                m_Simulator = new CPUBoidSimulator();
                break;
            case SimulationMode.GPU:
                m_Simulator = new GPUBoidSimulator(computeShader);
                break;
        }

        BoidSetupData data;
        data.boidCount = boidCount;
        data.worldBounds = worldBounds;

        m_Simulator.Setup(data);
        m_Renderer.Setup(boidCount, m_Simulator.PositionBuffer, m_Simulator.RotationBuffer);
    }

    private void Update()
    {
        BoidUpdateData data = new()
        {
            worldBounds = worldBounds,
            // targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition),
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition),
            moveToTarget = followMouse,
            targetFollow = follow,
            deltaTime = Time.deltaTime,
            maxSpeed = maxSpeed,
            maxForce = maxForce,
            viewDistance = viewDistance,
            seperation = new()
            {
                range = seperation.range,
                weight = seperation.weight * SeperationStrength
            },
            cohension = new()
            {
                range = cohension.range,
                weight = cohension.weight * CohesionStrength
            },
            alignment = new()
            {
                range = alignment.range,
                weight = alignment.weight * AlignmentStrength
            }
        };

        m_Simulator?.Update(data);
        m_Renderer?.Draw();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(worldBounds.center, worldBounds.extents * 2);

        m_Simulator?.DrawGizmos();
    }
}