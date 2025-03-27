using UnityEngine;

public class PhysicsDebugger : MonoBehaviour
{
    public GameObject spherePrefab;
    public GameObject playingRing;

    void Start()
    {
        Debug.Log("======= PHYSICS DEBUG START =======");

        if (spherePrefab == null)
        {
            Debug.LogError("spherePrefab no está asignado");
        }
        else
        {
            Rigidbody rb = spherePrefab.GetComponent<Rigidbody>();
            Collider col = spherePrefab.GetComponent<Collider>();

            if (rb == null) Debug.LogError("spherePrefab NO tiene Rigidbody");
            else
            {
                Debug.Log("spherePrefab Rigidbody: gravity=" + rb.useGravity + ", kinematic=" + rb.isKinematic + ", detection=" + rb.collisionDetectionMode);
                Debug.Log("Constraints: " + rb.constraints);
            }

            if (col == null) Debug.LogError("spherePrefab NO tiene Collider");
            else Debug.Log("spherePrefab Collider está activo: " + col.enabled);
        }

        if (playingRing == null)
        {
            Debug.LogError("playingRing no está asignado");
        }
        else
        {
            Rigidbody rb = playingRing.GetComponent<Rigidbody>();
            Collider col = playingRing.GetComponent<Collider>();

            if (rb == null) Debug.LogWarning("playingRing NO tiene Rigidbody (OK si es estático)");
            else
            {
                Debug.Log("playingRing Rigidbody: isKinematic=" + rb.isKinematic + ", gravity=" + rb.useGravity);
            }

            if (col == null) Debug.LogError("playingRing NO tiene Collider");
            else
            {
                Debug.Log("playingRing Collider: tipo=" + col.GetType().Name + ", activo=" + col.enabled + ", isTrigger=" + col.isTrigger);
            }
        }

        Debug.Log("======= PHYSICS DEBUG END =======");
    }
}
