using UnityEngine;
using System.Collections;

public class SincronizarSonidosInicio : MonoBehaviour
{
    public AudioSource[] fuentesDeAudio;
    public float retrasoInicial = 0f;

    IEnumerator Start()
    {
        // Espera el retraso inicial si lo has configurado
        yield return new WaitForSeconds(retrasoInicial);

        // Reproduce cada fuente de audio
        foreach (AudioSource fuente in fuentesDeAudio)
        {
            if (fuente != null && fuente.clip != null)
            {
                fuente.Play();
            }
            else
            {
                Debug.LogWarning($"Una de las fuentes de audio en {gameObject.name} no tiene un AudioSource asignado o no tiene un clip de audio.");
            }
        }
    }
}