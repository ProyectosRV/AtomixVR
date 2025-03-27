using UnityEngine;

public class ElementData
{
    public int atomicNumber;
    public int elementID;

    // Propiedad para AtomicNumber
    public int AtomicNumber
    {
        get { return atomicNumber; }
        set { atomicNumber = value;} // Asegura que sea al menos 1
    }

    // Propiedad para ElementID
    public int ElementID
    {
        get { return elementID; }
        set { elementID = Mathf.Max(0, value); } // Asegura que no sea negativo
    }

    public ElementData(int atomicNumber, int elementID)
    {
        this.AtomicNumber = atomicNumber;
        this.ElementID = elementID;
        Debug.Log($"Elemento creado con AtomicNumber: {atomicNumber}, ElementID: {elementID}");
    }

    // Método para mostrar información
    public void PrintInfo()
    {
        Debug.Log($"Elemento ID: {elementID}, Número Atómico: {atomicNumber}");
    }
}