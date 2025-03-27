using UnityEngine;
using System.Collections.Generic;

public class ElementRangeTracker : MonoBehaviour
{
    public static ElementRangeTracker instance;

    private int minAtomicNumber = int.MaxValue;
    private int maxAtomicNumber = int.MinValue;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void UpdateRange()
    {
        GameObject[] elements = GameObject.FindGameObjectsWithTag("Element");
        minAtomicNumber = int.MaxValue;
        maxAtomicNumber = int.MinValue;

        foreach (GameObject go in elements)
        {
            Element e = go.GetComponent<Element>();
            if (e == null) continue;

            int atomicNumber = ElementSpawner.staticElementTable.ContainsKey(e.elementName) ? ElementSpawner.staticElementTable[e.elementName] : -1;
            if (atomicNumber == -1) continue;

            if (atomicNumber < minAtomicNumber) minAtomicNumber = atomicNumber;
            if (atomicNumber > maxAtomicNumber) maxAtomicNumber = atomicNumber;
        }
    }

    public int GetMin() => minAtomicNumber;
    public int GetMax() => maxAtomicNumber;

    public string GetRandomElementInRange()
    {
        UpdateRange();

        int lowerBound = Mathf.Max(1, minAtomicNumber - 1);
        int upperBound = Mathf.Min(maxAtomicNumber + 2, ElementSpawner.staticElementTable.Count);

        List<string> possibleElements = new List<string>();
        foreach (var pair in ElementSpawner.staticElementTable)
        {
            if (pair.Value >= lowerBound && pair.Value <= upperBound)
            {
                possibleElements.Add(pair.Key);
            }
        }

        if (possibleElements.Count == 0) return "H";
        return possibleElements[Random.Range(0, possibleElements.Count)];
    }

    public string GetRandomWithSpecials()
    {
        return ElementSelector.GetRandomElement(true);
    }
}
