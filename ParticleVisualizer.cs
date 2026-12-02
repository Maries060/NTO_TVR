using UnityEngine;

public class ParticleVisualizer : MonoBehaviour
{
    public Mesh mesh;
    public Material material;
    private Matrix4x4[] matrices;

    private SimulationManager manager; 

    void Start()
    {
        // SimulationManager на сцене
        manager = Object.FindAnyObjectByType<SimulationManager>();

        // массив 
        matrices = new Matrix4x4[manager.particlesCount];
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

        //
        Graphics.DrawMeshInstanced(mesh, 0, material, matrices);
    }
}