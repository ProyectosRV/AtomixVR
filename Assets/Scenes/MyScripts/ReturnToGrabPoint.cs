using UnityEngine;

public class ReturnToGrabPoint : MonoBehaviour
{
    private NextElementSpawner spawner;
    private Vector3 originalPosition;
    private Vector3 ringCenter;
    private float snapRadius;
    private float snapThreshold;
    private float innerSnapLimit;
    private bool placed = false;

    public void Setup(NextElementSpawner spawnerRef, Vector3 grabPos, Vector3 ringCenterPos, float snapRadiusVal, float snapThresholdVal, float innerLimit)
    {
        spawner = spawnerRef;
        ringCenter = ringCenterPos;
        snapRadius = snapRadiusVal;
        snapThreshold = snapThresholdVal;
        innerSnapLimit = innerLimit;

        // 📌 Disco: escala Y = 0.1, por lo tanto altura física = 0.05
        float alturaDisco = 0.05f;
        float alturaEsfera = 0.3f;
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
            alturaEsfera = rend.bounds.extents.y;

        originalPosition = new Vector3(ringCenter.x, ringCenter.y + alturaDisco + alturaEsfera, ringCenter.z);
        transform.position = originalPosition;
    }

    public void ForzarInicioDrag()
    {
        ElementMovement em = GetComponent<ElementMovement>();
        if (em != null && em.esInteractuable)
        {
            em.isDragging = true;
            em.offset = transform.position - em.GetMouseWorldPos();
        }
    }

    public static void FinalizarDragGlobal()
    {
        ElementMovement[] elementos = Object.FindObjectsByType<ElementMovement>(FindObjectsSortMode.None);
        foreach (var em in elementos)
        {
            if (em.isDragging)
                em.isDragging = false;
        }
    }

    void OnMouseUp()
    {
        Debug.Log("🟡 OnMouseUp fue llamado en: " + gameObject.name);
        if (!placed)
        {
            Vector3 flatPosition = new Vector3(transform.position.x, ringCenter.y, transform.position.z);
            float distanceToRing = Vector3.Distance(flatPosition, ringCenter);

            if (Mathf.Abs(distanceToRing - snapRadius) <= snapThreshold && distanceToRing >= innerSnapLimit)
            {
                if (!DiskElementManager.instance.PuedeAgregarEsfera(gameObject))
                {
                    Debug.Log("❌ Disco lleno. No se puede agregar la esfera.");
                    ReturnToOrigin();
                    return;
                }

                Vector3 direction = (flatPosition - ringCenter).normalized;
                Vector3 snapPosition = ringCenter + direction * snapRadius;
                float alturaDisco = 0.05f;
                float alturaEsfera = 0.3f;
                Renderer rend = GetComponentInChildren<Renderer>();
                if (rend != null)
                    alturaEsfera = rend.bounds.extents.y;
                snapPosition.y = ringCenter.y + alturaDisco + alturaEsfera;
                transform.position = snapPosition;

                placed = true;
                //DiskElementManager.instance.AgregarEsferaAlDisco(gameObject, DiskElementManager.instance.countElements() - 1);
                spawner.OnElementPlaced();
                FindFirstObjectByType<ElementReactionManager>()?.CheckReactions(gameObject);
                Destroy(this);
            }
            else
            {
                ReturnToOrigin();
            }
        }
    }

    void ReturnToOrigin()
    {
        transform.position = originalPosition;
        spawner.OnGrabCancelled();
        Destroy(this);
    }
}
