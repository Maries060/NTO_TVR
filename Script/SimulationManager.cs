using System.Collections.Generic;
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public int particlesCount = 1000; // Сколько частиц
    public Transform sourceTransform;

    private RadiationSimulation simulation; // Ядро
    public int Mode = 0; // 0 - Веер, 1 - Конус, 2 - Луч

    private List<GameObject> boxObjs = new List<GameObject>();
    private List<ObstacleData> boxDatas = new List<ObstacleData>();

    private List<GameObject> mirrorObjs = new List<GameObject>();
    private List<MirrorData> mirrorDatas = new List<MirrorData>();

    private List<GameObject> magnitObjs = new List<GameObject>();
    private List<MagnitData> magnitDatas = new List<MagnitData>();

    private List<GameObject> gasObjs = new List<GameObject>();
    private List<ModeratorData> gasDatas = new List<ModeratorData>();


    private List<ShieldManager> shields = new List<ShieldManager>();
    private List<ShieldData> shieldDatas = new List<ShieldData>();

    private List<GameObject> lovushkaObjs = new List<GameObject>();
    private List<LovushkaData> lovushkaDatas = new List<LovushkaData>();



    public void ObnovObjects()
    {
        simulation.objects.Clear();
        shields.Clear();
        shieldDatas.Clear();
        boxObjs.Clear();
        boxDatas.Clear();
        mirrorObjs.Clear();
        mirrorDatas.Clear();
        magnitObjs.Clear();
        magnitDatas.Clear();
        gasObjs.Clear();
        gasDatas.Clear();
        lovushkaObjs.Clear();
        lovushkaDatas.Clear();
        //ловшка
        GameObject[] foundLovushkas = GameObject.FindGameObjectsWithTag("Lovushka");

        for (int i = 0; i < foundLovushkas.Length; i++)
        {
            foundLovushkas[i].GetComponent<Renderer>().material.color = Color.gray;
            BoxCollider col = foundLovushkas[i].GetComponent<BoxCollider>();
            LovushkaData data = new LovushkaData();
            data.center = col.bounds.center;
            data.size = col.bounds.size;
            simulation.objects.Add(data);

            lovushkaObjs.Add(foundLovushkas[i]);
            lovushkaDatas.Add(data);
        }
        // преграда
        GameObject[] foundBoxes = GameObject.FindGameObjectsWithTag("Obstacle");
        for (int i = 0; i < foundBoxes.Length; i++)
        {
            ObstacleData data = new ObstacleData();
            data.obstacleSize = foundBoxes[i].GetComponent<BoxCollider>().bounds.size;
            simulation.objects.Add(data);
            boxObjs.Add(foundBoxes[i]);
            boxDatas.Add(data);
        }
        // зеркало
        GameObject[] foundMirrors = GameObject.FindGameObjectsWithTag("Mirror");
        for (int i = 0; i < foundMirrors.Length; i++)
        {
            MirrorData data = new MirrorData();
            data.mirrorSize = new Vector3(0.1f, 0.4f, 0.4f);
            simulation.objects.Add(data);
            mirrorObjs.Add(foundMirrors[i]);
            mirrorDatas.Add(data);
        }
        //   магнит
        GameObject[] foundMagnets = GameObject.FindGameObjectsWithTag("Magnet");
        for (int i = 0; i < foundMagnets.Length; i++)
        {

            MagnitData data = new MagnitData();
            data.radius = 0.5f;
            data.force = 5f;
            simulation.objects.Add(data);
            magnitObjs.Add(foundMagnets[i]);
            magnitDatas.Add(data);
        }
        //газ
        GameObject[] foundGases = GameObject.FindGameObjectsWithTag("Gas");
        for (int i = 0; i < foundGases.Length; i++)
        {
            SphereCollider col = foundGases[i].GetComponent<SphereCollider>();
            ModeratorData data = new ModeratorData();
            data.radius = col.radius * foundGases[i].transform.lossyScale.x;
            data.slowPower = 1.15f;
            simulation.objects.Add(data);
            gasObjs.Add(foundGases[i]);
            gasDatas.Add(data);
        }

        //настр. преграда
        ShieldManager[] foundShields = FindObjectsByType<ShieldManager>();
        for (int i = 0; i < foundShields.Length; i++)
        {
            ShieldData data = new ShieldData();
            simulation.objects.Add(data);
            foundShields[i].Init(data);

            shields.Add(foundShields[i]);
            shieldDatas.Add(data);
        }
        DosimeterManager doz = GetComponent<DosimeterManager>();
        if (doz != null)
        {
            doz.CreateDosimeters();
        }


    }


    void Start()
    {
        // Ядро
        simulation = new RadiationSimulation();
        simulation.mode = Mode;
        simulation.sourcePosition = sourceTransform.position;

        // Частицы
        simulation.Initialize(particlesCount);

        ObnovObjects();

    }

    void Update()
    {
        simulation.mode = Mode;
        simulation.sourcePosition = sourceTransform.position;
        // Обновление позиций
        for (int i = 0; i < boxObjs.Count; i++)
        {
            boxDatas[i].obstacleCenter = boxObjs[i].GetComponent<BoxCollider>().bounds.center;
        }

        for (int i = 0; i < mirrorObjs.Count; i++)
        {
            mirrorDatas[i].mirrorCenter = mirrorObjs[i].transform.position;
            mirrorDatas[i].mirrorRotation = mirrorObjs[i].transform.rotation;
            mirrorDatas[i].mirrorNormal = mirrorObjs[i].transform.right;
        }

        for (int i = 0; i < magnitObjs.Count; i++)
        {
            magnitDatas[i].center = magnitObjs[i].transform.position;
            MagnitManager mgr = magnitObjs[i].GetComponent<MagnitManager>();
            if (mgr != null)
            {
                magnitDatas[i].force = mgr.force;
            }
        }

        for (int i = 0; i < gasObjs.Count; i++)
        {
            gasDatas[i].center = gasObjs[i].GetComponent<SphereCollider>().bounds.center;
        }
        for (int i = 0; i < shields.Count; i++)
        {
            BoxCollider cola = shields[i].GetComponent<BoxCollider>();
            shieldDatas[i].center = cola.bounds.center;
            shieldDatas[i].size = cola.bounds.size;
        }
        simulation.activeLovushkas.Clear();

        for (int i = 0; i < lovushkaObjs.Count; i++)
        {
            BoxCollider col = lovushkaObjs[i].GetComponent<BoxCollider>();
            lovushkaDatas[i].center = col.bounds.center;
            lovushkaDatas[i].size = col.bounds.size;

            if (lovushkaDatas[i].isActive)
            {
                simulation.activeLovushkas.Add(lovushkaObjs[i].transform.position);
                lovushkaObjs[i].GetComponent<Renderer>().material.color = Color.green;
            }
        }

        simulation.UpdateSimulation(Time.deltaTime);
    }

    public RadiationSimulation GetSimulation()
    {
        return simulation;
    }

}
