using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections;

public class EmitirHumoAleatorio : MonoBehaviour
{
    public GameObject humoPrefab;
    public float tiempoMinimo = 2f;
    public float tiempoMaximo = 5f;
    public Transform puntoDeEmision; // Opcional: Define un punto específico donde sale el humo

    private float tiempoSiguienteEmision;

    public AudioClip sonidoEncendido; // El sonido que se reproducirá al encender el humo
    public AudioSource audioFuente;

    void Start()
    {
        ProgramarSiguienteEmision();
    }

    void Update()
    {
        if (Time.time >= tiempoSiguienteEmision)
        {
            EmitirHumo();
            ProgramarSiguienteEmision();
        }
    }

    void ProgramarSiguienteEmision()
    {
        tiempoSiguienteEmision = Time.time + Random.Range(tiempoMinimo, tiempoMaximo);
    }

    public void EmitirHumo()
    {
        if (humoPrefab != null)
        {
            Vector3 posicionEmision = transform.position;
            Quaternion rotacionEmision = Quaternion.identity;

            if (puntoDeEmision != null)
            {
                posicionEmision = puntoDeEmision.position;
                rotacionEmision = puntoDeEmision.rotation;
            }

            Instantiate(humoPrefab, posicionEmision, rotacionEmision);

            // Opcional: Si el prefab de humo tiene un Animator, puedes activarlo aquí
            Animator humoAnimator = humoPrefab.GetComponent<Animator>();
            if (humoAnimator != null)
            {
                // Por ejemplo, activar un trigger llamado "Emitir"
                // humoAnimator.SetTrigger("Emitir");
            }

            // Opcional: Si el prefab de humo tiene un Particle System, puedes hacerlo Play aquí
            ParticleSystem humoParticles = humoPrefab.GetComponent<ParticleSystem>();
            if (humoParticles != null)
            {
                // Asegurarse de que el prefab no esté emitiendo por defecto (en el Inspector del prefab)
                // y activarlo aquí cuando se instancia.ss
                humoParticles.Play();

                if (sonidoEncendido != null && audioFuente != null)
                {
                    audioFuente.PlayOneShot(sonidoEncendido);
                }
                //yield return new WaitForSeconds(4f);

                //shumoParticles.Stop();
            }
        }
        else
        {
            Debug.LogError("El prefab de humo no está asignado en el objeto: " + gameObject.name);
        }
    }
}