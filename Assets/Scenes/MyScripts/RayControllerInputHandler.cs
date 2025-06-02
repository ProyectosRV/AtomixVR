using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
 
public class RayControllerInputHandler : MonoBehaviour
{
    private InputDevice rightController;
    private InputDevice leftController;
    public string interactableLayerName = "Interactuable";
    public string antimatterLayerName = "Antimater";
    public float raycastDistance = Mathf.Infinity;
 
    private int interactableLayerMask;
    private int antimatterLayerMask;
 
    void Start()
    {
        interactableLayerMask = LayerMask.GetMask(interactableLayerName);
        antimatterLayerMask = LayerMask.GetMask(antimatterLayerName);
 
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
            rightController = devices[0];
 
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0)
            leftController = devices[0];
        if(rightController.isValid){
            Debug.Log("Derecho valido");
        }
        if(leftController.isValid){
            Debug.Log("Izquierdo valido");
        }
    }
 
    void Update()
    {
        if (!rightController.isValid || !leftController.isValid)
            Start(); // Reintenta si se pierde la referencia
        // Intenta castear un rayo desde el controlador derecho si el gatillo está presionado
        CastRayFromInputDevice(rightController);
        // También puedes hacerlo para el controlador izquierdo si lo deseas
        // CastRayFromInputDevice(leftController);
    }
 
    void CastRayFromInputDevice(InputDevice controller)
    {
        Debug.Log("Casteando Rayo");
        if (controller.isValid)
        {
            Debug.Log("Control Valido");
            Vector3 rayOrigin;
            Vector3 rayDirection;

            if (controller.TryGetFeatureValue(CommonUsages.devicePosition, out rayOrigin) &&
                controller.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rayRotation))
            {
                Debug.Log("Toma Valor");
                rayDirection = rayRotation * Vector3.forward;

                bool triggerPressed;
                if (controller.TryGetFeatureValue(CommonUsages.triggerButton, out triggerPressed) && triggerPressed)
                {
                    Debug.Log("Trigger Press");
                    Ray ray = new Ray(rayOrigin, rayDirection);
                    RaycastHit hit;

                    // Raycast contra la capa "Interactuable"
                    if (Physics.Raycast(ray, out hit, raycastDistance, interactableLayerMask))
                    {
                        GameObject clickedObject = hit.collider.gameObject;
                        Debug.Log("🟢 Click con el gatillo del controlador sobre: " + clickedObject.name);

                        Element element = clickedObject.GetComponent<Element>();
                        if (element != null)
                        {
                            TablaAtomos.instance.CambiarTexturaSegunElemento(element.atomicNumber);
                        }

                        ElementMovementOculus em = clickedObject.GetComponent<ElementMovementOculus>();
                        Debug.Log("em: " + em);
                        Debug.Log("em.esInteractuable: " + em.esInteractuable);
                        if (em != null && em.esInteractuable)
                        {
                            Debug.Log("🟢 Es interactuable");
                            em.ForzarInicioDrag(); // Activar arrastre
                        }
                        else
                        {
                            Debug.Log("🔴 No es interactuable");
                            DiskElementManager.minusChecker(clickedObject);
                        }
                    }
                    // Si no golpeó la capa "Interactuable", intenta contra la capa "Antimater"
                    else if (Physics.Raycast(ray, out hit, raycastDistance, antimatterLayerMask))
                    {
                        AntimatterManager antimatterManager = GameObject.Find("AntimaterButton").GetComponent<AntimatterManager>();
                        if (antimatterManager != null)
                        {
                            antimatterManager.UseAntimatter();
                        }
                        else
                        {
                            Debug.LogError("No se encontró el GameObject 'AntimaterButton' con el componente AntimatterManager.");
                        }
                    }
                }
            }
        }
    }
}