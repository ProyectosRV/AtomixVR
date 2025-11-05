using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class RayControllerInputHandler : MonoBehaviour
{
    private InputDevice rightController;
    private InputDevice leftController;

    public string interactableLayerName = "Interactuable";
    public string antimatterLayerName = "Antimater";
    public float raycastDistance = 50f;

    public Transform rightRayOriginObject;
    public Transform leftRayOriginObject;

    private int interactableLayerMask;
    private int antimatterLayerMask;
    private bool wasTriggerPressedLastFrameRight = false;
    private bool wasTriggerPressedLastFrameLeft = false;

    private bool canGrab = true;
    public float grabDelaySeconds = 0.75f;

    void Start()
    {
        int interactableLayer = LayerMask.NameToLayer(interactableLayerName);
        int antimatterLayer = LayerMask.NameToLayer(antimatterLayerName);

        interactableLayerMask = 1 << interactableLayer;
        antimatterLayerMask = 1 << antimatterLayer;

        Debug.Log("🧪 Capa 'Interactuable': " + interactableLayer);
        Debug.Log("🧪 Máscara de 'Interactuable': " + interactableLayerMask);
        Debug.Log("🧪 Capa 'Antimater': " + antimatterLayer);
        Debug.Log("🧪 Máscara de 'Antimater': " + antimatterLayerMask);

        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0) rightController = devices[0];

        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0) leftController = devices[0];

        if (rightController.isValid) Debug.Log("✅ Control derecho válido");
        if (leftController.isValid) Debug.Log("✅ Control izquierdo válido");
    }

    void Update()
    {
        if (!rightController.isValid && !leftController.isValid)
        {
            Start();
        }
        else
        {
            if (rightController.isValid){
                CastRayFromInputDevice(rightController, rightRayOriginObject, ref wasTriggerPressedLastFrameRight);
            }
            if (leftController.isValid){
                CastRayFromInputDevice(leftController, leftRayOriginObject, ref wasTriggerPressedLastFrameLeft);
            }
        }
    }

    void CastRayFromInputDevice(InputDevice controller, Transform rayOriginObject, ref bool wasTriggerPressedLastFrame)
    {
        if (!controller.isValid || rayOriginObject == null)
        {
            Debug.LogWarning("⚠️ Dispositivo no válido o rayOriginObject no asignado.");
            return;
        }

        Vector3 rayOrigin = rayOriginObject.position;
        Vector3 rayDirection = rayOriginObject.forward;

        Debug.DrawRay(rayOrigin, rayDirection * 50f, Color.red, 1.0f);

        if (controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed))
        {
            if (!triggerPressed && wasTriggerPressedLastFrame)
            {
                OnRelease();
            }

            if (triggerPressed && canGrab)
            {
                Ray ray = new Ray(rayOrigin, rayDirection);
                RaycastHit hit;
                bool grabExitoso = false;

                if (Physics.Raycast(ray, out hit, raycastDistance, interactableLayerMask))
                {
                    GameObject clickedObject = hit.collider.gameObject;
                    Debug.Log("🟢 Impacto con objeto interactuable: " + clickedObject.name);

                    Element element = clickedObject.GetComponent<Element>();
                    if (element != null)
                        TablaAtomos.instance.CambiarTexturaSegunElemento(element.atomicNumber);

                    ElementMovementOculus em = clickedObject.GetComponent<ElementMovementOculus>();
                    if (em != null && em.esInteractuable)
                    {
                        Debug.Log("✅ Es interactuable → Inicia agarre");
                        em.ForzarInicioDrag();
                        grabExitoso = true;
                    }
                    else
                    {
                        Debug.Log("⛔ No es interactuable o no tiene el componente");
                        DiskElementManager.minusChecker(clickedObject);
                        grabExitoso = true;
                    }
                }
                else if (Physics.Raycast(ray, out hit, raycastDistance, antimatterLayerMask))
                {
                    Debug.Log("🧪 Impacto en Antimater: " + hit.collider.gameObject.name);
                    AntimatterManager antimatterManager = GameObject.Find("AntimaterButton")?.GetComponent<AntimatterManager>();
                    if (antimatterManager != null)
                    {
                        antimatterManager.UseAntimatter();
                        grabExitoso = true;
                    }
                    else
                    {
                        Debug.LogError("❌ No se encontró AntimatterManager.");
                    }
                }
                else
                {
                    Debug.Log("❌ Raycast con máscara no impactó nada relevante.");
                }

                // 👇 Delay tras cualquier agarre exitoso
                if (grabExitoso)
                {
                    StartCoroutine(DelayAntesDePermitirAgarre());
                }
            }
            else if (triggerPressed && !canGrab)
            {
                Debug.Log("⏳ No se puede agarrar todavía (delay activo)");
            }

            wasTriggerPressedLastFrame = triggerPressed;
        }
        if(controller.TryGetFeatureValue(CommonUsages.secondaryButton, out bool secondaryButtonPressed) && secondaryButtonPressed){
            Debug.Log("🟣 Botón secundario presionado");
            Ray ray = new Ray(rayOrigin, rayDirection);
            RaycastHit hit;
            bool grabExitoso = false;

            if (Physics.Raycast(ray, out hit, raycastDistance, interactableLayerMask))
            {
                GameObject clickedObject = hit.collider.gameObject;
                Debug.Log("🟢 Secondary sobre: " + clickedObject.name);

                Element element = clickedObject.GetComponent<Element>();
                ElementMovementOculus em = clickedObject.GetComponent<ElementMovementOculus>();
                Esfera esfera = clickedObject.GetComponent<Esfera>();

                if (em != null && element != null && em.pickedMinus)
                {
                    em.pickedMinus = false;
                    element.SetElement("+");
                    esfera.ActualizarTexto("+");
                }                
            }
        }
    }

    void OnRelease()
    {
        Debug.Log("🟣 Se soltó el gatillo → objeto liberado");
        ElementMovementOculus.FinalizarDragGlobal();
    }

    private IEnumerator DelayAntesDePermitirAgarre()
    {
        canGrab = false;
        Debug.Log($"🕒 Iniciando delay de {grabDelaySeconds} segundos para volver a agarrar...");
        yield return new WaitForSeconds(grabDelaySeconds);
        canGrab = true;
        Debug.Log("✅ Delay finalizado → se puede volver a agarrar");
    }
}