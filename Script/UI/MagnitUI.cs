using UnityEngine;
using TMPro;

public class MagnitUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI forceText;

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

        MagnitManager magnit = ObjectInteraction.SelectObject.GetComponent<MagnitManager>();
        if (magnit == null)
        {
            panel.SetActive(false);
            return;
        }

        panel.SetActive(true);
        forceText.text = "Заряд: " + magnit.force.ToString("F1");
    }

    public void ForcePlus()
    {
        MagnitManager magnit = GetCurrentMagnit();
        if (magnit == null) return;

        float newForce = Mathf.Clamp(magnit.force + 1f, -15f, 15f);
        magnit.SetForce(newForce);
    }

    public void ForceMinus()
    {
        MagnitManager magnit = GetCurrentMagnit();
        if (magnit == null) return;

        float newForce = Mathf.Clamp(magnit.force - 1f, -15f, 15f);
        magnit.SetForce(newForce);
    }

    private MagnitManager GetCurrentMagnit()
    {
        if (ObjectInteraction.SelectObject == null) return null;
        return ObjectInteraction.SelectObject.GetComponent<MagnitManager>();
    }
}
