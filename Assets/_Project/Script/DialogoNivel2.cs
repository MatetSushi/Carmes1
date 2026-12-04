using System.Collections;
using UnityEngine;
using TMPro;

public class DialogoNivel2 : MonoBehaviour
{
    public static DialogoNivel2 Instancia;

    [Header("Referencias UI")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoNombre;
    public TextMeshProUGUI textoDialogo;

    [Header("Animación de Texto")]
    public float typingSpeed = 0.04f;

    [Header("Audio de Texto (Bucle continuo)")]
    public AudioSource audioSource;
    public AudioClip sonidoTecleo;

    [Header("Configuración de Miku")]
    public string nombrePersonaje = "Miku";
    public string tagJugador = "Player";

    [Header("Diálogo al iniciar Level 2")]
    public string mensajeInicial = "¿Dónde estoy? Necesito salir...";
    public float duracionInicial = 4f;

    [Header("Diálogo y Prefab del Fantasma")]
    public GameObject fantasmaPrefab; // Arrastra el Prefab desde tu carpeta Project
    public Transform puntoAparicion;  // Arrastra un Empty Object donde aparecerá
    public string mensajeFantasma = "¿Qué es ese ruido?";
    public float duracionFantasma = 3.5f;

    private Coroutine rutinaActual;
    private bool fantasmaYaVisto = false;

    private void Awake()
    {
        Instancia = this;
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(mensajeInicial))
        {
            MostrarDialogo(mensajeInicial, duracionInicial, nombrePersonaje);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (fantasmaYaVisto) return;

        if (other.CompareTag(tagJugador))
        {
            fantasmaYaVisto = true;

            if (fantasmaPrefab != null)
            {
                Vector3 pos = puntoAparicion != null ? puntoAparicion.position : transform.position;
                Quaternion rot = puntoAparicion != null ? puntoAparicion.rotation : Quaternion.identity;
                Instantiate(fantasmaPrefab, pos, rot);
            }

            MostrarDialogo(mensajeFantasma, duracionFantasma, nombrePersonaje);
        }
    }

    public void MostrarDialogo(string mensaje, float duracion = 3.5f, string nombre = "Miku")
    {
        if (panelDialogo == null || textoDialogo == null) return;

        if (rutinaActual != null)
        {
            StopCoroutine(rutinaActual);
            DetenerAudio();
        }

        rutinaActual = StartCoroutine(RutinaMostrar(nombre, mensaje, duracion));
    }

    private IEnumerator RutinaMostrar(string nombre, string mensaje, float duracion)
    {
        if (textoNombre != null) textoNombre.text = nombre;
        textoDialogo.text = "";
        panelDialogo.SetActive(true);

        IniciarAudio();

        foreach (char letter in mensaje.ToCharArray())
        {
            textoDialogo.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        DetenerAudio();

        yield return new WaitForSeconds(duracion);
        panelDialogo.SetActive(false);
    }

    private void IniciarAudio()
    {
        if (audioSource != null && sonidoTecleo != null)
        {
            audioSource.clip = sonidoTecleo;
            audioSource.loop = true;
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    private void DetenerAudio()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}