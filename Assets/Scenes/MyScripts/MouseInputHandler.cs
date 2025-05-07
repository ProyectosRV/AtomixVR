using UnityEngine;

public class MouseInputHandler : MonoBehaviour
{
    void Update()
{
    if (Input.GetMouseButtonDown(0)) // Click izquierdo
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        int layerMask = LayerMask.GetMask("Interactuable"); // Solo detecta objetos en la capa "Interactuable"
        int AntimaterLayer = LayerMask.GetMask("Antimater");
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            GameObject clickedObject = hit.collider.gameObject;
            Debug.Log("🟢 Click sobre: " + clickedObject.name);
            Element element = clickedObject.GetComponent<Element>();
            if (element != null)
            {
                TablaAtomos.instance.CambiarTexturaSegunElemento(element.atomicNumber);
            }
            ElementMovement em = clickedObject.GetComponent<ElementMovement>();
            if (em != null && em.esInteractuable)
            {
                Debug.Log("🟢 Es interactuable");
                em.ForzarInicioDrag(); // Activar arrastre
            }
            else
            {
                Debug.Log("🔴 No es interactuable");
                DiskElementManager.minusChecker( clickedObject );
            }
        }else if (Physics.Raycast(ray, out RaycastHit hitAntimater, Mathf.Infinity, AntimaterLayer))
        {
            AntimatterManager antimatterManager = GameObject.Find("AntimaterButton").GetComponent<AntimatterManager>();
            antimatterManager.UseAntimatter();
        }
    }else if (Input.GetMouseButtonDown(1)) // Click derecho
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        int layerMask = LayerMask.GetMask("Interactuable"); // Solo detecta objetos en la capa "Interactuable"

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            GameObject clickedObject = hit.collider.gameObject;
            Debug.Log("🟢 Click DERECHO sobre: " + clickedObject.name);

            ElementMovement em = clickedObject.GetComponent<ElementMovement>();
            Element element = clickedObject.GetComponent<Element>();
            Esfera esfera = clickedObject.GetComponent<Esfera>();
            if (em != null && element != null && em.pickedMinus)
            {
                em.pickedMinus = false;
                element.SetElement("+");
                esfera.ActualizarTexto("+");
            }
        }
    }

    if (Input.GetMouseButtonUp(0)) // Soltar click
    {
        ElementMovement.FinalizarDragGlobal(); // Avisamos que terminó el arrastre
    }
}
}
