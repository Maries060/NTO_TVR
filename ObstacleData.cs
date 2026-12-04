using UnityEngine;
public class ObstacleData : IPhysicsObj
{
    public Vector3 obstacleCenter;
    public Vector3 obstacleSize;


    public bool Check(ref ParticleData p, float dt)
    {
        // границы
        Vector3 min = obstacleCenter - obstacleSize / 2f;
        Vector3 max = obstacleCenter + obstacleSize / 2f;



        // Проверяем
        if (p.Position.x > min.x && p.Position.x < max.x &&
            p.Position.y > min.y && p.Position.y < max.y &&
            p.Position.z > min.z && p.Position.z < max.z)
        {
            return true;
        }
        return false;
    }
}



