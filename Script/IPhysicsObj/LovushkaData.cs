using UnityEngine;

public class LovushkaData : IPhysicsObj
{
    public Vector3 center;
    public Vector3 size;
    public float charge = 0f;
    public float maxCharge = 1500f;
    public bool isActive = false;

    public bool Check(ref ParticleData p, float dt)
    {
        if (isActive) return false;

        Vector3 min = center - size / 2f;
        Vector3 max = center + size / 2f;

        if (p.Position.x > min.x && p.Position.x < max.x &&
            p.Position.y > min.y && p.Position.y < max.y &&
            p.Position.z > min.z && p.Position.z < max.z)
        {
            charge += 1f;
            p.Lifetime = 0f;

            if (charge >= maxCharge)
            {
                isActive = true;
            }
            return true;
        }
        return false;
    }
}
