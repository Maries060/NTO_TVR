using UnityEngine;
using UnityEngine.UI;



public class UIManager : MonoBehaviour

{
    public GameObject scene1;
    public GameObject scene2;
    public GameObject scene3;
    public GameObject sceneFree;
    public SimulationManager simManager;
    public GameObject startPanel;

    void Start()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void LoadScene1()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        if (scene1 != null) scene1.SetActive(true);
        if (scene2 != null) scene2.SetActive(false);
        if (scene3 != null) scene3.SetActive(false);
        if (sceneFree != null) sceneFree.SetActive(false);

        simManager.Mode = 1;
        simManager.GetSimulation().mode = 1;
        simManager.ObnovObjects();
        simManager.GetSimulation().Initialize(simManager.particlesCount);
    }
    public void LoadScene2()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        if (scene1 != null) scene2.SetActive(true);
        if (scene2 != null) scene1.SetActive(false);
        if (scene3 != null) scene3.SetActive(false);
        if (sceneFree != null) sceneFree.SetActive(false);

        simManager.Mode = 2;
        simManager.GetSimulation().mode = 2;
        simManager.ObnovObjects();
        simManager.GetSimulation().Initialize(simManager.particlesCount);
    }
    public void LoadScene3()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        if (scene1 != null) scene3.SetActive(true);
        if (scene2 != null) scene1.SetActive(false);
        if (scene3 != null) scene2.SetActive(false);
        if (sceneFree != null) sceneFree.SetActive(false);

        simManager.Mode = 1;
        simManager.GetSimulation().mode = 1;
        simManager.ObnovObjects();
        simManager.GetSimulation().Initialize(simManager.particlesCount);
        simManager.GetSimulation().activeLovushkas.Clear();
    }

    public void LoadSceneFree()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
        Time.timeScale = 1f;
        if (scene1 != null) scene3.SetActive(false);
        if (scene2 != null) scene1.SetActive(false);
        if (scene3 != null) scene2.SetActive(false);
        if (sceneFree != null) sceneFree.SetActive(true);

        simManager.Mode = 1;
        simManager.GetSimulation().mode = 1;
        simManager.ObnovObjects();
        simManager.GetSimulation().Initialize(simManager.particlesCount);
        simManager.GetSimulation().activeLovushkas.Clear();
    }

    public void SetModeVeer()
    {
        simManager.Mode = 0;
    }

    public void SetModeKonus()
    {
        simManager.Mode = 1;
    }

    public void SetModeLuch()
    {
        simManager.Mode = 2; // Луч
    }


    public void Pause()
    {
        if (Time.timeScale == 0)
        {
            Time.timeScale = 1; // Запус
        }
        else
        {
            Time.timeScale = 0; //
        }
    }

    public void Restar()
    {
        // Перезапуск
        UnityEngine.SceneManagement.SceneManager.LoadScene("TestScene");
    }
}