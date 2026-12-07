using UnityEngine;
using System.Collections.Generic;


public class RadiationSimulation
{
    
    public ParticleData[] particles;
    public float Intensity; // Яркость 
    public List<IPhysicsObj> objects = new List<IPhysicsObj>();
    public Vector3 sourcePosition;
    public int particleCount;
    public List<Vector3> activeLovushkas = new List<Vector3>();


    public int mode = 0; // 0 - Веер, 1 - Конус, 2 - Луч

    public void Initialize(int count)
    {
        particleCount = count;
        particles = new ParticleData[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 startPos = sourcePosition;
            Vector3 startVel = GetRandomVelocity();

            particles[i] = new ParticleData(startPos, startVel, Random.Range(2f, 4f));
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
            return new Vector3(1f, 0f, 0f) * 0.8f;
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
        // (Респавн)
        for (int i = 0; i < particleCount; i++)
        {
            if (particles[i].Lifetime <= 0)
            {
                int totalSources = 1 + activeLovushkas.Count;
                int index = i % totalSources;

                if (index == 0)
                {
                    particles[i].Position = sourcePosition;
                }
                else
                {
                    particles[i].Position = activeLovushkas[index - 1];
                }

                particles[i].Velocity = GetRandomVelocity();
                particles[i].Lifetime = Random.Range(2f, 4f);
            }

            particles[i].Lifetime -= deltaTime;
            particles[i].Position += particles[i].Velocity * deltaTime;
           

            float dist = Vector3.Distance(particles[i].Position, sourcePosition);
            // Чем дальше, тем тусклее. 1 / (1 + dist * 0.2) 
            float distan = Vector3.Distance(particles[i].Position, sourcePosition);
            particles[i].Intensity = Mathf.Clamp(1f / (1f + distan * 0.2f), 0.1f, 1f);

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
            if (particles[i].Position.x > 3f || particles[i].Position.x < -3f || particles[i].Position.y > 5f || particles[i].Position.y < -0.2f || particles[i].Position.z > 1.5f || particles[i].Position.z < -1.5f)
            {
                particles[i].Lifetime = 0; 
            }

          
        }
         
    }
    public void ChangeParticleCount(int newCount)
    {
        ParticleData[] newArray = new ParticleData[newCount];
        int copyCount = Mathf.Min(particleCount, newCount);

        for (int i = 0; i < copyCount; i++)
        {
            newArray[i] = particles[i];
        }

        for (int i = copyCount; i < newCount; i++)
        {
            newArray[i] = new ParticleData(sourcePosition, GetRandomVelocity(), Random.Range(1.5f, 3f));
        }

        particles = newArray;
        particleCount = newCount;
    }




}