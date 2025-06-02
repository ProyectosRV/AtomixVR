using System.Collections.Generic;
using UnityEngine;
 
public class ElementMovementOculus : MonoBehaviour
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
            Debug.Log("Me movieron rico");
            movido = true;
        }else if (movido && !isDragging)
        {
            Debug.Log("Me soltaron rico");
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
 
    public void ForzarInicioDrag()
    {
        Debug.Log("Entra a Interact");
        if (esInteractuable)
        {
            Debug.Log("Me corrooooooooooooooo");
            isDragging = true;
        }
    }
 
    public static void FinalizarDragGlobal()
    {
        ElementMovementOculus[] elementos = GameObject.FindObjectsOfType<ElementMovementOculus>();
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