using UnityEngine;
using System.Collections.Generic;

public class ElementReactionManager : MonoBehaviour
{
    public float reactionRadius = 0.6f; // distancia para considerar "vecinos"
    public LayerMask elementLayer;
    public int scorePerReaction = 5;
    public int antimatterThreshold = 5;
    public int scoreThreshold = 20;

    private int numeroReacciones = 0;

    public void CheckReactions(GameObject placedElement)
    {
        Element central = placedElement.GetComponent<Element>();
        if (central == null) return;

        Collider[] hits = Physics.OverlapSphere(placedElement.transform.position, reactionRadius, elementLayer);
        List<Element> vecinos = new List<Element>();

        foreach (Collider col in hits)
        {
            if (col.gameObject == placedElement) continue;
            Element other = col.GetComponent<Element>();
            if (other != null)
            {
                vecinos.Add(other);
            }
        }

        if (vecinos.Count < 2) return;

        Element vecinoIzq = vecinos[0];
        Element vecinoDer = vecinos[1];

        if (vecinoIzq.elementName == vecinoDer.elementName)
        {
            int n;
            if (int.TryParse(vecinoIzq.elementName, out n))
            {
                numeroReacciones++;
                Vector3 fusionPoint = placedElement.transform.position;

                int m;
                int n_intermedio;

                if (numeroReacciones == 1)
                {
                    n_intermedio = n + 1;
                    ScoreManager.instance.AddScore(2 * n);
                }
                else if (n < GetAtomicNumber(central.elementName))
                {
                    m = n + 1;
                    ScoreManager.instance.AddScore(2 * m + 2);
                }
                else
                {
                    m = n + 2;
                    ScoreManager.instance.AddScore(2 * n + 4);
                }

                Destroy(vecinoIzq.gameObject);
                Destroy(vecinoDer.gameObject);
                Destroy(placedElement);

                SpawnElementAt(fusionPoint, (numeroReacciones == 1) ? n + 1 : ((n < GetAtomicNumber(central.elementName)) ? n + 1 : n + 2));

                if (numeroReacciones >= antimatterThreshold || ScoreManager.instance.GetScore() >= scoreThreshold)
                {
                    AntimatterManager.instance.AddAntimatter(1);
                }
            }
        }
    }

    int GetAtomicNumber(string elementName)
    {
        return ElementSpawner.staticElementTable.ContainsKey(elementName) ? ElementSpawner.staticElementTable[elementName] : 0;
    }

    void SpawnElementAt(Vector3 position, int atomicNumber)
    {
        string newElementName = ElementSpawner.GetElementByAtomicNumber(atomicNumber);
        GameObject newElement = Instantiate(ElementSpawner.instance.spherePrefab, position, Quaternion.identity);
        newElement.GetComponent<Element>().SetElement(newElementName);
    }
}
