using UnityEngine;

public class RandomAtomColor : MonoBehaviour
{
    [Tooltip("MeshRenderer de la parte visible (esfera) del átomo.")]
    public MeshRenderer esferaRenderer;

    void Start()
    {
        // 1. Asignar color aleatorio brillante
        if (esferaRenderer != null)
        {
            // Clonar el material para que este átomo tenga uno único
            esferaRenderer.material = new Material(esferaRenderer.material);

            // HSV: tono (0–1), saturación (alta), valor/brillo (alto)
            Color colorAleatorio = Random.ColorHSV(0f, 1f, 0.8f, 1f, 0.8f, 1f);
            esferaRenderer.material.color = colorAleatorio;
        }
        else
        {
            Debug.LogWarning($"[{name}] No se asignó un MeshRenderer.");
        }

        // 2. Rotación aleatoria en X, Y, Z
        Vector3 rotacionAleatoria = new Vector3(
            Random.Range(0f, 360f),
            Random.Range(0f, 360f),
            Random.Range(0f, 360f)
        );

        transform.eulerAngles = rotacionAleatoria;
    }
}