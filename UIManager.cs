using UnityEngine;
using UnityEngine.UI; 

public class UIManager : MonoBehaviour
{
    public SimulationManager simManager; 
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
}