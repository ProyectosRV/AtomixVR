using UnityEngine;
using TMPro;

public class GameOver : MonoBehaviour
{
    public GameObject esferaHija; 
    public TextMeshPro textoPuntaje;

    public void Actualizar(Element element, int puntaje)
    {
        esferaHija.GetComponent<Element>().SetElement(element.elementName);
        esferaHija.GetComponent<ElementMovement>().esInteractuable = false;
        esferaHija.GetComponent<ElementMovementOculus>().esInteractuable = false;
        esferaHija.GetComponent<Esfera>().ActualizarTexto(element.elementName);
        esferaHija.GetComponent<Esfera>().ActualizarEscalaTexto(0.55f);
        Esfera esferaScript = esferaHija.GetComponent<Esfera>();
        esferaScript.DisableRayGrabChildren();
        if (textoPuntaje != null)
        {
            textoPuntaje.text = "Puntaje final: " + puntaje.ToString();
        }
        else
        {
            Debug.LogWarning("El texto de puntaje no está asignado.");
        }
    }
}
