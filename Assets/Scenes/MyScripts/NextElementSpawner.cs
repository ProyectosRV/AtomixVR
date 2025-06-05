using UnityEngine;
using System.Collections.Generic;

public class NextElementSpawner : MonoBehaviour
{
    public GameObject spherePrefab;
    public Transform visualPreviewPoint;
    public Transform grabPoint;
    public Transform spawnArea;
    public Transform ringCenter;
    public float snapRadius = 2.6f;
    public float snapThreshold = 0.3f;
    public float innerSnapLimit = 1.8f; // inner radius to exclude center
    public string currentElement;

    private GameObject currentVisual;
    private GameObject currentGrabSphere;
    private ElementSpawner elementSpawner;
    private bool canGrab = true;

void Start()
{
    //PositionGrabPoint();
    //PositionGrabPointAtCenter();
    StartCoroutine(WaitForElementSpawnerReady());
}
void PositionGrabPoint()
{
    if (visualPreviewPoint != null)
{
    visualPreviewPoint.position = grabPoint.position;
}

    if (ringCenter == null || grabPoint == null || Camera.main == null) return;

    Vector3 direction = (Camera.main.transform.position - ringCenter.position).normalized;
    Vector3 lateral = Vector3.Cross(Vector3.up, direction).normalized; // lateral respecto al disco

    float distanciaDesdeDisco = 3f;
    Vector3 posicion = ringCenter.position + lateral * distanciaDesdeDisco;
    posicion.y = ringCenter.position.y + 0.55f;

    grabPoint.position = posicion;
}
void PositionGrabPointAtCenter()
{
    if (ringCenter == null || grabPoint == null) return;

    Vector3 posicion = ringCenter.position;
    posicion.y = ringCenter.position.y + 0.55f;
    grabPoint.position = posicion;
}

private System.Collections.IEnumerator WaitForElementSpawnerReady()
{
    elementSpawner = FindFirstObjectByType<ElementSpawner>();

    if (elementSpawner == null)
    {
        Debug.LogError("ElementSpawner no fue encontrado en la escena.");
        yield break;
    }

    // Esperar hasta que elementKeys esté inicializado
    while (elementSpawner.GetElementKeys() == null || elementSpawner.GetElementKeys().Count == 0)
    {
        yield return null; // esperar 1 frame
    }

    PrepareNextElement();
}




public void PrepareNextElement()
{
    Debug.Log("✔ PrepareNextElement() llamado");

    if (currentVisual != null) Destroy(currentVisual);

    currentElement = ElementSelector.GetRandomElement(true, false);
    Vector3 directionToCamera = (Camera.main.transform.position - ringCenter.position).normalized;
    directionToCamera.y = 0f;

    Renderer r = spherePrefab.GetComponentInChildren<Renderer>();

    Vector3 posicion = ringCenter.position + new Vector3(0f, 0f, 0f);
;
    posicion.y = ringCenter.position.y;

    grabPoint.position = posicion;
    visualPreviewPoint.position = posicion;

    currentVisual = Instantiate(spherePrefab, posicion, Quaternion.identity, spawnArea);

    Element e = currentVisual.GetComponent<Element>();
    if (e != null)
    {
        e.SetElement(currentElement);
    }
    else
    {
        Debug.LogError("❌ El prefab asignado no tiene el componente Element.");
    }

    Rigidbody rb = currentVisual.GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    Collider col = currentVisual.GetComponent<Collider>();
    if (col != null) col.enabled = true;

    ElementMovement em = currentVisual.GetComponent<ElementMovement>();
    ElementMovementOculus emOculus = currentVisual.GetComponent<ElementMovementOculus>();
    if (em != null)
    {
        em.enabled = true;
        em.esInteractuable = true;
    }

    if(emOculus != null)
    {
        emOculus.enabled = true;
        emOculus.esInteractuable = true;
    }

    canGrab = true;
    Debug.Log("✔ Elemento generado: " + currentElement);
    if(currentElement == "-"){
        em.esInteractuable = false;
        emOculus.esInteractuable = false;
        Esfera esferaScript = currentVisual.GetComponent<Esfera>();
        esferaScript.DisableRayGrabChildren();
        canGrab = false;
        DiskElementManager.changeMinusChecker();
    }
    if(!em.esInteractuable){
        Esfera esferaScript = currentVisual.GetComponent<Esfera>();
        esferaScript.DisableRayGrabChildren();
    }
    DiskElementManager diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
    diskManager.esferaActual = currentVisual;
}

public void GrabElement()
{
    Debug.Log("➡ GrabElement() llamado, instancia del elemento en GrabPoint");

    if (!canGrab || currentVisual == null) return;

    currentGrabSphere = Instantiate(spherePrefab, grabPoint.position, Quaternion.identity, spawnArea);
    currentGrabSphere.GetComponent<Element>().SetElement(currentElement);

    // ✅ Activar físicas
    Rigidbody rb = currentGrabSphere.GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    // ✅ Activar colisionador
    Collider col = currentGrabSphere.GetComponent<Collider>();
    if (col != null) col.enabled = true;

    // ✅ Habilitar movimiento y marcar como interactuable
    ElementMovement move = currentGrabSphere.GetComponent<ElementMovement>();
    if (move != null)
    {
        move.enabled = true;
        move.esInteractuable = true;
    }

    Destroy(currentVisual);
    currentVisual = null;
    canGrab = false;
}
    public void OnElementPlaced()
    {
        PrepareNextElement();
    }

    public void OnGrabCancelled()
    {
        PrepareNextElement();
    }
}

