using UnityEngine;
using System.Collections.Generic;

public class ReproducirSonidoAlClic : MonoBehaviour
{
    public AudioClip sonidoAClick;
    public string prefijoNombre = "Element_";
    public float pitchPorDefecto = 1f;
    public float minPitch = 0.5f;
    public float maxPitch = 2f;

    private Dictionary<string, float> pitchPorSufijo = new Dictionary<string, float>();
    private AudioSource fuenteDeAudio;

    void Awake()
    {
        // Inicializar el diccionario de pitches directamente en el código
        pitchPorSufijo = new Dictionary<string, float>()
        {
            { "H", 3f }, { "He", 2.72f }, { "Li", 2.44f }, { "Be", 2.16f }, { "B", 1.88f }, { "C", 1.6f  }, { "N", 1.32f }, { "O", 1.04f }, { "F", 0.76f }, { "Ne", 0.48f },
            { "Na", 0.2f }, { "Mg", 0.2f }, { "Al", 0.2f }, { "Si", 0.2f }, { "P", 0.2f }, { "S", 0.2f }, { "Cl", 0.2f }, { "Ar", 0.2f }, { "K", 0.2f }, { "Ca", 0.2f },
            { "Sc", 0.2f }, { "Ti", 0.2f }, { "V", 0.2f }, { "Cr", 0.2f }, { "Mn", 0.2f }, { "Fe", 0.2f }, { "Co", 0.2f }, { "Ni", 0.2f }, { "Cu", 0.2f }, { "Zn", 0.2f },
            { "Ga", 0.2f }, { "Ge", 0.2f }, { "As", 0.2f }, { "Se", 0.2f }, { "Br", 0.2f }, { "Kr", 0.2f }, { "Rb", 0.2f }, { "Sr", 0.2f }, { "Y", 0.2f }, { "Zr", 0.2f },
            { "Nb", 0.2f }, { "Mo", 0.2f }, { "Tc", 0.2f }, { "Ru", 0.2f }, { "Rh", 0.2f }, { "Pd", 0.2f }, { "Ag", 0.2f }, { "Cd", 0.2f }, { "In", 0.2f }, { "Sn", 0.2f },
            { "Sb", 0.2f }, { "Te", 0.2f }, { "I", 0.2f }, { "Xe", 0.2f }, { "Cs", 0.2f }, { "Ba", 0.2f }, { "La", 0.2f }, { "Ce", 0.2f }, { "Pr", 0.2f }, { "Nd", 0.2f },
            { "Pm", 0.2f }, { "Sm", 0.2f }, { "Eu", 0.2f }, { "Gd", 0.2f }, { "Tb", 0.2f }, { "Dy", 0.2f }, { "Ho", 0.2f }, { "Er", 0.2f }, { "Tm", 0.2f }, { "Yb", 0.2f },
            { "Lu", 0.2f }, { "Hf", 0.2f }, { "Ta", 0.2f }, { "W", 0.2f }, { "Re", 0.2f }, { "Os", 0.2f }, { "Ir", 0.2f }, { "Pt", 0.2f }, { "Au", 0.2f }, { "Hg", 0.2f },
            { "Tl", 0.2f }, { "Pb", 0.2f }, { "Bi", 0.2f }, { "Po", 0.2f }, { "At", 0.2f }, { "Rn", 0.2f }, { "Fr", 0.2f }, { "Ra", 0.2f }, { "Ac", 0.2f }, { "Th", 0.2f },
            { "Pa", 0.2f }, { "U", 0.2f }, { "Np", 0.2f }, { "Pu", 0.2f }, { "Am", 0.2f }, { "Cm", 0.2f }, { "Bk", 0.2f }, { "Cf", 0.2f }, { "Es", 0.2f }, { "Fm", 0.2f },
            { "Md", 0.2f }, { "No", 0.2f }, { "Lr", 0.2f }, { "+", 0.35f }, { "-", 0.3f }
            // Añade aquí más sufijos y sus valores de pitch
        };

        fuenteDeAudio = GetComponent<AudioSource>();
        if (fuenteDeAudio == null)
        {
            Debug.LogError("No se encontró un componente AudioSource en el objeto: " + gameObject.name);
        }

        if (sonidoAClick == null)
        {
            Debug.LogError("No se ha asignado ningún AudioClip al script ReproducirSonidoAlClicPitchDiccionarioEnCodigo en el objeto: " + gameObject.name);
        }

        // Ajustar el pitch inicial basado en el diccionario al inicio (opcional)
        AjustarPitchPorNombre();
    }

    void OnMouseDown()
    {
        AjustarPitchPorNombre();

        // Reproducir el sonido
        if (sonidoAClick != null && fuenteDeAudio != null)
        {
            fuenteDeAudio.PlayOneShot(sonidoAClick);
        }
    }

    void AjustarPitchPorNombre()
    {
        if (fuenteDeAudio != null)
        {
            string nombreObjeto = gameObject.name;
            if (nombreObjeto.StartsWith(prefijoNombre))
            {
                string sufijoNombre = nombreObjeto.Substring(prefijoNombre.Length);

                if (pitchPorSufijo.ContainsKey(sufijoNombre))
                {
                    float nuevoPitch = Mathf.Clamp(pitchPorSufijo[sufijoNombre], minPitch, maxPitch);
                    fuenteDeAudio.pitch = nuevoPitch;
                    // Debug.Log($"Objeto: {nombreObjeto}, Pitch al clic (diccionario en código): {nuevoPitch}");
                }
                else
                {
                    // Usar el pitch por defecto si el sufijo no está en el diccionario
                    float nuevoPitch = Mathf.Clamp(pitchPorDefecto, minPitch, maxPitch);
                    fuenteDeAudio.pitch = nuevoPitch;
                    // Debug.Log($"Objeto: {nombreObjeto}, Pitch al clic (por defecto): {nuevoPitch}");
                }
            }
            else
            {
                Debug.LogWarning($"El nombre del objeto no comienza con el prefijo esperado: {nombreObjeto}");
            }
        }
    }
}