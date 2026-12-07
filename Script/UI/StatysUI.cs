using UnityEngine;
using TMPro;

public class StatysUI : MonoBehaviour
{
    public SimulationManager simManager;
    public TextMeshProUGUI statsText;

    private FrameTiming[] frameTimings = new FrameTiming[1];
    private float timer = 0f;

    void Update()
    {
        FrameTimingManager.CaptureFrameTimings();
        timer += Time.unscaledDeltaTime;

        if (timer >= 0.3f)
        {
            timer = 0f;

            float fps = 1f / Time.unscaledDeltaTime;
            float cpuTime = Time.unscaledDeltaTime * 1000f;
            float gpuTime = 0f;

            if (FrameTimingManager.GetLatestTimings(1, frameTimings) > 0)
            {
                cpuTime = (float)frameTimings[0].cpuFrameTime;
                gpuTime = (float)frameTimings[0].gpuFrameTime;
            }

            RadiationSimulation sim = simManager.GetSimulation();
            int particlesCount = sim.particleCount;
            int objectsCount = sim.objects.Count;

            statsText.text =
                "FPS: " + Mathf.RoundToInt(fps) + "\n" +
                "CPU: " + cpuTime.ToString("F1") + " мс\n" +
                "GPU: " + gpuTime.ToString("F1") + " мс\n" +
                "Частиц: " + particlesCount + "\n" +
                "Объектов: " + objectsCount;
        }
    }
}
