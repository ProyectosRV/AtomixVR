using UnityEngine;

public class SpecialElementEffect : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (!ElementSelector.IsSpecial(GetComponent<Element>()?.elementName)) return;
        if (!collision.gameObject.CompareTag("Element")) return;

        Element target = collision.gameObject.GetComponent<Element>();
        if (target == null) return;

        string current = target.elementName;
        int currentAtomicNumber = ElementSpawner.staticElementTable.ContainsKey(current) ? ElementSpawner.staticElementTable[current] : -1;
        if (currentAtomicNumber == -1) return;

        string newElement = current;

        if (ElementSelector.IsPlus(GetComponent<Element>().elementName))
        {
            newElement = ElementSpawner.GetElementByAtomicNumber(currentAtomicNumber + 1);
        }
        else if (ElementSelector.IsMinus(GetComponent<Element>().elementName))
        {
            newElement = ElementSpawner.GetElementByAtomicNumber(Mathf.Max(1, currentAtomicNumber - 1));
        }

        // Reemplazar el target con el nuevo elemento
        Vector3 pos = target.transform.position;
        Destroy(target.gameObject);
        GameObject newObj = Instantiate(ElementSpawner.instance.spherePrefab, pos, Quaternion.identity);
        newObj.GetComponent<Element>().SetElement(newElement);

        Destroy(this.gameObject); // destruir el especial
    }
}
