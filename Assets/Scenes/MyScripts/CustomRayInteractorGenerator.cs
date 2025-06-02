/*using UnityEngine;
using UnityEngine.XR;
 
public class CustomRayInteractorGenerator : MonoBehaviour
{
    public XRNode hand = XRNode.RightHand; // Cambia a LeftHand si quieres
    public Material lineMaterial; // Asigna un material visible (ej: Unlit/Color)
 
    void Start()
    {
        GameObject interactor = new GameObject($"CustomRayInteractor_{hand}");
        interactor.transform.parent = transform;
        interactor.transform.localPosition = Vector3.zero;
        interactor.transform.localRotation = Quaternion.identity;
 
        // Agrega LineRenderer
        LineRenderer lr = interactor.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.01f;
        lr.endWidth = 0.005f;
        lr.material = lineMaterial != null ? lineMaterial : new Material(Shader.Find("Unlit/Color")) { color = Color.green };
        lr.useWorldSpace = true;
 
        // Agrega el comportamiento del interactor
        CustomRayInteractor custom = interactor.AddComponent<CustomRayInteractor>();
        custom.inputSource = hand;
        custom.lineRenderer = lr;
    }
}*/