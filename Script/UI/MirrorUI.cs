using UnityEngine;
using TMPro;

public class MirrorUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI angleText;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (ObjectInteraction.SelectObject == null)
        {
            panel.SetActive(false);
            return;
        }

        MirrorManager mirror = ObjectInteraction.SelectObject.GetComponent<MirrorManager>();
        if (mirror == null)
        {
            panel.SetActive(false);
            return;
        }

        panel.SetActive(true);
        angleText.text = "Угол: " + Mathf.RoundToInt(mirror.angle) + "°";
    }

    public void AnglePlus()
    {
        MirrorManager mirror = GetCurrentMirror();
        if (mirror == null) return;

        float newAngle = (mirror.angle + 15f) % 360f;
        mirror.SetAngle(newAngle);
    }

    public void AngleMinus()
    {
        MirrorManager mirror = GetCurrentMirror();
        if (mirror == null) return;

        float newAngle = (mirror.angle - 15f + 360f) % 360f;
        mirror.SetAngle(newAngle);
    }

    private MirrorManager GetCurrentMirror()
    {
        if (ObjectInteraction.SelectObject == null) return null;
        return ObjectInteraction.SelectObject.GetComponent<MirrorManager>();
    }
}
