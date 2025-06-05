using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;
using System;

public class DiskElementManager : MonoBehaviour
{
    public static DiskElementManager instance;
    public Transform playinRing; // Objeto en la escena que representa el anillo
    public Transform puntoCentro;
    private float radio;
    public int maxEsferas = 18;
    public GameObject spherePrefab;
    public Transform spawnArea;
    private bool masEsperar = false;
    private float nuevaEscala = 1.0f;
    private static bool atomToMinusSelected = false;
    private bool gameOverFlag = false;
    public GameObject esferaActual = null;
    public Transform grabPoint;
    public Transform camara;
    public Transform puntoGameOver;

    private List<GameObject> elementosEnDisco = new List<GameObject>();
    public AudioClip sonidoDeFusion;
    public AudioClip sonidoDeAntimateria;
    public AudioClip sonidoDeDestuccion;
    public AudioClip sonidoDeFinal;
    public AudioSource fusionAudioSource;
    public AudioSource AMB1AudioSource;
    public AudioSource AMB2AudioSource;
    public AudioSource FINALAudioSource;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public List<GameObject> GetElementosEnDisco() => elementosEnDisco;

    public IEnumerator generarSiguienteEsfera(){
        yield return new WaitForSeconds(1f);
        while(masEsperar){
            yield return new WaitForSeconds(0.25f);
        }
        StartCoroutine(esperarYSpawnear());
    }

    public static void minusChecker(GameObject esferaAtomo){
        Debug.Log("atomo: " + esferaAtomo.name + " " + atomToMinusSelected);
        if(atomToMinusSelected && esferaAtomo.GetComponent<Element>().elementName != "-"){
            atomToMinusSelected = !atomToMinusSelected;
            GameObject esferaMenos = null;
            Element[] todosLosElementos = FindObjectsOfType<Element>();
            foreach (Element elem in todosLosElementos)
            {
                if (elem.elementName == "-")
                {
                    Debug.Log("encontrado: " + elem.name);
                    esferaMenos = elem.gameObject;
                    break;
                }
            }
            instance.GetElementosEnDisco().Remove(esferaAtomo);
            instance.StartCoroutine(instance.MoverSuavemente(esferaAtomo.transform, instance.grabPoint.position, 0.5f));
            instance.ReposicionarEsferas();
            Destroy(esferaMenos);
            esferaAtomo.GetComponent<ElementMovement>().esInteractuable = true;
            esferaAtomo.GetComponent<ElementMovement>().setUnaVez(true);
            esferaAtomo.GetComponent<ElementMovement>().pickedMinus = true;
            esferaAtomo.GetComponent<ElementMovementOculus>().esInteractuable = true;
            esferaAtomo.GetComponent<ElementMovementOculus>().setUnaVez(true);
            esferaAtomo.GetComponent<ElementMovementOculus>().pickedMinus = true;
            Esfera esferaScript = esferaAtomo.GetComponent<Esfera>();
            if (esferaScript != null) esferaScript.EnableRayGrabChildren();
        }
    }

    public static void changeMinusChecker(){
        atomToMinusSelected = !atomToMinusSelected;
    }

    private IEnumerator esperarYSpawnear(){
        Vector3 posEsfera = grabPoint.position + new Vector3(1f, 0f, 0f);
        GameObject newSphere = Instantiate(spherePrefab, posEsfera, Quaternion.identity, spawnArea);
        string element = ElementSelector.GetRandomElement(true,false);
        while(element == "+" && contarMas() > 3){
            element = ElementSelector.GetRandomElement(true,false);
        }
        newSphere.GetComponent<Element>().SetElement(element);
        if(element == "-"){
            newSphere.GetComponent<ElementMovement>().esInteractuable = false;
            newSphere.GetComponent<ElementMovementOculus>().esInteractuable = false;
            Esfera esferaScript = newSphere.GetComponent<Esfera>();
            if (esferaScript != null) esferaScript.DisableRayGrabChildren();
            changeMinusChecker();
        }else{
            newSphere.GetComponent<ElementMovement>().esInteractuable = true;
            newSphere.GetComponent<ElementMovementOculus>().esInteractuable = true;
        }
        if (!newSphere.GetComponent<ElementMovement>().esInteractuable || !newSphere.GetComponent<ElementMovementOculus>().esInteractuable)
        {
            Esfera esferaScript = newSphere.GetComponent<Esfera>();
            esferaScript.DisableRayGrabChildren();
        }
        esferaActual = newSphere;
        yield return new WaitForSeconds(0.5f);
    }

    private int contarMas(){
        int count = 0;
        foreach (GameObject esfera in elementosEnDisco){
            if(esfera.GetComponent<Element>().elementName == "+"){
                count++;
            }
        }
        return count;
    }

    public bool PuedeAgregarEsfera(GameObject esfera)
    {
        if (elementosEnDisco.Count >= (maxEsferas + 1) && !ElementSelector.IsSpecial(esfera.GetComponent<Element>()?.elementName))
        {
            return false;
        }
        return true;
    }

    public void AgregarEsferaAlDisco(GameObject esfera, int posicion, bool inicial = false, bool agregar = false)
    {
        if (!elementosEnDisco.Contains(esfera))
        {
            esfera.GetComponent<ElementMovement>().esInteractuable = false;
            esfera.GetComponent<ElementMovementOculus>().esInteractuable = false;
            Esfera esferaScript = esfera.GetComponent<Esfera>();
            if (esferaScript != null) esferaScript.DisableRayGrabChildren();
            Debug.Log("Agregando esfera al disco: " + esfera.name);
            elementosEnDisco.Insert(posicion, esfera);
            imprimirLista();
            ReposicionarEsferas();
            if(!inicial){
                StartCoroutine(EsperarReaccionar(1f, agregar, esfera.GetComponent<Element>().elementName == ""));
            }
        }
    }

    private IEnumerator EsperarReaccionar(float segundos, bool generar, bool antimateria)
    {
        yield return new WaitForSeconds(segundos);
        yield return StartCoroutine(Reaccionar(antimateria));
        Debug.Log("Fin EsperarReaccionar: " + masEsperar);
        if(generar && elementosEnDisco.Count < (maxEsferas + 1)){
            yield return esperarYSpawnear();
        }else if(elementosEnDisco.Count == (maxEsferas + 1)){
            this.gameOverFlag = true;
            yield return new WaitForSeconds(1f);
            yield return gameOver();
        }
    }

    private IEnumerator gameOver(){
        GameObject antimateria = GameObject.Find("AntimaterSphere");
        if (antimateria != null)
        {
            antimateria.GetComponent<ElementMovementOculus>().esInteractuable = false;
            Esfera antimateriaScript = antimateria.GetComponent<Esfera>();
            if (antimateriaScript != null) antimateriaScript.DisableRayGrabChildren();
        }
        Debug.Log("Bankai");
        Score score = GameObject.Find("ScoreTable").transform.GetComponent<Score>();
        GameObject esferaMayor = null; 
        Element elementoMayor = null;
        bool primeraVez = true;

        while(elementosEnDisco.Count > 1){
            int posMitad = elementosEnDisco.Count / 2;
            bool borrarMitad = false;
            bool borrarMitad2 = false;
            bool borrarMayor = false;

            GameObject esferaMitad;
            GameObject esferaMitad2;

            // Obtener esferas
            if(posMitad + 1 < elementosEnDisco.Count){
                esferaMitad = elementosEnDisco[posMitad + 1];
                elementosEnDisco.RemoveAt(posMitad + 1);
            } else {
                esferaMitad = elementosEnDisco[0];
                elementosEnDisco.RemoveAt(0);
            }
            esferaMitad2 = elementosEnDisco[posMitad];
            elementosEnDisco.RemoveAt(posMitad);

            Element elementoMitad = esferaMitad.GetComponent<Element>();
            Element elementoMitad2 = esferaMitad2.GetComponent<Element>();

            StartCoroutine(MoverSuavemente(esferaMitad.transform, puntoCentro.position, 0.3f));
            StartCoroutine(MoverSuavemente(esferaMitad2.transform, puntoCentro.position, 0.3f));
            yield return new WaitForSeconds(0.1f);

            if (sonidoDeFusion != null && fusionAudioSource != null) {
                fusionAudioSource.PlayOneShot(sonidoDeFusion);
            }

            yield return new WaitForSeconds(0.25f);

            GameObject esferaAntiguaMayor = esferaMayor; // Guarda la anterior por si debe destruirse
            if (primeraVez) {
                primeraVez = false;
                if (elementoMitad.atomicNumber < elementoMitad2.atomicNumber) {
                    elementoMayor = elementoMitad2;
                    esferaMayor = esferaMitad2;
                    Destroy(esferaMitad);  // Menor se destruye
                } else {
                    elementoMayor = elementoMitad;
                    esferaMayor = esferaMitad;
                    Destroy(esferaMitad2);
                }
            } else {
                // Comparar cuál es la nueva mayor
                if (elementoMitad.atomicNumber < elementoMitad2.atomicNumber) {
                    if (elementoMayor.atomicNumber < elementoMitad2.atomicNumber) {
                        esferaMayor = esferaMitad2;
                        elementoMayor = elementoMitad2;
                        Destroy(esferaMitad); // Menor
                        Destroy(esferaAntiguaMayor); // Reemplazo, borro anterior
                    } else {
                        Destroy(esferaMitad);
                        Destroy(esferaMitad2);
                    }
                } else {
                    if (elementoMayor.atomicNumber < elementoMitad.atomicNumber) {
                        esferaMayor = esferaMitad;
                        elementoMayor = elementoMitad;
                        Destroy(esferaMitad2); // Menor
                        Destroy(esferaAntiguaMayor); // Reemplazo, borro anterior
                    } else {
                        Destroy(esferaMitad);
                        Destroy(esferaMitad2);
                    }
                }
            }

            // Puntaje
            int puntaje = 0;
            if(elementoMitad.atomicNumber < 1 && elementoMitad2.atomicNumber < 1){
                puntaje = 2;
            } else if(elementoMitad.atomicNumber < 1){
                puntaje = 1 + elementoMitad2.atomicNumber;
            } else if(elementoMitad2.atomicNumber < 1){
                puntaje = 1 + elementoMitad.atomicNumber;
            } else {
                puntaje = elementoMitad.atomicNumber + elementoMitad2.atomicNumber;
            }
            score.ActualizarPuntaje(puntaje);
        }

        if (sonidoDeFinal != null && fusionAudioSource != null) {
            fusionAudioSource.PlayOneShot(sonidoDeFinal);
        }

        // Si queda una sola esfera
        if(elementosEnDisco.Count == 1){
            GameObject esfera = elementosEnDisco[0];
            Element elemento = esfera.GetComponent<Element>();
            elementosEnDisco.RemoveAt(0);

            yield return StartCoroutine(MoverSuavemente(esfera.transform, puntoCentro.position, 0.3f));

            if (elemento.atomicNumber < elementoMayor.atomicNumber) {
                Destroy(esfera);
            } else {
                if (esferaMayor != null && esferaMayor != esfera) {
                    Destroy(esferaMayor);
                }
                esferaMayor = esfera;
                elementoMayor = elemento;
            }

            if(elemento.atomicNumber < 1){
                score.ActualizarPuntaje(1);
            } else {
                score.ActualizarPuntaje(elemento.atomicNumber);
            }

            esferaActual = esferaMayor;
        }

        esferaMayor.GetComponent<ElementMovement>().esInteractuable = false;
        esferaMayor.GetComponent<ElementMovementOculus>().esInteractuable = false;
        Esfera esferaScript = esferaMayor.GetComponent<Esfera>();
        if (esferaScript != null) esferaScript.DisableRayGrabChildren();

        yield return new WaitForSeconds(1f);

        // Apagar audio ambiente
        if (AMB1AudioSource.isPlaying) AMB1AudioSource.Stop();
        if (AMB2AudioSource.isPlaying) AMB2AudioSource.Stop();
        Debug.Log("KABOOM");
        // Encender audio final
        if (!FINALAudioSource.isPlaying) FINALAudioSource.Play();
        Debug.Log("Finalizando juego, esfera mayor: " + esferaMayor.name + " con elemento: " + elementoMayor.elementName);
        // Game Over UI
        Vector3 posFixed = new Vector3(puntoGameOver.position.x + 7f, puntoGameOver.position.y, puntoGameOver.position.z);
        GameOver gameOverHandler = GameObject.Find("GameOver").GetComponent<GameOver>();
        gameOverHandler.Actualizar(elementoMayor, score.GetScore());
        StartCoroutine(MoverCam(camara, posFixed, 10f));
        StartCoroutine(EsperarYMandarAEscena());
    }


    private IEnumerator EsperarYMandarAEscena()
    {
        yield return new WaitForSeconds(8f);
        SceneManager.LoadScene("Menu");
    }

    private IEnumerator MoverCam(Transform cam, Vector3 pos, float duracion){
        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;
            t = Mathf.SmoothStep(0f, 1f, t);
            cam.transform.position = Vector3.Lerp(cam.transform.position, pos, t);
            yield return null;
        }
        cam.transform.position = pos;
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
        float escalaMinima = 0.3f;

        // Cambiar escala solo si hay 10 o más elementos
        if (elementosEnDisco.Count >= 10)
        {
            // Por cada elemento adicional, reducir un poco el tamaño
            float factorReduccion = (elementosEnDisco.Count - 9) * 0.03f;
            nuevaEscala = Mathf.Max(escalaMinima, 1.0f - factorReduccion);
        }else{
            nuevaEscala = 1.0f;
        }

        for (int i = 0; i < elementosEnDisco.Count; i++)
        {
            float angulo = i * anguloIncremento * Mathf.Deg2Rad;
            float x = puntoCentro.position.x;
            float y = puntoCentro.position.y + radio * Mathf.Sin(angulo);
            float z = puntoCentro.position.z + radio * Mathf.Cos(angulo);

            Vector3 targetPosition = new Vector3(x, y, z);
            GameObject esfera = elementosEnDisco[i];

            // Aplicar nueva escala
            esfera.transform.localScale = new Vector3(nuevaEscala, nuevaEscala, nuevaEscala);

            // Mover suavemente a la nueva posición
            StartCoroutine(MoverSuavemente(esfera.transform, targetPosition, 1.5f));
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
        objeto.position = destino;
    }

    public int PosIntermedia(Element e1, Element e2){
        int count = elementosEnDisco.Count;
        int pos1 = posicion(e1);
        int pos2 = posicion(e2);

        if ((pos1 == count - 1 && pos2 == 0) || (pos1 == 0 && pos2 == count - 1))
            return 0;

        if (pos1 < pos2)
            return (pos1 + 1) % count;

        return (pos2 + 1) % count;
    }


    public int posicion(Element e){
        for (int i = 0; i < elementosEnDisco.Count; i++){
            if (elementosEnDisco[i].GetComponent<Element>().id == e.id) return i;
        }
        return -1;
    }

    public int countElements() => elementosEnDisco.Count;

    private IEnumerator Reaccionar(bool antimateria){
        if(antimateria){
            yield return ReaccionAntimateria();
        }
        if(elementosEnDisco.Count < 3) yield break;
        int numeroReacciones = 0;
        for (int i = 0; i < elementosEnDisco.Count; i++){
            if(elementosEnDisco[i].GetComponent<Element>().elementName == "+"){
                GameObject vecinoIzq = i > 0 ? elementosEnDisco[i - 1] : elementosEnDisco[elementosEnDisco.Count - 1];
                GameObject vecinoDer = i < elementosEnDisco.Count - 1 ? elementosEnDisco[i + 1] : elementosEnDisco[0];
                if(vecinoIzq.GetComponent<Element>().elementName == vecinoDer.GetComponent<Element>().elementName && vecinoIzq.GetComponent<Element>().elementName != "+" && vecinoIzq.GetComponent<Element>().elementName != "-"){
                    masEsperar = true;
                    numeroReacciones++;
                    Debug.Log("Fusionando: " + vecinoIzq.name + " y " + vecinoDer.name + " con " + elementosEnDisco[i].GetComponent<Element>().elementName);
                    if (sonidoDeFusion != null && fusionAudioSource != null)
                    {
                        fusionAudioSource.PlayOneShot(sonidoDeFusion);
                        Debug.LogWarning("Reproduciendo");
                    }
                    else
                    {
                        Debug.LogWarning("No se ha asignado el sonido de fusión o la fuente de audio.");
                    }
                    yield return StartCoroutine(fusionar(vecinoIzq, vecinoDer, elementosEnDisco[i]));
                    Debug.Log("Fin fusion");
                    i = 0;
                }
            }
        }

        if(numeroReacciones > 0){
            ReposicionarEsferas();
        }
        Debug.Log("Fin Reacciones");
        masEsperar = false;
    }

    private IEnumerator ReaccionAntimateria(){
        //Obtener posicion de la antimateria
        int posAntimateria = -1;
        for (int i = 0; i < elementosEnDisco.Count; i++){
            if(elementosEnDisco[i].GetComponent<Element>().elementName == ""){
                posAntimateria = i;
                break;
            }
        }

        int mitadElementos = elementosEnDisco.Count / 2;
        Score score = GameObject.Find("ScoreTable").GetComponent<Score>();
        GameObject vecinoIzq = posAntimateria > 0 ? elementosEnDisco[posAntimateria - 1] : elementosEnDisco[elementosEnDisco.Count - 1];
        GameObject vecinoDer = posAntimateria < elementosEnDisco.Count - 1 ? elementosEnDisco[posAntimateria + 1] : elementosEnDisco[0];
        GameObject atomoMedio = elementosEnDisco[posAntimateria];
        int maxVecino = Mathf.Max(vecinoIzq.GetComponent<Element>().atomicNumber, vecinoDer.GetComponent<Element>().atomicNumber);
        while(mitadElementos > 0){
            int elemIzq = vecinoIzq.GetComponent<Element>().atomicNumber;
            int elemDer = vecinoDer.GetComponent<Element>().atomicNumber;
            if(elemIzq < 1)elemIzq = 1;
            if(elemDer < 1)elemDer = 1;

            int maxActual = Mathf.Max(elemIzq, elemDer, maxVecino);
            if(maxActual == elemIzq) maxVecino = elemIzq;
            else if(maxActual == elemDer) maxVecino = elemDer;

            int posIzq = posicion(vecinoIzq.GetComponent<Element>());
            int posDer = posicion(vecinoDer.GetComponent<Element>());
            List<int> indicesCadena = new List<int> { posIzq, posDer};
            indicesCadena.Sort((a, b) => b.CompareTo(a));
            foreach (int i in indicesCadena)
            {
                if (i >= 0 && i < elementosEnDisco.Count)
                    elementosEnDisco.RemoveAt(i);
            }

            if (sonidoDeFusion != null && fusionAudioSource != null)
            {
                fusionAudioSource.PlayOneShot(sonidoDeFusion);
                Debug.LogWarning("Reproduciendo");
            }
            else
            {
                Debug.LogWarning("No se ha asignado el sonido de fusión o la fuente de audio.");
            }

            StartCoroutine(MoverSuavemente(vecinoIzq.transform, atomoMedio.transform.position, 0.75f));
            StartCoroutine(MoverSuavemente(vecinoDer.transform, atomoMedio.transform.position, 0.75f));
            yield return new WaitForSeconds(0.76f);
            score.ActualizarPuntaje(elemIzq + elemDer);
            Destroy(vecinoIzq);
            Destroy(vecinoDer);

            posAntimateria = elementosEnDisco.IndexOf(atomoMedio);
            vecinoIzq = posAntimateria > 0 ? elementosEnDisco[posAntimateria - 1] : elementosEnDisco[elementosEnDisco.Count - 1];
            vecinoDer = posAntimateria < elementosEnDisco.Count - 1 ? elementosEnDisco[posAntimateria + 1] : elementosEnDisco[0];
            mitadElementos -= 2;
        }
        Debug.Log("Antimateria: " + posAntimateria);
        elementosEnDisco.RemoveAt(posAntimateria);
        string elementoResultado = ElementSpawner.GetElementByAtomicNumber(maxVecino + 2);
        GameObject resultado = Instantiate(spherePrefab, atomoMedio.transform.position, Quaternion.identity, spawnArea);
        resultado.GetComponent<Element>().SetElement(elementoResultado);
        resultado.GetComponent<ElementMovement>().esInteractuable = false;
        resultado.GetComponent<ElementMovementOculus>().esInteractuable = false;
        Esfera esferaScript = resultado.GetComponent<Esfera>();
        if (esferaScript != null) esferaScript.DisableRayGrabChildren();
        elementosEnDisco.Insert(posAntimateria, resultado);
        imprimirLista();
        Destroy(atomoMedio);
        yield return new WaitForSeconds(0.5f);
        ReposicionarEsferas();
    }

    private IEnumerator fusionar(GameObject vecinoIzq, GameObject vecinoDer, GameObject atomoMedio)
    {
        Element elementoMedio = atomoMedio.GetComponent<Element>();
        int posMedio = posicion(elementoMedio);
        int posVecinoIzq = posicion(vecinoIzq.GetComponent<Element>());
        int posVecinoDer = posicion(vecinoDer.GetComponent<Element>());

        // Calcular el índice correcto de inserción ANTES de eliminar
        int indiceInsercion = Mathf.Min(posVecinoIzq, posVecinoDer, posMedio);

        // Eliminar los elementos en orden descendente
        List<int> indices = new List<int> { posVecinoIzq, posVecinoDer, posMedio };
        indices.Sort((a, b) => b.CompareTo(a)); // Ordenar descendente

        foreach (int i in indices)
        {
            if (i >= 0 && i < elementosEnDisco.Count)
                elementosEnDisco.RemoveAt(i);
        }

        Debug.Log("ANTES");
        imprimirLista();

        // Esperar la fusión inicial y obtener el nuevo átomo
        GameObject nuevoAtomo = null;
        yield return StartCoroutine(EsperarYCombinar(
            atomoMedio, vecinoIzq, vecinoDer,
            1f, true, indiceInsercion,
            result => nuevoAtomo = result
        ));

        if (nuevoAtomo == null || !elementosEnDisco.Contains(nuevoAtomo)) yield break;

        // Obtener la posición real del nuevo átomo en la lista
        int posNuevo = elementosEnDisco.IndexOf(nuevoAtomo);
        GameObject atomoActual = nuevoAtomo;

        // Bucle de fusiones adicionales
        int posIzq = (posNuevo - 1 + elementosEnDisco.Count) % elementosEnDisco.Count;
        int posDer = (posNuevo + 1) % elementosEnDisco.Count;

        while (
            elementosEnDisco[posIzq].GetComponent<Element>().elementName ==
            elementosEnDisco[posDer].GetComponent<Element>().elementName &&
            posIzq != posDer &&
            elementosEnDisco[posIzq].GetComponent<Element>().elementName != "+" &&
            elementosEnDisco[posIzq].GetComponent<Element>().elementName != "-" &&
            elementosEnDisco.Count > 2)
        {
            Debug.Log("Fusionando: " + elementosEnDisco[posIzq].name + " y " + elementosEnDisco[posDer].name);

            if (sonidoDeFusion != null && fusionAudioSource != null)
            {
                fusionAudioSource.PlayOneShot(sonidoDeFusion);
                Debug.LogWarning("Reproduciendo");
            }
            else
            {
                Debug.LogWarning("No se ha asignado el sonido de fusión o la fuente de audio.");
            }

            // Recolectar y ordenar índices a eliminar
            List<int> indicesCadena = new List<int> { posIzq, posDer, posNuevo };
            indicesCadena.Sort((a, b) => b.CompareTo(a));

            GameObject atomoIzq = elementosEnDisco[posIzq];
            GameObject atomoDer = elementosEnDisco[posDer];

            foreach (int i in indicesCadena)
            {
                if (i >= 0 && i < elementosEnDisco.Count)
                    elementosEnDisco.RemoveAt(i);
            }

            Debug.Log("Actual: " + posNuevo);
            Debug.Log("Izq: " + posIzq +" Der: " + posDer);

            int nuevoIndice = Mathf.Min(posIzq, posDer, posNuevo);

            GameObject nuevoAtomEnCadena = null;
            yield return StartCoroutine(EsperarYCombinar(atomoActual, atomoIzq, atomoDer, 1f, false, nuevoIndice,
                result => nuevoAtomEnCadena = result
            ));

            if (nuevoAtomEnCadena == null || !elementosEnDisco.Contains(nuevoAtomEnCadena)) yield break;

            atomoActual = nuevoAtomEnCadena;
            posNuevo = elementosEnDisco.IndexOf(atomoActual);

            posIzq = (posNuevo - 1 + elementosEnDisco.Count) % elementosEnDisco.Count;
            posDer = (posNuevo + 1) % elementosEnDisco.Count;
            Debug.Log("NUEVO Actual: " + posNuevo);
            Debug.Log("NUEVO Izq: " + posIzq + " Der: " + posDer);
        }
    }


    private IEnumerator EsperarYCombinar(GameObject atomoMedio, GameObject atomoIzq, GameObject atomoDer, float tiempo, bool primeraReaccion, int index, Action<GameObject> onFusionCompletada)
    {
        Vector3 posicionMedia = atomoMedio.transform.position;
        Element elementoMedio = atomoMedio.GetComponent<Element>();
        Score score = GameObject.Find("ScoreTable").transform.GetComponent<Score>();
        int puntaje = 0;

        GameObject newSphere = Instantiate(spherePrefab, posicionMedia, Quaternion.identity, spawnArea);
        newSphere.SetActive(false);

        string newElement = "";
        if (primeraReaccion){
            newElement = ElementSpawner.GetElementByAtomicNumber(atomoIzq.GetComponent<Element>().atomicNumber + 1);
            puntaje = atomoIzq.GetComponent<Element>().atomicNumber + 1;
        }else if (atomoIzq.GetComponent<Element>().atomicNumber < elementoMedio.atomicNumber){
            newElement = ElementSpawner.GetElementByAtomicNumber(elementoMedio.atomicNumber + 1);
           puntaje = elementoMedio.atomicNumber + 1;
        }else{
            newElement = ElementSpawner.GetElementByAtomicNumber(atomoIzq.GetComponent<Element>().atomicNumber + 2);
            puntaje = atomoIzq.GetComponent<Element>().atomicNumber + 2;
        }
        newSphere.GetComponent<Element>().SetElement(newElement);
        newSphere.GetComponent<ElementMovement>().esInteractuable = false;
        newSphere.GetComponent<ElementMovementOculus>().esInteractuable = false;
        Esfera esferaScript = newSphere.GetComponent<Esfera>();
        if (esferaScript != null) esferaScript.DisableRayGrabChildren();
        newSphere.transform.localScale = new Vector3(nuevaEscala, nuevaEscala, nuevaEscala);

        // Asegúrate de que el índice sea válido antes de insertar
        Debug.Log("Index: " + index);
        if (index >= 0 && index < elementosEnDisco.Count){
            elementosEnDisco.Insert(index, newSphere);
        }else{
            elementosEnDisco.Add(newSphere);
        }

        Debug.Log("DESPUES");
        imprimirLista();
        yield return new WaitForSeconds(tiempo);

        // Mover los átomos hacia la nueva posición
        StartCoroutine(MoverSuavemente(atomoIzq.transform, posicionMedia, 1f));
        StartCoroutine(MoverSuavemente(atomoDer.transform, posicionMedia, 1f));
        
        yield return new WaitForSeconds(0.75f);
        Destroy(atomoMedio);
        
        yield return new WaitForSeconds(0.125f);

        if (sonidoDeDestuccion != null && fusionAudioSource != null)
        {
            fusionAudioSource.PlayOneShot(sonidoDeDestuccion);
            Debug.LogWarning("Reproduciendo");
        }
        else
        {
            Debug.LogWarning("No se ha asignado el sonido de antimateria o la fuente de audio.");
        }

        yield return new WaitForSeconds(0.4f);
        newSphere.SetActive(true);
        
        Destroy(atomoIzq);
        Destroy(atomoDer);
        score.ActualizarPuntaje(puntaje);
        // Llamar a la acción una vez completada la fusión
        onFusionCompletada?.Invoke(newSphere);
    }

    public void activateAntimatter(){
        if (gameOverFlag){
            Debug.LogWarning("El juego ya está en Game Over. No se puede activar antimateria.");
            return;
        };
        Debug.Log("Activar antimateria");
        if (sonidoDeAntimateria != null && fusionAudioSource != null)
        {
            fusionAudioSource.PlayOneShot(sonidoDeAntimateria);
            Debug.LogWarning("Reproduciendo");
        }
        else
        {
            Debug.LogWarning("No se ha asignado el sonido de antimateria o la fuente de audio.");
        }
        GameObject antimatter = GameObject.Find("AntimaterSphere");
        Debug.Log(antimatter);
        Instantiate(antimatter, antimatter.transform.position, Quaternion.identity);
        Vector3 posAntimateria = grabPoint.position + new Vector3(1f, 0f, 0f);
        StartCoroutine(MoverSuavemente(antimatter.transform, posAntimateria, 0.5f));
        Destroy(esferaActual);
        antimatter.GetComponent<ElementMovement>().enabled = true;
        antimatter.GetComponent<ElementMovement>().esInteractuable = true;
        antimatter.GetComponent<ElementMovementOculus>().enabled = true;
        antimatter.GetComponent<ElementMovementOculus>().esInteractuable = true;
        antimatter.GetComponent<Element>().enabled = true;
        antimatter.GetComponent<Esfera>().enabled = true;
        Esfera esferaScript = antimatter.GetComponent<Esfera>();
        if (esferaScript != null) esferaScript.EnableRayGrabChildren();
        antimatter.GetComponent<Element>().SetElement("");
        antimatter.transform.localScale = new Vector3(nuevaEscala, nuevaEscala, nuevaEscala);
        esferaActual = antimatter;
        antimatter.layer = LayerMask.NameToLayer("Interactuable");
    }

    private void imprimirLista(){
        foreach (GameObject element in elementosEnDisco){
            Debug.Log(element.GetComponent<Element>().elementName + " : " + element.transform.position + " : " + posicion(element.GetComponent<Element>()));
        }
    }
}
