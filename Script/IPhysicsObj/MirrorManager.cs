using UnityEngine;

public class MirrorManager : MonoBehaviour
{
    public float angle = 0f;

    void Start()
    {
        angle = transform.eulerAngles.y;
    }

    public void SetAngle(float newAngle)
    {
        angle = newAngle;
        Vector3 rot = transform.eulerAngles;
        rot.y = angle;
        transform.eulerAngles = rot;
    }
}
