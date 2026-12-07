using UnityEngine;

public class ShieldManager : MonoBehaviour
{
    public float width = 0.1f;
    public int material = 0;

    private ShieldData data;
    private Renderer mesh;
    private Vector3 startScale;

    private bool isInitialized = false;

    public void Init(ShieldData shieldData)
    {
        data = shieldData;
        if (!isInitialized)
        {
            mesh = GetComponentInChildren<Renderer>();
            startScale = transform.localScale;
            isInitialized = true;
        }
        UpdateShield();
    }


    public void UpdateShield()
    {
        if (data == null) return;

        Vector3 scale = startScale;
        scale.x = startScale.x * (width / 0.1f);
        transform.localScale = scale;

        Color targetColor = Color.white;

        if (material == 0)
        {
            data.density = 2f;
            targetColor = new Color(0.9f, 0.85f, 0.7f);
        }
        else if (material == 1)
        {
            data.density = 4f;
            targetColor = new Color(0.5f, 0.8f, 1f);
        }
        else if (material == 2)
        {
            data.density = 8f;
            targetColor = Color.gray;
        }
        else if (material == 3)
        {
            data.density = 18f;
            targetColor = new Color(0.2f, 0.25f, 0.35f);
        }

        if (ObjectInteraction.SelectObject == gameObject)
        {
            ObjectInteraction.OriginalColor = targetColor;
        }
        else
        {
            mesh.material.color = targetColor;
        }
    }

    public void SetMaterial(int index)
    {
        material = index;
        UpdateShield();
    }

    public void SetWidth(float value)
    {
        width = value;
        UpdateShield();
    }
}
