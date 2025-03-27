using UnityEngine;

public class ElementMovement : MonoBehaviour
{
    public float mouseSpeed = 5f;
    public bool esInteractuable = true;
    private Juego manager;
    [HideInInspector] public bool isDragging = false;
    [HideInInspector] public Vector3 offset;
    
    private Plane movementPlane; // Plano para restringir movimiento en Y-Z
    private bool movido = false;
    private bool ejecutado = false;
    private GameObject ring;
    private int posicion;

    void Start()
    {
        manager = GameObject.Find("GameManager").GetComponent<Juego>();
        ring = GameObject.Find("SpawnArea");
    }

    void Update()
    {
        if (isDragging)
        {
            movido = true;
            Vector3 mousePosition = GetMouseWorldPos();
            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(transform.position.x, mousePosition.y + offset.y, mousePosition.z + offset.z),
                mouseSpeed * Time.deltaTime
            );
        }else if (movido && !isDragging && !ejecutado)
        {
            ejecutado = true;
            Element elemento = GetComponent<Element>();
            Debug.Log(elemento.elementName);
            // Crear un nuevo GameObject para almacenar la información del elemento
            ElementData e = new ElementData(elemento.GetAtomicNumber(), elemento.GetID());
            posicion = ring.GetComponent<ElementSpawner>().calcularPosicion(transform.position);
            if (elemento != null && e != null)
            {
                manager.GetComponent<Juego>().AgregarElemento(e, 1);
            }
            else
            {
                Debug.Log("No se encontró uno de los componentes necesarios en este GameObject.");
            }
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