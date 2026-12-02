using UnityEditor.PackageManager;
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public int particlesCount = 1000; // Сколько частиц
    public Transform sourceTransform;

    private RadiationSimulation simulation; // Ядро
    public int Mode = 0; // 0 - Веер, 1 - Конус, 2 - Луч


    void Start()
    {
        // Ядро
        simulation = new RadiationSimulation();
        simulation.mode = Mode;
        simulation.sourcePosition = sourceTransform.position;

        // 2.  1000 частиц
        simulation.Initialize(particlesCount);
        

    }

    void Update()
    {
        //зеркало
        GameObject mirror = GameObject.Find("Mirror");
        BoxCollider mirrorCol = mirror.GetComponent<BoxCollider>();
        simulation.mirrorCenter = mirrorCol.bounds.center;
        simulation.mirrorSize = Vector3.Scale(mirrorCol.size, mirror.transform.lossyScale);
        simulation.mirrorRotation = mirror.transform.rotation;

        // Красная стрелка смотрит в сторону источника — используем right
        simulation.mirrorNormal = mirror.transform.right;


        // преграда
        GameObject box = GameObject.Find("prepatsvie");
        simulation.obstacleCenter = box.transform.position;
        BoxCollider boxCol = box.GetComponent<BoxCollider>();
        simulation.obstacleSize = new Vector3(0.35f, 0.35f, 0.35f);
        simulation.sourcePosition = sourceTransform.position;

        simulation.UpdateSimulation(Time.deltaTime);

    }
    
    public RadiationSimulation GetSimulation()
    {
        return simulation;
    }


}