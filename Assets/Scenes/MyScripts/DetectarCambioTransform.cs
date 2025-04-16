using UnityEngine;

public class DetectarCambioTransform : MonoBehaviour
{
    private Vector3 ultimaPosicion;

    void Start()
    {
        ultimaPosicion = transform.position;
    }

    void OnTransformChanged()
    {
        if (transform.position != ultimaPosicion)
        {
            Debug.Log($"[{Time.frameCount}] Cambio detectado en {name}. Nueva posición: {transform.position}");
            ultimaPosicion = transform.position;
        }
    }
}