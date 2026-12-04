using System.Collections.Generic;
using UnityEngine;

public class DosimeterManager : MonoBehaviour
{
    public SimulationManager simManager;
    public GameObject dosimeterPrefab;

    public int countX = 5;
    public int countZ = 5;
    public float spacing = 0.5f;
    public float size = 1f;
    public Gradient colorGradient;
   
    public float maxRadiation = 250f;

    private List<DosimeterData> dataList = new List<DosimeterData>();
    private List<Renderer> meshList = new List<Renderer>();

    void Start()
    {
        CreateDosimeters();
    }

    public void CreateDosimeters()
    {
        for (int i = 0; i < meshList.Count; i++)
        {
            if (meshList[i] != null)
            {
                Destroy(meshList[i].gameObject);
            }
        }
        meshList.Clear();

        RadiationSimulation sim = simManager.GetSimulation();

        for (int i = 0; i < dataList.Count; i++)
        {
            sim.objects.Remove(dataList[i]);
        }
        dataList.Clear();

        for (int x = 0; x < countX; x++)
        {
            for (int z = 0; z < countZ; z++)
            {
                float posX = (x - (countX - 1) / 2f) * spacing;
                float posZ = (z - (countZ - 1) / 2f) * spacing;
                Vector3 pos = transform.position + new Vector3(posX, 0f, posZ);

                GameObject obj = Instantiate(dosimeterPrefab, pos, dosimeterPrefab.transform.rotation, transform);
                obj.transform.localScale = dosimeterPrefab.transform.localScale * size;

                SphereCollider col = obj.GetComponent<SphereCollider>();
                Vector3 center = col.bounds.center;
                float radius = col.radius * obj.transform.lossyScale.x;

                meshList.Add(obj.GetComponent<Renderer>());

                DosimeterData data = new DosimeterData(center, radius);
                dataList.Add(data);
                sim.objects.Add(data);
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < dataList.Count; i++)
        {
            dataList[i].pos = meshList[i].transform.position;

            if (meshList[i].material.color == Color.yellow)
            {
                continue;
            }

            float percent = Mathf.Clamp01(dataList[i].level / maxRadiation);
            meshList[i].material.color = colorGradient.Evaluate(percent);
        }
    }
}
