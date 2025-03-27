using UnityEngine;

public class MouseInputHandler : MonoBehaviour
{
    void Update()
{
    if (Input.GetMouseButtonDown(0)) // Click izquierdo
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        int layerMask = LayerMask.GetMask("Interactuable"); // Solo detecta objetos en la capa "Interactuable"

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            GameObject clickedObject = hit.collider.gameObject;
            Debug.Log("🟢 Click sobre: " + clickedObject.name);

            ElementMovement em = clickedObject.GetComponent<ElementMovement>();
            if (em != null && em.esInteractuable)
            {
                Debug.Log("🟢 Es interactuable");
                em.ForzarInicioDrag(); // Activar arrastre
            }
            else
            {
                Debug.Log("🔴 No es interactuable");
            }
        }
    }

    if (Input.GetMouseButtonUp(0)) // Soltar click
    {
        ElementMovement.FinalizarDragGlobal(); // Avisamos que terminó el arrastre
    }
}
}
