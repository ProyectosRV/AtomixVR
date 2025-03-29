using System.Collections.Generic;
using UnityEngine;

public class DiskElementManager : MonoBehaviour
{
    public static DiskElementManager instance;
    public Transform playinRing; // Objeto en la escena que representa el anillo
    public Transform puntoCentro;
    private float radio;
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

    public void AgregarEsferaAlDisco(GameObject esfera, int posicion)
    {
        if (!elementosEnDisco.Contains(esfera))
        {
            Debug.Log("Agregando esfera al disco: " + esfera.name);
            elementosEnDisco.Insert(posicion, esfera);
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

    public void ReposicionarEsferas()
    {
        if (playinRing == null || elementosEnDisco.Count == 0) Debug.Log("No hay elementos en el disco.");
        float radio = playinRing.localScale.x / 2f * 0.75f;
        float anguloIncremento = 360f / elementosEnDisco.Count;

        for (int i = 0; i < elementosEnDisco.Count; i++)
        {
            float angulo = i * anguloIncremento * Mathf.Deg2Rad;
            float x = puntoCentro.position.x;
            float y = puntoCentro.position.y + radio * Mathf.Sin(angulo);
            float z = puntoCentro.position.z + radio * Mathf.Cos(angulo);
            
            elementosEnDisco[i].transform.position = new Vector3(x, y, z);
        }
    }

    public int PosIntermedia(Element e1, Element e2){
        Debug.Log("Posicion intermedia de " + e1.id + " y " + e2.id);
        if (posicion(e1) < posicion(e2)) return posicion(e1) + 1;
        return posicion(e2) + 1;
    }

    public int posicion(Element e){
        for (int i = 0; i < elementosEnDisco.Count; i++){
            if (elementosEnDisco[i].GetComponent<Element>().id == e.id) return i;
        }
        return -1;
    }

    public int countElements() => elementosEnDisco.Count;
}
