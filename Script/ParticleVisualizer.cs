using UnityEngine;

public class ParticleVisualizer : MonoBehaviour
{
    public Mesh mesh;
    public Material material;
    private Matrix4x4[] matrices;


    private SimulationManager manager; 

    void Start()
    {
        

        //
        manager = Object.FindAnyObjectByType<SimulationManager>();

        // массив 

        matrices = new Matrix4x4[5000];
    }

    void Update()
    {
        
        if (manager == null || manager.GetSimulation() == null) return;

        var simulation = manager.GetSimulation();

        
        for (int i = 0; i < simulation.particleCount; i++)
        {
            Vector3 pos = simulation.particles[i].Position;

            // Создание матрицы
            matrices[i] = Matrix4x4.TRS(pos, Quaternion.identity, Vector3.one * 0.007f);
        }

        // работай пжжж
        int total = simulation.particleCount;
        for (int i = 0; i < total; i += 1000)
        {
            int count = Mathf.Min(1000, total - i);
            Matrix4x4[] batch = new Matrix4x4[count];
            System.Array.Copy(matrices, i, batch, 0, count);
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, count);
        }

    }
}