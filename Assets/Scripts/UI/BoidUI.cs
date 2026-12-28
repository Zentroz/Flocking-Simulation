using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoidsUI : MonoBehaviour
{
    [SerializeField] private GameObject uiParent;
    [SerializeField] private TMP_Text simModeText;
    [SerializeField] private TMP_Text fpsText;
    private float lastFpsUpdateTime;
    private BoidSimulationHandler simulationHandler;

    [Header("Fields UI")]
    [SerializeField] private TMP_Text boidCountText;
    [SerializeField] private Slider boidCountSlider;
    [SerializeField] private float[] boidCounts;
    [SerializeField] private Slider seperationSlider;
    [SerializeField] private Slider alignmentSlider;
    [SerializeField] private Slider cohesionSlider;
    [SerializeField] private Toggle followToggle;

    void Start()
    {
        simulationHandler = FindAnyObjectByType<BoidSimulationHandler>();

        boidCountSlider?.onValueChanged.AddListener(OnBoidCountChange);
        seperationSlider?.onValueChanged.AddListener(OnSeperationStrengthChange);
        alignmentSlider?.onValueChanged.AddListener(OnAlignmentStrengthChange);
        cohesionSlider?.onValueChanged.AddListener(OnCohesionStrengthChange);
        followToggle?.onValueChanged.AddListener(OnFollowToggleChange);

        boidCountText.text = simulationHandler.BoidCount.ToString();
        boidCountSlider.value = (float)simulationHandler.BoidCount / (float)simulationHandler.maxBoidCount;

        UpdateSimMode();
    }

    void Update()
    {
        UpdateFPS();
    }

    private void UpdateSimMode()
    {
        simModeText.text = simulationHandler.simulationMode == BoidSimulationHandler.SimulationMode.CPU ? "CPU" : "GPU";
    }
    private void UpdateFPS()
    {
        if ((Time.time - lastFpsUpdateTime) < 1f) return;

        int fps = Mathf.RoundToInt(1f / Time.deltaTime);
        fpsText.text = fps.ToString();

        lastFpsUpdateTime = Time.time;
    }

    private void OnBoidCountChange(float value)
    {
        if (simulationHandler == null) return;

        int count = Mathf.RoundToInt(Mathf.Lerp(simulationHandler.minBoidCount, simulationHandler.maxBoidCount, boidCountSlider.value));

        simulationHandler.SetBoidCount((uint)count);
        boidCountText.text = count.ToString();
    }
    private void OnSeperationStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.SeperationStrength = value;
    }
    private void OnAlignmentStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.AlignmentStrength = value;
    }
    private void OnCohesionStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.CohesionStrength = value;
    }
    private void OnFollowToggleChange(bool value)
    {
        if (simulationHandler == null) return;
        simulationHandler.followMouse = value;
    }

    public void Show(bool show)
    {
        uiParent?.SetActive(show);
    }

    public void Switch()
    {
        simulationHandler?.ChangeSimulation();
        UpdateSimMode();
    }
    public void Restart()
    {
        simulationHandler?.RestartSimulation();
    }
    public void Stop()
    {
        simulationHandler?.StopSimulation();
    }
}