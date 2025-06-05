using UnityEngine;
using System;
using System.Collections.Generic;

public class ElementRangeTracker : MonoBehaviour
{
    public static ElementRangeTracker instance;

    private static int minAtomicNumber = int.MaxValue;
    private static int maxAtomicNumber = int.MinValue;
    private static int elementosEnJuego = 0;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public static void UpdateRange()
    {
        GameObject[] elements = GameObject.FindGameObjectsWithTag("Element");
        minAtomicNumber = int.MaxValue;
        maxAtomicNumber = int.MinValue;
        Debug.Log($"Elementos en juego: {elements.Length}");
        foreach (GameObject go in elements)
        {
            Element e = go.GetComponent<Element>();
            if (e == null) continue;

            int atomicNumber = ElementSpawner.staticElementTable.ContainsKey(e.elementName) ? ElementSpawner.staticElementTable[e.elementName] : -1;
            if (atomicNumber == -1) continue;
            if (atomicNumber < minAtomicNumber) minAtomicNumber = atomicNumber;
            if (atomicNumber > maxAtomicNumber) maxAtomicNumber = atomicNumber;
        }
        Debug.Log($"Rango actualizado: {minAtomicNumber} - {maxAtomicNumber}");
        elementosEnJuego = elements.Length;
    }

    public int GetMin() => minAtomicNumber;
    public int GetMax() => maxAtomicNumber;

    public static string GetRandomElementInRange(bool inicial)
    {
        int nuevoIndice = 0;
        if (inicial)
        {
            nuevoIndice = UnityEngine.Random.Range(1, 4);
            return ElementSpawner.GetElementByAtomicNumber(nuevoIndice);
        }

        UpdateRange();
        Debug.Log($"Rango actual: {Math.Max(1, minAtomicNumber - 1)} , {Math.Max(4, maxAtomicNumber - 2)}");
        nuevoIndice = UnityEngine.Random.Range(Math.Max(1, minAtomicNumber - 1), Math.Max(4, maxAtomicNumber - 2));
        return ElementSpawner.GetElementByAtomicNumber(nuevoIndice);
    }
}
