using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class ObjectInteraction : MonoBehaviour
{
    private GameObject selectedObject;
    private float objectHeight;
    private Renderer objectRenderer;
    
    public static GameObject SelectObject;
    public static Color OriginalColor;

    void Start()
    {
        SelectObject = null;
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Untagged") || hit.collider.CompareTag("Obstacle") || hit.collider.CompareTag("Gas") || hit.collider.CompareTag("Magnet") || hit.collider.CompareTag("Mirror") || hit.collider.CompareTag("Lovushka") || hit.collider.CompareTag("dozim"))
                {
                    if (selectedObject != null && objectRenderer != null)
                    {
                        objectRenderer.material.color = OriginalColor;
                    }

                    selectedObject = hit.collider.gameObject;
                    SelectObject = selectedObject;

                    objectHeight = selectedObject.transform.position.y;

                    objectRenderer = selectedObject.GetComponent<Renderer>();
                    if (objectRenderer != null)
                    {
                        OriginalColor = objectRenderer.material.color;
                        objectRenderer.material.color = Color.yellow; // Подсветка желтым
                    }

                }
            }
            else if (selectedObject != null && objectRenderer != null)
            {
                objectRenderer.material.color = OriginalColor; // исходный цвет
                selectedObject = null;
                SelectObject = null;

            }

        }

        // Перетаскивание
        if (Mouse.current.leftButton.isPressed && selectedObject != null)
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            Plane dragPlane = new Plane(Vector3.up, new Vector3(0, objectHeight, 0));
            float distance;

            if (dragPlane.Raycast(ray, out distance))
            {
                selectedObject.transform.position = ray.GetPoint(distance);
            }
            // Движение по оси Y
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll > 0)
            {
                selectedObject.transform.position += Vector3.down * 0.1f; // Опустить

                objectHeight = selectedObject.transform.position.y;
            }
            else if (scroll < 0)
            {
                selectedObject.transform.position += Vector3.up * 0.1f; // Поднять
                
                objectHeight = selectedObject.transform.position.y;
            }
            Vector3 clampedPos = selectedObject.transform.position;
            clampedPos.x = Mathf.Clamp(clampedPos.x, -2.5f, 2.5f);
            clampedPos.y = Mathf.Clamp(clampedPos.y, 0.1f, 1.5f);
            clampedPos.z = Mathf.Clamp(clampedPos.z, -1.2f, 1.2f);
            selectedObject.transform.position = clampedPos;

            Vector3 viewPos = Camera.main.WorldToViewportPoint(selectedObject.transform.position);
            viewPos.x = Mathf.Clamp(viewPos.x, 0.05f, 0.95f);
            viewPos.y = Mathf.Clamp(viewPos.y, 0.05f, 0.95f);
            selectedObject.transform.position = Camera.main.ViewportToWorldPoint(viewPos);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            
            if (selectedObject != null && objectRenderer != null)
            {
                if (selectedObject.CompareTag("dozim"))
                {
                    objectRenderer.material.color = OriginalColor;
                    selectedObject = null;
                    SelectObject = null;
                }
            }
        }
    }
}