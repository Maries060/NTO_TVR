using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public int particlesCount = 1000; // Сколько частиц
    public Transform sourceTransform;

    private RadiationSimulation simulation; // Ядро
    public int Mode = 0; // 0 - Веер, 1 - Конус, 2 - Луч

    private MirrorData mirrorData;
    private GameObject mirrorObj;

    private GameObject boxObj;
    private ObstacleData boxData;

    void Start()
    {
        // 1. Ядро
        simulation = new RadiationSimulation();
        simulation.mode = Mode;
        simulation.sourcePosition = sourceTransform.position;

        // 2. Частицы
        simulation.Initialize(particlesCount);

        // 3. Преграда (пишем БЕЗ типа в начале, чтобы заполнить поля класса!)
        boxObj = GameObject.Find("prepatsvie");
        if (boxObj != null)
        {
            boxData = new ObstacleData();
            boxData.obstacleSize = new Vector3(0.35f, 0.35f, 0.35f);
            simulation.objects.Add(boxData);
        }

        // 4. Зеркало
        mirrorObj = GameObject.Find("Mirror");
        if (mirrorObj != null)
        {
            mirrorData = new MirrorData();
            mirrorData.mirrorSize = new Vector3(0.1f, 0.4f, 0.4f);
            simulation.objects.Add(mirrorData);
        }
    }

    void Update()
    {
        simulation.sourcePosition = sourceTransform.position;
        // Обновляем позицию и поворот зеркала
        if (mirrorObj != null)
        {
            mirrorData.mirrorCenter = mirrorObj.transform.position;
            mirrorData.mirrorRotation = mirrorObj.transform.rotation;
            mirrorData.mirrorNormal = mirrorObj.transform.right;
        }

        // Обновляем позицию ящика
        if (boxObj != null)
        {
            boxData.obstacleCenter = boxObj.transform.position;
        }

        // Запускаем движение частиц!
        simulation.UpdateSimulation(Time.deltaTime);
    }

    public RadiationSimulation GetSimulation()
    {
        return simulation;
    }
}
