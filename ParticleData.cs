using UnityEngine;
using UnityEngine.UIElements;
public struct ParticleData
{
    public Vector3 Position;
    public Vector3 Velocity;
    public float Lifetime;
    
    public ParticleData(Vector3 startPos, Vector3 startVel, float life)
    {
        Position = startPos;
        Velocity = startVel;
        Lifetime = life;

    }


}