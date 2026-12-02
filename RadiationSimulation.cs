using UnityEngine;

public class Obstacle
{
    public Vector3 Center; // Где стоит блок
    public Vector3 Size;   // Какого он размера (ширина, высота, глубина)
    

    public Obstacle(Vector3 center, Vector3 size)
    {
        Center = center;
        Size = size;
    }
}
public class RadiationSimulation
{
    public Quaternion mirrorRotation; 
    public Vector3 mirrorCenter;
    public Vector3 mirrorSize;
    public Vector3 mirrorNormal; // Направление зеркала
    public ParticleData[] particles;
    public Vector3 obstacleCenter; 
    public Vector3 obstacleSize;
    public Vector3 sourcePosition;
    public int particleCount;
    public Obstacle[] obstacles;
    public int obstaclesCount = 0;
    public int mode = 0; // 0 - Веер, 1 - Конус, 2 - Луч

    public void Initialize(int count)
    {
        particleCount = count;
        particles = new ParticleData[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 startPos = sourcePosition;
            Vector3 startVel = GetRandomVelocity();

            particles[i] = new ParticleData(startPos, startVel, Random.Range(1.5f, 3f));
        }
    }
    private Vector3 GetRandomVelocity()
    {
        if (mode == 0) // Веер
        {
            return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized * 0.6f;
        }
        else if (mode == 1) // Конус
        {      
            return new Vector3(1f, Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f)) * 0.6f;
        }
        else // Луч (currentMode == 2
        {
            return new Vector3(1f, 0f, 0f) * 0.6f;
        }
    }
    public void UpdateSimulation(float deltaTime)
    {
        for (int i = 0; i < particleCount; i++)
        {
            particles[i].Lifetime -= deltaTime;
           

            particles[i].Position += particles[i].Velocity * deltaTime;
            if (CheckMirror(ref particles[i].Position, ref particles[i].Velocity))
            {
            }

            if (IsInsideObstacle(particles[i].Position))
            {
                particles[i].Lifetime = 0; 
            }
            // границы стола
            if (particles[i].Position.x > 3f || particles[i].Position.x < -3f || particles[i].Position.y > 5f || particles[i].Position.y < -5f || particles[i].Position.z > 1.5f || particles[i].Position.z < -1.5f)
            {
                particles[i].Lifetime = 0; 
            }

            if (particles[i].Lifetime <= 0)
            {
                // (Респавн)
                particles[i].Position = sourcePosition;
                particles[i].Velocity = GetRandomVelocity();

                Vector3 startVel = GetRandomVelocity();
                // Сбрасываю таймер
                particles[i].Lifetime = Random.Range(1.5f, 3f);
            }
        }
         
    }
    private bool IsInsideObstacle(Vector3 particlePos)
    {
        // границы
        Vector3 min = obstacleCenter - obstacleSize / 2f;
        Vector3 max = obstacleCenter + obstacleSize / 2f;

        // Проверяем
        if (particlePos.x > min.x && particlePos.x < max.x &&
            particlePos.y > min.y && particlePos.y < max.y &&
            particlePos.z > min.z && particlePos.z < max.z)
        {
            return true;
        }
        return false; 
    }
    

    private bool CheckMirror(ref Vector3 particlePos, ref Vector3 particleVel)
    {
        Vector3 localPos = Quaternion.Inverse(mirrorRotation) * (particlePos - mirrorCenter);
        Vector3 halfSize = mirrorSize / 2f;


        if (Mathf.Abs(localPos.x) < halfSize.x &&
            Mathf.Abs(localPos.y) < halfSize.y &&
            Mathf.Abs(localPos.z) < halfSize.z)
        {
            if (Vector3.Dot(particleVel, mirrorNormal) < 0)
            {
                particleVel = Vector3.Reflect(particleVel, mirrorNormal);
                return true;
            }
        }
        return false;
    }

}