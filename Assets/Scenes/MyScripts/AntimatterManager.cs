using UnityEngine;
using TMPro;

public class AntimatterManager : MonoBehaviour
{
    public static AntimatterManager instance;
    public int antimatterCount = 0;
    private TextMeshPro textMeshActual;

    void Start()
    {
        instance = this;
        CrearTexto();
    }

    public void AddAntimatter(){antimatterCount++;}
    public void UseAntimatter(){
        if (antimatterCount > 0){
            antimatterCount--;
            ActualizarTexto();
            DiskElementManager elementManager = GameObject.Find("DiskManager").GetComponent<DiskElementManager>();
            elementManager.activateAntimatter();
        }
    }

    private void CrearTexto()
    {
        GameObject textoObjeto = new GameObject("TextoAntimateria");
        textoObjeto.transform.SetParent(transform);

        textoObjeto.transform.localPosition = new Vector3(0.17f, -7.7f, -0.05f);
        textoObjeto.transform.rotation = Quaternion.LookRotation(textoObjeto.transform.position - Camera.main.transform.position);

        textMeshActual = textoObjeto.AddComponent<TextMeshPro>();
        textMeshActual.text = "Antimateria: " + antimatterCount;
        textMeshActual.fontSize = 1.5f;
        textMeshActual.lineSpacing = 75f; // Ajustar el espaciado de las líneas
        textMeshActual.alignment = TextAlignmentOptions.Center;
        textMeshActual.color = Color.white;
        textMeshActual.enableWordWrapping = false;
        textMeshActual.fontStyle = FontStyles.Bold;
    }

    private void ActualizarTexto()
    {
        if (textMeshActual != null)
        {
            textMeshActual.text = "Antimateria: " + antimatterCount;
        }
        else
        {
            Debug.LogWarning("No se encontró el TextMesh para actualizar.");
        }
    }
}
