using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class TutorialImageManager : MonoBehaviour
{
    public Image tutorialImage; // Asignar en el inspector (UI > Image en el Canvas)
    public float cooldown = 0.2f;
    public bool alturaAjustable = false;
    public Camera targetCamera;

    private int currentIndex = 0;
    private bool puedeAvanzar = true;

    private InputDevice rightController;
    private InputDevice leftController;

    void Start()
    {

        // Iniciar la imagen como invisible
        tutorialImage.enabled = false;

        // Asignar los dispositivos de entrada de los controles
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0) rightController = devices[0];

        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0) leftController = devices[0];


    }

    void Update()
    {
        if (!rightController.isValid && !leftController.isValid)
        {
            Start();
        }
        else
        {
            if (puedeAvanzar)
            {

                
                // Detecta cuando se presiona el botón A (derecho) o el botón X (izquierdo)
                if (rightController.isValid && rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool aPressed) && aPressed)
                {
                    MostrarSiguienteImagen();
                }

                if (leftController.isValid && leftController.TryGetFeatureValue(CommonUsages.primaryButton, out bool xPressed) && xPressed)
                {
                    MostrarSiguienteImagen();
                }
            }
        }
    }

    void MostrarSiguienteImagen()
    {
        if (alturaAjustable && targetCamera != null)
        {
           Vector3 pos = transform.position;
            pos.y = targetCamera.transform.position.y;
            transform.position = pos;
        }

        // Limitar el número de imágenes a 6 (índice de 0 a 6 para 7 imágenes)
        if (currentIndex > 6)
        {
            // Hacer la imagen invisible (transparente)
            tutorialImage.enabled = false;
            puedeAvanzar = false;
            Invoke(nameof(ReactivarBoton), cooldown);
            Debug.Log("✅ Fin de las imágenes, esperando nueva entrada...");
            // Reiniciar el ciclo cuando se presione el botón nuevamente
            currentIndex = 0; // Reinicia el ciclo a la primera imagen
            return; // No hacer nada más
        }

        // Mostrar la siguiente imagen en el índice
        string spritePath = "Imagenes_guia/" + (currentIndex + 1); // Las imágenes van de 2.png a 7.png
        Sprite sprite = Resources.Load<Sprite>(spritePath);

        if (sprite != null)
        {
            tutorialImage.sprite = sprite;
            tutorialImage.color = Color.white; // Asegura que la imagen sea visible
            tutorialImage.enabled = true; // Hacemos visible la imagen
            //Debug.Log("✅ Mostrando imagen: " + (currentIndex + 2)); // Muestra el índice correcto en el log
            currentIndex++;
        }
        else
        {
            Debug.LogWarning("❌ No se encontró la imagen en la ruta: " + spritePath);
        }

        puedeAvanzar = false; // Deshabilitar avance durante el cooldown
        Invoke(nameof(ReactivarBoton), cooldown); // Reactivar el botón después del cooldown
    }

    void ReactivarBoton()
    {
        puedeAvanzar = true; // Reactivar el botón para que se pueda presionar nuevamente
    }
}
