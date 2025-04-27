using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    private TextMeshPro textMeshActual;
    private int score = 0;
    private int scoreToAntimatter = 500;

    void Start()
    {
        CrearTexto();
    }

    void Update()
    {
        if (score >= scoreToAntimatter)
        {
            scoreToAntimatter = (int)(scoreToAntimatter * 1.5f);
            AntimatterManager.instance.AddAntimatter();
        }
    }

    public int GetScore() => score;

    private void CrearTexto()
    {
        GameObject textoObjeto = new GameObject("TextoScore");
        textoObjeto.transform.SetParent(transform);

        textoObjeto.transform.localPosition = new Vector3(0.05f, 0f, -0.85f);
        textoObjeto.transform.rotation = Quaternion.LookRotation(textoObjeto.transform.position - Camera.main.transform.position);

        textMeshActual = textoObjeto.AddComponent<TextMeshPro>();
        textMeshActual.text = "Puntaje:\n" + score;
        textMeshActual.fontSize = 3.5f;
        textMeshActual.lineSpacing = 75f; // Ajustar el espaciado de las líneas
        textMeshActual.alignment = TextAlignmentOptions.Center;
        textMeshActual.color = Color.white;
        textMeshActual.enableWordWrapping = false;
        textMeshActual.fontStyle = FontStyles.Bold;
    }

    public void ActualizarPuntaje(int nuevoPuntaje)
    {
        score += nuevoPuntaje;
        textMeshActual.text = "Puntaje:\n" + score;
    }
}