using UnityEngine;
using TMPro;

public class ShieldUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI thicknessText;
    public TextMeshProUGUI densityText;

    private string[] matNames = { "Бумага", "Пластик", "Бетон", "Свинец" };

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

        ShieldManager shield = ObjectInteraction.SelectObject.GetComponent<ShieldManager>();
        if (shield == null)
        {
            panel.SetActive(false);
            return;
        }

        panel.SetActive(true);
        thicknessText.text = "Толщина: " + shield.width.ToString("F2");
        densityText.text = "Материал: " + matNames[shield.material];
    }

    public void ThickPlus()
    {
        ShieldManager shield = GetCurrentShield();

        float newWidth = Mathf.Clamp(shield.width + 0.05f, 0.05f, 0.5f);
        shield.SetWidth(newWidth);
    }

    public void ThickMinus()
    {
        ShieldManager shield = GetCurrentShield();

        float newWidth = Mathf.Clamp(shield.width - 0.05f, 0.05f, 0.5f);
        shield.SetWidth(newWidth);
    }

    public void DensPlus()
    {
        ShieldManager shield = GetCurrentShield();
        

        int newMat = Mathf.Clamp(shield.material + 1, 0, 3);
        shield.SetMaterial(newMat);
    }

    public void DensMinus()
    {
        ShieldManager shield = GetCurrentShield();

        int newMat = Mathf.Clamp(shield.material - 1, 0, 3);
        shield.SetMaterial(newMat);
    }

    private ShieldManager GetCurrentShield()
    {
        if (ObjectInteraction.SelectObject == null) return null;
        return ObjectInteraction.SelectObject.GetComponent<ShieldManager>();
    }
}
