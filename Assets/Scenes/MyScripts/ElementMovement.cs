using System.Collections.Generic;
using UnityEngine;

public class ElementMovement : MonoBehaviour
{
    public float mouseSpeed = 5f;
    public bool esInteractuable = true;
    [HideInInspector] public bool isDragging = false;
    [HideInInspector] public Vector3 offset;
    
    private Plane movementPlane; // Plano para restringir movimiento en Y-Z
    private bool movido = false;
    private bool unavez = true;
    public bool pickedMinus = false;
    private int posicion;
    private DiskElementManager diskManager;
    private ElementSpawner managerSpawn;


    void Start()
    {
        managerSpawn = GameObject.Find("GameManager").GetComponent<ElementSpawner>();    
        diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
    }

    public void setUnaVez(bool value){unavez = value;}

    void Update()
    {
        if (unavez && isDragging)
        {
            movido = true;
            Vector3 mousePosition = GetMouseWorldPos();
            float yLimitado = Mathf.Clamp(mousePosition.y + offset.y, 0.6f, 5.4f);
            float zLimitado = Mathf.Clamp(mousePosition.z + offset.z, -2.25f, 2.75f);
            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(transform.position.x, yLimitado, zLimitado),
                mouseSpeed * Time.deltaTime
            );
        }else if (movido && !isDragging)
        {
            unavez = false;
            isDragging = false;
            movido = false;
            posicion = managerSpawn.calcularPosicion(transform.position);
            if(posicion == -1){
                Debug.LogError("Posicion no encontrada");
                return;
            }else{
                Debug.Log("Posicion encontrada: " + posicion);
            }
            if (diskManager == null) diskManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
            diskManager.AgregarEsferaAlDisco(gameObject, posicion, false, true);
        }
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

    public void ForzarInicioDrag()
    {
        if (esInteractuable)
        {
            isDragging = true;
            // Crear un plano perpendicular al eje X para restringir el movimiento en Y-Z
            movementPlane = new Plane(Vector3.right, transform.position);
            offset = transform.position - GetMouseWorldPos();
        }
    }

    public static void FinalizarDragGlobal()
    {
        ElementMovement[] elementos = GameObject.FindObjectsOfType<ElementMovement>();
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
}