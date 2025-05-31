using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using Oculus.Interaction.Input;
using System;

public class ElementMovement : MonoBehaviour
{
    public float mouseSpeed = 10f;
    public bool esInteractuable = true;
    public bool isDragging = false;
    public Vector3 offset;

    private Plane movementPlane;
    private bool movido = false;
    private bool unavez = true;
    public bool pickedMinus = false;
    private int posicion;
    private DiskElementManager diskManager;
    private ElementSpawner managerSpawn;

    private HandGrabInteractable interactable;
private bool isRayGrabDragging = false;
    private bool wasBeingGrabbed = false;

    private void Start()
{
    // Escucha de eventos de interacción desde ISDK_InteractableUnityEventWrapper
    var events = GetComponent<InteractableUnityEventWrapper>();
    if (events != null)
    {
        events.WhenSelect.AddListener(() => isRayGrabDragging = true);
        events.WhenUnselect.AddListener(() => isRayGrabDragging = false);
    }
        managerSpawn = GameObject.Find("GameManager").GetComponent<ElementSpawner>();
        diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        if (GetComponent<Collider>() == null)
        {
            gameObject.AddComponent<SphereCollider>();
        }

        interactable = GetComponent<HandGrabInteractable>();
        if (interactable == null)
        {
            interactable = gameObject.AddComponent<HandGrabInteractable>();
        }

        movementPlane = new Plane(Vector3.right, transform.position);
    }

    private void Update()
    {
        bool isOculusDragging = isRayGrabDragging;

        if (esInteractuable && (isDragging || isOculusDragging))
        {
            movido = true;
            Vector3 inputPos = isOculusDragging ? GetProjectedInteractorPosition() : GetMouseWorldPos();
            float yLimitado = Mathf.Clamp(inputPos.y + offset.y, 0.6f, 5.4f);
            float zLimitado = Mathf.Clamp(inputPos.z + offset.z, -2.25f, 2.75f);
            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(transform.position.x, yLimitado, zLimitado),
                mouseSpeed * Time.deltaTime
            );
        }
        else if (movido && !isDragging && !isRayGrabDragging)
        {
            unavez = false;
            isDragging = false;
            movido = false;
            posicion = managerSpawn.calcularPosicion(transform.position);
            if (posicion == -1)
            {
                Debug.LogError("Posicion no encontrada");
                return;
            }
            else
            {
                Debug.Log("Posicion encontrada: " + posicion);
            }
            if (diskManager == null) diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
            diskManager.AgregarEsferaAlDisco(gameObject, posicion, false, true);
        }

        wasBeingGrabbed = isOculusDragging;
    }

    public Vector3 GetMouseWorldPos()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distance;

        if (movementPlane.Raycast(ray, out distance))
        {
            return ray.GetPoint(distance);
        }
        return transform.position;
    }

    public Vector3 GetProjectedInteractorPosition()
    {
        foreach (var interactor in interactable.Interactors)
        {
            if (interactor is MonoBehaviour mb)
            {
                Vector3 controllerPos = mb.transform.position;
                Vector3 toDisk = (transform.position - controllerPos).normalized;

                Ray ray = new Ray(controllerPos, toDisk);

                if (movementPlane.Raycast(ray, out float distance))
                {
                    return ray.GetPoint(distance);
                }
            }
        }
        return transform.position;
    }

    public void setUnaVez(bool value) { unavez = value; }

    public void ForzarInicioDrag()
    {
        if (esInteractuable)
        {
            isDragging = true;
            movementPlane = new Plane(Vector3.right, transform.position);
            offset = transform.position - GetMouseWorldPos();
        }
    }

    public static void FinalizarDragGlobal()
    {
        ElementMovement[] elementos = UnityEngine.Object.FindObjectsByType<ElementMovement>(FindObjectsSortMode.None);
        foreach (var em in elementos)
        {
            if (em.isDragging)
                em.isDragging = false;
        }
    }

    void OnMouseDown()
{
    ForzarInicioDrag();
}

public void SoltarDesdeControl()
{
    if (!movido) return;

    unavez = false;
    isDragging = false;
    movido = false;
    posicion = managerSpawn.calcularPosicion(transform.position);

    if (posicion == -1)
    {
        Debug.LogError("Posicion no encontrada");
        return;
    }

    Debug.Log("Posicion encontrada: " + posicion);
    if (diskManager == null) diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
    diskManager.AgregarEsferaAlDisco(gameObject, posicion, false, true);
}
}
