using System.Collections.Generic;
using UnityEngine;

public class DiskElementManager : MonoBehaviour
{
    public static DiskElementManager instance;

    public Transform center;
    public float radius = 2.5f;
    public float height = 0.55f;
    public float repositionSpeed = 5f;
    public int maxEsferas = 18;

    private List<GameObject> elementosEnDisco = new List<GameObject>();

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public bool PuedeAgregarEsfera(GameObject esfera)
    {
        if (elementosEnDisco.Count >= maxEsferas && !ElementSelector.IsSpecial(esfera.GetComponent<Element>()?.elementName))
        {
            return false;
        }
        return true;
    }

    public void AgregarEsferaAlDisco(GameObject esfera)
    {
        if (!elementosEnDisco.Contains(esfera))
        {
            elementosEnDisco.Add(esfera);
            ReposicionarEsferas();
        }
    }

    public void EliminarEsfera(GameObject esfera)
    {
        if (elementosEnDisco.Contains(esfera))
        {
            elementosEnDisco.Remove(esfera);
            ReposicionarEsferas();
        }
    }

    void ReposicionarEsferas()
    {
        int count = elementosEnDisco.Count;
        if (count == 0) return;

        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            GameObject go = elementosEnDisco[i];
            if (go == null) continue;

            float radioEsfera = CalcularRadioEsfera(go);
            float adjustedRadius = radius - radioEsfera;

            float angle = angleStep * i * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * adjustedRadius;
            Vector3 destino = center.position + offset;
            destino.y = center.position.y + height;

            StartCoroutine(MoverSuavemente(go.transform, destino));
        }
    }

    float CalcularRadioEsfera(GameObject esfera)
    {
        Renderer rend = esfera.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            return rend.bounds.extents.x;
        }
        return 0.3f;
    }

    System.Collections.IEnumerator MoverSuavemente(Transform obj, Vector3 destino)
    {
        while (Vector3.Distance(obj.position, destino) > 0.01f)
        {
            obj.position = Vector3.MoveTowards(obj.position, destino, repositionSpeed * Time.deltaTime);
            yield return null;
        }
        obj.position = destino;
    }

    public List<GameObject> ObtenerEsferasEnDisco()
    {
        return new List<GameObject>(elementosEnDisco);
    }

    public int ContadorEsferas()
    {
        return elementosEnDisco.Count;
    }
}
