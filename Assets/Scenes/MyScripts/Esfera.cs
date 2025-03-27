using UnityEngine;

public class Esfera : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject esfera;
    public float distanciaExtra = 0.01f;

    private string textoElemento;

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

        TextMesh textMesh = textoObjeto.AddComponent<TextMesh>();
        textMesh.text = textoElemento;
        textMesh.characterSize = radio * 0.55f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = Color.white;
    }
} 
