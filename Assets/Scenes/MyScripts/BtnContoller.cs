using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement; // Necesario para cambiar de escenas

public class BtnController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Image buttonImage;
    public string action; // Nueva variable para definir la acción del botón
    public float highlightedAlpha = 0.5f;  // Transparencia cuando el puntero está sobre el botón
    public float normalAlpha = 0f; // Transparencia normal (al principio)
    public float pointerDistance = 10f; // Distancia del puntero para el raycast

    private bool isPointerOver = false; // Controla si el puntero está sobre el botón

    public AudioSource buttonAudioSource; // Referencia al AudioSource
    public AudioClip clickSound; // El sonido que se reproducirá cuando se hace clic

    void Start()
    {
        buttonImage = GetComponent<Image>(); // Obtiene el componente Image del botón
        SetTransparency(normalAlpha); // Inicia el botón como transparente

        if (buttonAudioSource == null)
        {
            buttonAudioSource = GetComponent<AudioSource>(); // Intenta obtener el AudioSource si no está asignado
        }

        if (clickSound != null && buttonAudioSource != null)
        {
            buttonAudioSource.clip = clickSound; // Asigna el clip de audio al AudioSource
        }
        else
        {
            Debug.LogWarning("El AudioSource o el AudioClip no están correctamente asignados.");
        }
    }

    void Update()
    {
        if (isPointerOver)
        {
            SetTransparency(highlightedAlpha); // Cambia la transparencia cuando el puntero está sobre el botón
        }
        else
        {
            SetTransparency(normalAlpha); // Restaura la transparencia cuando el puntero no está sobre el botón
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Verifica si el puntero está sobre el botón y si se ha hecho clic
        if (isPointerOver)
        {
            ExecuteAction(); // Ejecuta la acción definida en 'action'
            PlayClickSound(); // Reproduce el sonido
        }
    }

    // Reproduce el sonido al hacer clic
    void PlayClickSound()
    {
        if (buttonAudioSource != null && buttonAudioSource.clip != null)
        {
            buttonAudioSource.Play(); // Reproduce el sonido
        }
        else
        {
            Debug.LogWarning("No hay sonido asignado al AudioSource.");
        }
    }

    // Cambia la transparencia del botón
    void SetTransparency(float alpha)
    {
        Color currentColor = buttonImage.color;
        currentColor.a = alpha; // Cambia la transparencia
        buttonImage.color = currentColor;
    }

    // Este método se llama cuando el puntero entra en el botón
    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;  // Se activa cuando el puntero entra en el botón
    }

    // Este método se llama cuando el puntero sale del botón
    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;  // Se desactiva cuando el puntero sale del botón
    }

    // Método para ejecutar la acción según el valor de 'action'
    void ExecuteAction()
    {
        switch (action)
        {
            case "Jugar":
                // Cambiar a la escena de SampleScene
                SceneManager.LoadScene("SampleScene");
                Debug.Log("Cambiando a la escena de juego...");
                break;

            case "Salir":
                // Salir del juego
                Application.Quit();
                Debug.Log("Saliendo del juego...");
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                #endif
                break;

            case "Tutorial":
                // Cambiar a la escena de tutorial
                SceneManager.LoadScene("Tutorial");
                Debug.Log("Cambiando a la escena de tutorial...");
                break;

            default:
                Debug.LogWarning("Acción no válida: " + action);
                break;
        }
    }
}