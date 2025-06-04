using UnityEngine;

public class HumoCal : MonoBehaviour
{
    public float tiempoDeVida = 6f; // Tiempo en segundos antes de que se destruya el objeto

    void Start()
    {
        // Destruye el objeto después de 'tiempoDeVida' segundos
        Destroy(gameObject, tiempoDeVida);
    }
}
