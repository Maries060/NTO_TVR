using UnityEngine;
using System.Collections.Generic;


public class RadiationSimulation
{
    
    public ParticleData[] particles;
    public List<IPhysicsObj> objects = new List<IPhysicsObj>();
    
    public Vector3 sourcePosition;
    public int particleCount;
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
        for (int j = 0; j < objects.Count; j++)
        {
            if (objects[j] is DosimeterData dosimeter)
            {
                dosimeter.CoolDown(deltaTime);
            }
        }


        for (int i = 0; i < particleCount; i++)
        {
            particles[i].Lifetime -= deltaTime;
           

            particles[i].Position += particles[i].Velocity * deltaTime;
            for (int j = 0; j < objects.Count; j++)
            {
                if (objects[j].Check(ref particles[i], deltaTime))
                {
                    if (objects[j] is ObstacleData)
                    {
                        particles[i].Lifetime = 0;
                    }
                }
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
    
    
}