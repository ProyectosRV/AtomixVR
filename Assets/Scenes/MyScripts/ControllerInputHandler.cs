using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
 
public class ControllerInputHandler : MonoBehaviour
{
    private InputDevice rightController;
    private InputDevice leftController;
 
    void Start()
    {
        List<InputDevice> devices = new List<InputDevice>();
 
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
            rightController = devices[0];
 
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0)
            leftController = devices[0];
    }
 
    void Update()
    {
        if (!rightController.isValid || !leftController.isValid)
            Start(); // Reintenta si se pierde la referencia
 
        // Botón A (control derecho)
        if (rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool aButtonPressed) && aButtonPressed)
        {
            Debug.Log("Botón A presionado");
        }
 
        // Botón B (control derecho)
        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out bool bButtonPressed) && bButtonPressed)
        {
            Debug.Log("Botón B presionado");
        }
 
        // Trigger derecho
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed) && triggerPressed)
        {
            Debug.Log("Gatillo derecho presionado");
        }
 
        // Grip derecho
        if (rightController.TryGetFeatureValue(CommonUsages.gripButton, out bool gripPressed) && gripPressed)
        {
            Debug.Log("Grip derecho presionado");
        }
 
        // X/Y del control izquierdo
        if (leftController.TryGetFeatureValue(CommonUsages.primaryButton, out bool xButtonPressed) && xButtonPressed)
        {
            Debug.Log("Botón X presionado");
        }
 
        if (leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out bool yButtonPressed) && yButtonPressed)
        {
            Debug.Log("Botón Y presionado");
        }
 
        // Trigger izquierdo
        if (leftController.TryGetFeatureValue(CommonUsages.triggerButton, out bool leftTriggerPressed) && leftTriggerPressed)
        {
            Debug.Log("Gatillo izquierdo presionado");
        }
 
        // Grip izquierdo
        if (leftController.TryGetFeatureValue(CommonUsages.gripButton, out bool leftGripPressed) && leftGripPressed)
        {
            Debug.Log("Grip izquierdo presionado");
        }
    }
}