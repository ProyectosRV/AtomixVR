using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class MenuController : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioSource audioSourceHover;
    public AudioSource audioSourceSeleccion;
    public string nombreEscena;
    public float delay = 2f; // Retardo en segundos antes de cambiar la escena

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSourceHover != null)
        {
            audioSourceHover.Play();
        }
        else
        {
            Debug.LogError("Audio Source Hover no asignado en SonidosBotonCambio.");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (audioSourceSeleccion != null)
        {
            audioSourceSeleccion.Play();
            // Usando Invoke para retrasar el cambio de escena
            Invoke("CambiarEscena", audioSourceSeleccion.clip.length + delay);
        }
        else
        {
            Debug.LogError("Audio Source Seleccion nop asignado en SonidosBotonCambio.");
        }
    }

    void CambiarEscena()
    {
        if (nombreEscena != "Salir")
        {
            SceneManager.LoadScene(nombreEscena, LoadSceneMode.Single);
        }
        else
        {
            Application.Quit();
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }

}