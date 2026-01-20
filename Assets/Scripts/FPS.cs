using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    public TextMeshProUGUI fpsText;

    void Update()
    {
        float current = Time.frameCount / Time.time;

        fpsText.text = $"FPS : {current} /Per. Sec.";
    }
}
