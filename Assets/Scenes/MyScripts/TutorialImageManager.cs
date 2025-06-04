using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class TutorialImageManager : MonoBehaviour
{
    public Image tutorialImage; // Asignar en el inspector (UI > Image en el Canvas)
    public float cooldown = 0.5f;

    private List<Sprite> sprites = new List<Sprite>();
    private int currentIndex = 0;
    private bool puedeAvanzar = true;

    private InputDevice rightController;
    private InputDevice leftController;

    void Start()
    {
        // Cargar las 7 imágenes desde Resources/Imagenes_guia/2.png hasta 7.png
        for (int i = 2; i <= 7; i++)
        {
            Sprite sprite = Resources.Load<Sprite>("Imagenes_guia/" + i);
            if (sprite != null)
                sprites.Add(sprite);
            else
                Debug.LogWarning("❌ No se encontró la imagen: img" + i);
        }

        tutorialImage.enabled = false;

        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0) rightController = devices[0];

        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0) leftController = devices[0];
    }

    void Update()
    {
        if (!rightController.isValid || !leftController.isValid)
            Start(); // Reintenta detectar

        if (puedeAvanzar)
        {
            if (rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool aPressed) && aPressed)
            {
                MostrarSiguienteImagen();
            }

            if (leftController.TryGetFeatureValue(CommonUsages.primaryButton, out bool xPressed) && xPressed)
            {
                MostrarSiguienteImagen();
            }
        }
    }

    void MostrarSiguienteImagen()
    {
        if (currentIndex < sprites.Count)
        {
            tutorialImage.sprite = sprites[currentIndex];
            tutorialImage.color = Color.white;
            tutorialImage.enabled = true;
            Debug.Log("✅ Mostrando imagen: " + currentIndex);
            currentIndex++;
        }
        else
        {
            tutorialImage.enabled = false;
        }

        puedeAvanzar = false;
        Invoke(nameof(ReactivarBoton), cooldown);
    }

    void ReactivarBoton()
    {
        puedeAvanzar = true;
    }
}
