using UnityEngine;

public class MirrorData : IPhysicsObj
{
    public Quaternion mirrorRotation;
    public Vector3 mirrorCenter;
    public Vector3 mirrorSize;
    public Vector3 mirrorNormal; // Направление зеркала


    public bool Check(ref ParticleData p, float dt)
    {
        Vector3 localPos = Quaternion.Inverse(mirrorRotation) * (p.Position - mirrorCenter);
        Vector3 halfSize = mirrorSize / 2f;


        if (Mathf.Abs(localPos.x) < halfSize.x &&
            Mathf.Abs(localPos.y) < halfSize.y &&
            Mathf.Abs(localPos.z) < halfSize.z)
        {
            if (Vector3.Dot(p.Velocity, mirrorNormal) < 0)
            {
                p.Velocity = Vector3.Reflect(p.Velocity, mirrorNormal);
                return true;
            }
        }
        return false;
    }

   
}
