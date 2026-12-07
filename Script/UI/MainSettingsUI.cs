using UnityEngine;
using TMPro;

public class MainSettingsUI : MonoBehaviour
{
    public SimulationManager simManager;
    public DosimeterManager dozManager;

    public TextMeshProUGUI istochnickText;
    public TextMeshProUGUI dozText;
    public GameObject panel;

    void Start()
    {
        dozManager.countZ = 2;
        dozManager.countX = Mathf.Clamp(dozManager.countX, 1, 4);
        dozManager.CreateDosimeters();

        UpdateTexts();
    }
    void Update()
    {
        if (ObjectInteraction.SelectObject != null)
        {
            panel.SetActive(false);
        }
        else
        {
            panel.SetActive(true);
        }
    }
    void UpdateTexts()
    {
        istochnickText.text = "Частицы: " + simManager.particlesCount;
        int totalDoz = dozManager.countX * dozManager.countZ;
        dozText.text = "Дозиметры: " + totalDoz;
    }

    public void IstPlus()
    {
        int newCount = Mathf.Clamp(simManager.particlesCount + 500, 500, 5000);
        simManager.particlesCount = newCount;
        simManager.GetSimulation().ChangeParticleCount(newCount);
        UpdateTexts();
    }

    public void IstMinus()
    {
        int newCount = Mathf.Clamp(simManager.particlesCount - 500, 500, 5000);
        simManager.particlesCount = newCount;
        simManager.GetSimulation().ChangeParticleCount(newCount);
        UpdateTexts();
    }

    public void DozPlus()
    {
        dozManager.countZ = 2;
        dozManager.countX = Mathf.Clamp(dozManager.countX + 1, 1, 4);
        dozManager.CreateDosimeters();
        UpdateTexts();
    }

    public void DozMinus()
    {
        dozManager.countZ = 2;
        dozManager.countX = Mathf.Clamp(dozManager.countX - 1, 1, 4);
        dozManager.CreateDosimeters();
        UpdateTexts();
    }
}
