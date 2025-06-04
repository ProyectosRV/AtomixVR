using UnityEngine;
using TMPro;

public class Element : MonoBehaviour
{
    public string elementName;
    public int atomicNumber;
    public int id;
    public Renderer sphereRenderer;

    public void SetElement(string name)
    {
        elementName = name;
        Debug.Log("Elemento ES: " + name);
        atomicNumber = ElementSpawner.GetAtomicNumber(name);
        id = ElementSpawner.GetID();
        gameObject.name = "Element_" + name;
        SetVisuals();
    }

    void SetVisuals()
    {
        if (sphereRenderer == null)
            sphereRenderer = GetComponent<Renderer>();

        if (sphereRenderer == null)
        {
            Debug.LogError("❌ No se encontró Renderer en " + gameObject.name);
            return;
        }

        if (Application.isPlaying) 
        {
            sphereRenderer.material = new Material(sphereRenderer.sharedMaterial);
        }

        sphereRenderer.material.color = GetColorForElement(elementName);
    }


    Color GetColorForElement(string element)
    {
        if (element == "+")
            return new Color(0.8f, 0.0f, 0.0f); // Rojo fuerte
        if (element == "-")
            return new Color(0.2f, 0.4f, 0.8f); // Azul más frío
        if (element == "")
            return new Color(1f, 1f, 1f); // Blanco

        int hash = Mathf.Abs(element.GetHashCode());

        // Hue espaciado mejor usando saltos de primos
        float hue = ((hash * 37) % 360) / 360f;

        float saturation = 1f; // máxima saturación
        float value = 1f;      // máxima intensidad

        return Color.HSVToRGB(hue, saturation, value);
    }

    public int GetAtomicNumber() => atomicNumber;
    public int GetID() => id;
}
