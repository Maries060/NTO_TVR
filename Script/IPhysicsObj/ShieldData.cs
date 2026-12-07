using UnityEngine;

public class ShieldData : IPhysicsObj
{
    public Vector3 center;
    public Vector3 size;
    public float density = 5f;

    public bool Check(ref ParticleData p, float dt)
    {
        Vector3 min = center - size / 2f;
        Vector3 max = center + size / 2f;

        if (p.Position.x > min.x && p.Position.x < max.x &&
            p.Position.y > min.y && p.Position.y < max.y &&
            p.Position.z > min.z && p.Position.z < max.z)
        {
            if (Random.value < density * dt)
            {
                p.Lifetime = 0f;
                return true;
            }
        }
        return false;
    }
}
