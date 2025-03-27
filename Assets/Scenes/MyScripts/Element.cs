using UnityEngine;
using TMPro;

public class Element : MonoBehaviour
{
    public string elementName;
    public int atomicNumber;
    public int id;
    private Renderer sphereRenderer;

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
        sphereRenderer = GetComponent<Renderer>();
        sphereRenderer.material.color = GetColorForElement(elementName);
    }

    Color GetColorForElement(string element)
    {
        int hash = element.GetHashCode();
        float r = (hash & 0xFF) / 255f;
        float g = ((hash >> 8) & 0xFF) / 255f;
        float b = ((hash >> 16) & 0xFF) / 255f;
        return new Color(r, g, b);
    }

    public int GetAtomicNumber() => atomicNumber;
    public int GetID() => id;
}
