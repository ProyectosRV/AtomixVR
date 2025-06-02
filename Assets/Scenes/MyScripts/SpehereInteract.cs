/*using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using Oculus.Interaction.Surfaces;

public class SphereInteract : MonoBehaviour
{
    public GameObject sphere; // Esfera ya existente
    public Vector3 snapZoneOffset = new Vector3(0, -0.2f, 0); // Posición relativa del SnapZone

    public void Generate()
    {
        // Añadir Collider si no existe
        if (!sphere.TryGetComponent<Collider>(out var col))
        {
            col = sphere.AddComponent<SphereCollider>();
        }

        // Rigidbody
        if (!sphere.TryGetComponent<Rigidbody>(out var rb))
        {
            rb = sphere.AddComponent<Rigidbody>();
        }
        rb.useGravity = false;
        rb.isKinematic = false;

        // Interactables
        if (!sphere.TryGetComponent<InteractableUnityEventWrapper>(out var interactable))
        {
            interactable = sphere.AddComponent<InteractableUnityEventWrapper>();
        }

        if (!sphere.TryGetComponent<HandGrabInteractable>(out var grabInteractable))
        {
            grabInteractable = sphere.AddComponent<HandGrabInteractable>();
        }

        if (!sphere.TryGetComponent<RayInteractable>(out var rayInteractable))
        {
            rayInteractable = sphere.AddComponent<RayInteractable>();
        }

        // ----- SnapZone -----
        GameObject snapZone = new GameObject("SnapZone_" + sphere.name);
        snapZone.transform.SetParent(sphere.transform);
        snapZone.transform.localPosition = snapZoneOffset;

        // Collider para SnapZone
        var snapCollider = snapZone.AddComponent<BoxCollider>();
        snapCollider.isTrigger = true;
        snapCollider.size = Vector3.one * 0.1f;

        // Rigidbody para SnapZone
        var snapRb = snapZone.AddComponent<Rigidbody>();
        snapRb.useGravity = false;
        snapRb.isKinematic = true;

        // Surface para la SnapZone (requerido por SnapInteractor)
        var snapSurface = snapZone.AddComponent<PlaneSurface>();

        // SnapInteractor (zona donde se puede agarrar un objeto interactuable)
        var snapInteractor = snapZone.AddComponent<SnapInteractor>();
        snapInteractor.Surface = snapSurface;
    }
}*/