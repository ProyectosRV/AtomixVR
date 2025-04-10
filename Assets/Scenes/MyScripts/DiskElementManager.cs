using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class DiskElementManager : MonoBehaviour
{
    public static DiskElementManager instance;
    public Transform playinRing; // Objeto en la escena que representa el anillo
    public Transform puntoCentro;
    private float radio;
    public int maxEsferas = 18;
    public GameObject spherePrefab;
    public Transform spawnArea;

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

    public void AgregarEsferaAlDisco(GameObject esfera, int posicion, bool inicial = false)
    {
        if (!elementosEnDisco.Contains(esfera))
        {
            Debug.Log("Agregando esfera al disco: " + esfera.name);
            elementosEnDisco.Insert(posicion, esfera);
            ReposicionarEsferas();
            if(!inicial){
                StartCoroutine(EsperarReaccionar(1f));
            }
        }
    }

    private IEnumerator EsperarReaccionar(float segundos)
    {
        yield return new WaitForSeconds(segundos);
        yield return StartCoroutine(Reaccionar());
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
        if (playinRing == null || elementosEnDisco.Count == 0)
        {
            Debug.Log("No hay elementos en el disco.");
            return;
        }

        float radio = playinRing.localScale.x / 2f * 0.75f;
        float anguloIncremento = 360f / elementosEnDisco.Count;

        for (int i = 0; i < elementosEnDisco.Count; i++)
        {
            float angulo = i * anguloIncremento * Mathf.Deg2Rad;
            float x = puntoCentro.position.x;
            float y = puntoCentro.position.y + radio * Mathf.Sin(angulo);
            float z = puntoCentro.position.z + radio * Mathf.Cos(angulo);
            
            Vector3 targetPosition = new Vector3(x, y, z);
            StartCoroutine(MoverSuavemente(elementosEnDisco[i].transform, targetPosition, 1.5f));
        }
    }

    private IEnumerator MoverSuavemente(Transform objeto, Vector3 destino, float duracion)
    {
        Vector3 inicio = objeto.position;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;
            t = Mathf.SmoothStep(0f, 1f, t); // Suaviza el movimiento
            objeto.position = Vector3.Slerp(inicio, destino, t);
            yield return null;
        }

        objeto.position = destino; // Asegurar la posición final
    }

    public int PosIntermedia(Element e1, Element e2){
        Debug.Log(elementosEnDisco.Count);
        if((posicion(e1) == (elementosEnDisco.Count - 1) && posicion(e2) == 0) ||
            (posicion(e1) == 0 && posicion(e2) == (elementosEnDisco.Count - 1))) return elementosEnDisco.Count;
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

    private IEnumerator Reaccionar(){
        if(elementosEnDisco.Count == (maxEsferas + 2)){
            //TODO GAME OVER
            yield break;
        }
        int numeroReacciones = 0;
        for (int i = 0; i < elementosEnDisco.Count; i++){
            if(elementosEnDisco[i].GetComponent<Element>().elementName == "+"){
                GameObject vecinoIzq = i > 0 ? elementosEnDisco[i - 1] : elementosEnDisco[elementosEnDisco.Count - 1];
                GameObject vecinoDer = i < elementosEnDisco.Count - 1 ? elementosEnDisco[i + 1] : elementosEnDisco[0];
                if(vecinoIzq.GetComponent<Element>().elementName == vecinoDer.GetComponent<Element>().elementName){
                    numeroReacciones++;
                    Debug.Log("Fusionando: " + vecinoIzq.name + " y " + vecinoDer.name + " con " + elementosEnDisco[i].GetComponent<Element>().elementName);
                    fusionar(vecinoIzq, vecinoDer, numeroReacciones == 1, elementosEnDisco[i]);
                }
            }
        }

        if(numeroReacciones > 0){
            Debug.Log("JULIAN Reacciones: " + numeroReacciones);
            yield return new WaitForSeconds(3f);
            ReposicionarEsferas();
        }
    }

    private void fusionar(GameObject vecinoIzq, GameObject vecinoDer, bool primeraReaccion, GameObject atomoMedio){
        if(primeraReaccion){
            Element elementoMedio = atomoMedio.GetComponent<Element>();
            int posmedio = posicion(elementoMedio);
            Debug.Log("mi posicion es: " + posmedio);
            Debug.Log("NO NONONONO");
            imprimirLista();
            elementosEnDisco.RemoveAt(posmedio);
            elementosEnDisco.RemoveAt(posicion(vecinoIzq.GetComponent<Element>()));
            elementosEnDisco.RemoveAt(posicion(vecinoDer.GetComponent<Element>()));
            StartCoroutine(EsperarYCombinar(atomoMedio, vecinoIzq, vecinoDer, 1f, primeraReaccion, posmedio - 1));
        }       
    }

    private IEnumerator EsperarYCombinar(GameObject atomoMedio, GameObject atomoIzq, GameObject atomoDer, float tiempo, bool primeraReaccion, int index)
    {
        Vector3 posicionMedia = atomoMedio.transform.position;
        Element elementoMedio = atomoMedio.GetComponent<Element>();

        GameObject newSphere = Instantiate(spherePrefab, posicionMedia, Quaternion.identity, spawnArea);
        newSphere.SetActive(false);

        string newElement = "";
        if (primeraReaccion)
            newElement = ElementSpawner.GetElementByAtomicNumber(atomoIzq.GetComponent<Element>().atomicNumber + 1);
        else if (atomoIzq.GetComponent<Element>().atomicNumber < elementoMedio.atomicNumber)
            newElement = ElementSpawner.GetElementByAtomicNumber(elementoMedio.atomicNumber + 1);
        else
            newElement = ElementSpawner.GetElementByAtomicNumber(atomoIzq.GetComponent<Element>().atomicNumber + 2);

        newSphere.GetComponent<Element>().SetElement(newElement);
        newSphere.GetComponent<ElementMovement>().esInteractuable = false;

        Debug.Log("JAJUY");
        imprimirLista();

        Debug.Log("INDEX: " + index);
        if (index >= 0){
            elementosEnDisco.Insert(index, newSphere);
            Debug.Log("Insertando nueva esfera: " + newSphere.name + " en la posicion: " + index);
        }else{
            elementosEnDisco.Insert(elementosEnDisco.Count, newSphere);
            Debug.Log("Insertando nueva esfera al final: " + newSphere.name);
        }
        yield return new WaitForSeconds(tiempo);
        Destroy(atomoMedio);
        StartCoroutine(MoverSuavemente(atomoIzq.transform, posicionMedia, 1.5f));
        StartCoroutine(MoverSuavemente(atomoDer.transform, posicionMedia, 1.5f));
        yield return new WaitForSeconds(tiempo * 2f);
        Destroy(atomoIzq);
        Destroy(atomoDer);
        newSphere.SetActive(true);
        Debug.Log("BABAGI");
        imprimirLista();
    }

    private void imprimirLista(){
        foreach (GameObject element in elementosEnDisco){
            Debug.Log(element.GetComponent<Element>().elementName + " : " + element.transform.position + " : " + posicion(element.GetComponent<Element>()));
        }
    }
}
