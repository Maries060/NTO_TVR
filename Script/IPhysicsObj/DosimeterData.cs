using UnityEngine;

public class DosimeterData : IPhysicsObj
{
    public Vector3 pos;
    public float radius;
    public float level;

    public DosimeterData(Vector3 pos, float radius)
    {
        this.pos = pos;
        this.radius = radius;
        this.level = 0f;
    }

    public bool Check(ref ParticleData p, float dt)
    {
        if (Vector3.Distance(p.Position, pos) < radius)
        {
            level += 1f;
        }
        return false;
    }

    public void CoolDown(float dt)
    {
        level = Mathf.Lerp(level, 0f, dt * 3f);
    }

}
