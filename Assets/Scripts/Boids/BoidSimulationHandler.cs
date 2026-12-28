using UnityEngine;

public class BoidSimulationHandler : MonoBehaviour
{
    public enum SimulationMode { CPU, GPU };

    [Header("Boid Settings")]
    public float maxSpeed;
    public float maxForce;
    public float viewDistance;
    public FlockRuleParamters seperation;
    public FlockRuleParamters alignment;
    public FlockRuleParamters cohension;
    public bool followMouse;
    public FlockRuleParamters follow;

    private uint _boidCount;
    private float _seperationStrength;
    private float _alignmentStrength;
    private float _cohesionStrength;
    public uint BoidCount => _boidCount;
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
    public uint startBoidCount;
    public uint minBoidCount;
    public uint maxBoidCount;
    public SimulationMode simulationMode;
    public Bounds worldBounds;
    public GameObject obstacles;
    private BoidSimulator m_Simulator;

    private BoidRenderer m_Renderer;
    private bool stopOnNextFrame;

    [Header("GPU Simulation Assets")]
    public ComputeShader computeShader;
    public ComputeShader preSimComputeShader;

    private void Awake()
    {
        m_Renderer = FindAnyObjectByType<BoidRenderer>();
        _boidCount = startBoidCount;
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
    public void RestartSimulation()
    {
        CreateSimulation();
    }
    public void StopSimulation()
    {
        stopOnNextFrame = true;
    }

    private void OnDisable()
    {
        m_Simulator?.Dispose();
        m_Renderer?.Dispose();

        stopOnNextFrame = true;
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
        data.boidCount = _boidCount;
        data.worldBounds = worldBounds;

        m_Simulator.Setup(data);
        m_Renderer.Setup(_boidCount, m_Simulator.PositionBuffer, m_Simulator.RotationBuffer);
    }

    private void Update()
    {
        if (stopOnNextFrame)
        {
            m_Simulator?.Dispose();
            m_Renderer?.Dispose();

            m_Simulator = null;
            stopOnNextFrame = false;

            return;
        }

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

        if (m_Simulator != null)
        {
            m_Simulator.Update(data);
            m_Renderer.Draw();
        }
    }

    public void SetBoidCount(uint count)
    {
        _boidCount = (uint)Mathf.Clamp(count, minBoidCount, maxBoidCount);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(worldBounds.center, worldBounds.extents * 2);

        m_Simulator?.DrawGizmos();
    }
}