using TMPro;
using UnityEngine;

public class BoidsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    private float lastFpsUpdateTime;
    private BoidSimulationHandler simulationHandler;

    void Start()
    {
        simulationHandler = FindAnyObjectByType<BoidSimulationHandler>();
    }

    void Update()
    {
        UpdateFPS();
    }

    public void SwitchSimulation()
    {
        if (simulationHandler == null) return;
        simulationHandler.ChangeSimulation();
    }

    private void UpdateFPS()
    {
        if ((Time.time - lastFpsUpdateTime) < 1f) return;

        int fps = Mathf.RoundToInt(1f / Time.deltaTime);
        fpsText.text = fps.ToString();

        lastFpsUpdateTime = Time.time;
    }

    public void OnSeperationStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.SeperationStrength = value;
    }
    public void OnAlignmentStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.AlignmentStrength = value;
    }
    public void OnCohesionStrengthChange(float value)
    {
        if (simulationHandler == null) return;
        simulationHandler.CohesionStrength = value;
    }
}