using UnityEngine;
using System.Collections;

public class SincronizarSonidosInicio : MonoBehaviour
{
    public AudioSource[] fuentesDeAudio;
    public float retrasoInicial = 0f;

    IEnumerator Start()
    {
        // Espera opcional antes de iniciar la sincronización
        yield return new WaitForSeconds(retrasoInicial);

        // Tiempo exacto en el que se reproducirán todos
        double tiempoInicio = AudioSettings.dspTime + 0.1; // 100 ms en el futuro

        foreach (AudioSource fuente in fuentesDeAudio)
        {
            if (fuente != null && fuente.clip != null)
            {
                // Programar reproducción sincronizada
                fuente.PlayScheduled(tiempoInicio);
            }
            else
            {
                Debug.LogWarning($"Una de las fuentes de audio en {gameObject.name} no tiene un AudioSource asignado o no tiene un clip de audio.");
            }
        }
    }
}