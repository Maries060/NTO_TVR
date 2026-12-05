using UnityEngine;

public class MagnitData : IPhysicsObj
{
    public Vector3 center;
    public float radius;
    public float force;

    public bool Check(ref ParticleData p, float dt)
    {
        float dist = Vector3.Distance(p.Position, center);

        if (dist < radius)
        {
            Vector3 lorentz = Vector3.Cross(p.Velocity, Vector3.up) * force * dt;
            float speed = p.Velocity.magnitude;
            p.Velocity = (p.Velocity + lorentz).normalized * speed;
            return true;
        }
        return false;
    }
}
