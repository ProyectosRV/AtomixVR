using UnityEngine;
using UnityEngine.XR;
 
public class CustomRayInteractor : MonoBehaviour
{
    public XRNode inputSource = XRNode.RightHand;
    public LineRenderer lineRenderer;
    public float rayLength = 5f;
 
    private InputDevice device;
    private bool isPressed;
 
    void Start()
    {
        device = InputDevices.GetDeviceAtXRNode(inputSource);
    }
 
    void Update()
    {
        if (!device.isValid)
            device = InputDevices.GetDeviceAtXRNode(inputSource);
 
        if (device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue))
            isPressed = triggerValue;
 
        Ray ray = new Ray(transform.position, transform.forward);
        lineRenderer.SetPosition(0, ray.origin);
 
        if (Physics.Raycast(ray, out RaycastHit hit, rayLength))
        {
            lineRenderer.SetPosition(1, hit.point);
 
            ElementMovement em = hit.collider.GetComponent<ElementMovement>();
            if (em != null && em.esInteractuable && isPressed)
            {
                em.ForzarInicioDrag();
            }
        }
        else
        {
            lineRenderer.SetPosition(1, ray.origin + ray.direction * rayLength);
        }
    }
}