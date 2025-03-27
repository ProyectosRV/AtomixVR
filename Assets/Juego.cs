using UnityEngine;

public class Juego : MonoBehaviour
{
    //arreglo que de tamaño 18 de tipo ElementData
    public ElementData[] elementos = new ElementData[18];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AgregarElemento(ElementData elemento, int posicion)
    {
        Debug.Log("Elemento agregado en la posicion " + posicion);
        Debug.Log("Elemento ID: " + elemento.elementID + ", Número Atómico: " + elemento.atomicNumber);
        elementos[posicion] = elemento;

        // Agregar la molécula al tablero (pintar el tablero)
        // Ejecutar algoritmo de juego
        // Respawnear otro átomo
        // Hacer lo de mostrar la info del átomo
    }

    public int PosIntermedia(Element e1, Element e2){
        Debug.Log("Posicion intermedia de " + e1.id + " y " + e2.id);
        if (posicion(e1) < posicion(e2)) return posicion(e1) + 1;
        return posicion(e2) + 1;
    }

    public int posicion(Element e){
        for (int i = 0; i < elementos.Length; i++){
            if (elementos[i] == null) continue;
            if (elementos[i].ElementID == e.GetID()) return i;
        }
        return -1;
    }
}
