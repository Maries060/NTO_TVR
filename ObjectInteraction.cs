using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectInteraction : MonoBehaviour
{
    private GameObject selectedObject;
    private float objectHeight;
    private Renderer objectRenderer; // Компонент для смены цвета
    private Color originalColor;     // Запоминаем изначальный цвет

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Untagged") || hit.collider.CompareTag("Obstacle"))
                {
                    if (selectedObject != null && objectRenderer != null)
                    {
                        objectRenderer.material.color = originalColor;
                    }

                    selectedObject = hit.collider.gameObject;
                    objectHeight = selectedObject.transform.position.y;

                    objectRenderer = selectedObject.GetComponent<Renderer>();
                    if (objectRenderer != null)
                    {
                        originalColor = objectRenderer.material.color;
                        objectRenderer.material.color = Color.yellow; // Подсветка желтым
                    }

                }
            }
        }

        // Перетаскивание
        if (Mouse.current.leftButton.isPressed && selectedObject != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);

            Plane dragPlane = new Plane(Vector3.up, new Vector3(0, objectHeight, 0));
            float distance;

            if (dragPlane.Raycast(ray, out distance))
            {
                selectedObject.transform.position = ray.GetPoint(distance);
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (selectedObject != null && objectRenderer != null)
            {
                objectRenderer.material.color = originalColor; // Возвращаем цвет
            }
            selectedObject = null;
        }
    }
}