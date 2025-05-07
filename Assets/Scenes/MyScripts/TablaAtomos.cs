using UnityEngine;
using TMPro;

public class TablaAtomos : MonoBehaviour
{
    public Renderer atomoAct;
    public static TablaAtomos instance;
    //public TextMeshPro nombreAtomoAct;
    //public TextMeshPro info;

    private void Start() {
        CambiarTexturaSegunElemento(1);
    }

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }
    
    public void CambiarTexturaSegunElemento(int numeroAtomico)
    {
        string ruta = "imagenes_Atomos/" + numeroAtomico.ToString(); // sin extensión
        Texture2D textura = Resources.Load<Texture2D>(ruta);
        Renderer renderer = atomoAct.GetComponent<Renderer>();
        if (textura != null)
        {
            if (renderer != null)
            {
                renderer.material.mainTexture = textura;
                Debug.Log("Textura aplicada correctamente: " + ruta);
            }
            else
            {
                Debug.LogWarning("No se encontró Renderer en el objeto.");
            }
        }
        else
        {
            Debug.LogWarning("No se encontró la imagen: " + ruta);
        }
    }
}
