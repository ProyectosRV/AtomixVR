using UnityEngine;

public class ControlCanvas : MonoBehaviour
{
    public float distancia = 2.0f;
    public bool seguirEnTiempoReal = true;

    void Start()
    {
        if (!seguirEnTiempoReal)
            PosicionarCanvas();
    }

    void Update()
    {
        if (seguirEnTiempoReal)
            PosicionarCanvas();
    }

    void PosicionarCanvas()
    {
        if (Camera.main == null) return;

        Transform cam = Camera.main.transform;
        transform.position = cam.position + cam.forward * distancia;
        transform.rotation = Quaternion.LookRotation(transform.position - cam.position);
    }
}