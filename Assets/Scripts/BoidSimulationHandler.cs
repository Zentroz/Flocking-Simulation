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

    [Header("Simulation Settings")]
    public SimulationMode simulationMode;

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

        m_Simulator.Setup(data);
        m_Renderer.Setup(boidCount, m_Simulator.PositionBuffer, m_Simulator.RotationBuffer);
    }

    private void Update()
    {
        BoidUpdateData data;
        data.deltaTime = Time.deltaTime;
        data.maxSpeed = maxSpeed;
        data.maxForce = maxForce;
        data.viewDistance = viewDistance;
        data.seperation = seperation;
        data.alignment = alignment;
        data.cohension = cohension;

        m_Simulator?.Update(data);
        m_Renderer?.Draw();
    }

    private void OnDrawGizmos()
    {
        m_Simulator?.DrawGizmos();
    }
}