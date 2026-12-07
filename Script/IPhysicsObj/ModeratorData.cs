using UnityEngine;

public class ModeratorData : IPhysicsObj
{
    public Vector3 center;
    public float radius;
    public float slowPower = 0.8f;

    public bool Check(ref ParticleData p, float dt)
    {
        float dist = Vector3.Distance(p.Position, center);

        if (dist < radius)
        {
            p.Velocity = Vector3.Lerp(p.Velocity, Vector3.zero, slowPower * dt);
            return true;
        }
        return false;
    }
}
