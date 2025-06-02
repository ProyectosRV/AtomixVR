using UnityEngine;
using Oculus.Interaction;

public class Esfera : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject esfera;
    public float distanciaExtra = 0.01f;

    private string textoElemento;
    private TextMesh textMeshActual;

    void Start()
    {
        if (esfera == null)
        {
            Debug.LogError("Esfera no asignada.");
            return;
        }

        textoElemento = GetComponent<Element>()?.elementName ?? "?";

        float radio = ObtenerRadioEsfera();
        CrearTextoEnEsfera(radio);
    }

    float ObtenerRadioEsfera()
    {
        SphereCollider collider = esfera.GetComponent<SphereCollider>();
        if (collider != null)
        {
            return collider.radius * esfera.transform.localScale.x + distanciaExtra;
        }

        MeshRenderer renderer = esfera.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            return renderer.bounds.extents.x + distanciaExtra;
        }

        Debug.LogWarning("No se encontró SphereCollider ni MeshRenderer. Usando radio por defecto 1.");
        return 1f;
    }

    void CrearTextoEnEsfera(float radio)
    {
        GameObject textoObjeto = new GameObject("TextoSobreEsfera");
        textoObjeto.transform.SetParent(esfera.transform);

        Vector3 posicionTexto = esfera.transform.position + Camera.main.transform.forward.normalized * radio;
        textoObjeto.transform.position = posicionTexto;

        textoObjeto.transform.LookAt(Camera.main.transform.position);
        textoObjeto.transform.Rotate(0f, 180f, 0f); // para que no se vea al revés

        textMeshActual = textoObjeto.AddComponent<TextMesh>();
        textMeshActual.text = textoElemento;
        textMeshActual.characterSize = radio * 0.55f;
        textMeshActual.anchor = TextAnchor.MiddleCenter;
        textMeshActual.alignment = TextAlignment.Center;
        textMeshActual.color = Color.white;
    }

    public void ActualizarTexto(string nuevoTexto)
    {
        textoElemento = nuevoTexto;

        if (textMeshActual == null)
        {
            textMeshActual = GetComponentInChildren<TextMesh>();
        }

        if (textMeshActual != null)
        {
            textMeshActual.text = textoElemento;
        }
        else
        {
            Debug.LogWarning("No se encontró el TextMesh para actualizar.");
        }
    }

    public void ActualizarEscalaTexto(float escala)
    {
        if (textMeshActual == null)
        {
            textMeshActual = GetComponentInChildren<TextMesh>();
        }

        if (textMeshActual != null)
        {
            textMeshActual.transform.localScale = new Vector3(escala, escala, escala);
        }
    }

    public void DisableRayGrabChildren()
    {
        foreach (Transform child in this.transform)
        {
            if (child.name == "ISDK_RayGrabInteraction")
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    public void EnableRayGrabChildren()
    {
        foreach (Transform child in this.transform)
        {
            child.gameObject.SetActive(true);
        }
    }
}
