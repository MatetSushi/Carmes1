using UnityEngine;
using System.Collections;
using TMPro;

public class Event : MonoBehaviour
{
    [Header("Las Dos Chicas")]
    public GameObject chica1;
    public GameObject chica2;
    public float velocidadSalida = 2.5f;
    public float distanciaSalida = 30f;

    [Header("Interfaz de Diálogo (Canvas)")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoNombre;
    public TextMeshProUGUI textoDialogo;

    [Tooltip("Escribe A o B en cada elemento según quién hable en esa línea")]
    public string[] nombresPorLinea;

    [TextArea(2, 4)]
    public string[] lineasTekeTeke;
    public float segundosPorLinea = 5f;
    public float typingSpeed = 0.04f;

    [Header("Audio Campana del Tren")]
    public AudioSource audioSource;
    public AudioClip sonidoCampana;
    public int indiceLineaCampana = 6;

    [Header("Audio de Texto (Bucle continuo)")]
    public AudioSource audioSourceTexto;
    public AudioClip sonidoTecleo;

    private Animator anim1;
    private Animator anim2;
    private bool eventoIniciado = false;
    private bool saliendo = false;
    private float posicionInicialX;
    
    void Start()
    {
        anim1 = chica1.GetComponent<Animator>();
        anim2 = chica2.GetComponent<Animator>();

        anim1.enabled = false;
        anim2.enabled = false;

        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    void Update()
    {
        if (saliendo)
        {
            chica1.transform.Translate(Vector2.right * velocidadSalida * Time.deltaTime);
            chica2.transform.Translate(Vector2.right * velocidadSalida * Time.deltaTime);

            if (chica1.transform.position.x >= posicionInicialX + distanciaSalida)
            {
                chica1.SetActive(false);
                chica2.SetActive(false);
                saliendo = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!eventoIniciado && other.CompareTag("Player"))
        {
            eventoIniciado = true;
            StartCoroutine(ReproducirDialogoAutomatico());
        }
    }

    IEnumerator ReproducirDialogoAutomatico()
    {
        panelDialogo.SetActive(true);

        for (int i = 0; i < lineasTekeTeke.Length; i++)
        {
            if (i == indiceLineaCampana && audioSource != null && sonidoCampana != null)
            {
                audioSource.PlayOneShot(sonidoCampana);
            }

            // Asigna "A" o "B" (si dejaste Nombres Por Linea vacío, alterna A y B automáticamente)
            string hablante = (nombresPorLinea != null && i < nombresPorLinea.Length && !string.IsNullOrEmpty(nombresPorLinea[i]))
                ? nombresPorLinea[i]
                : (i % 2 == 0 ? "A" : "B");

            yield return StartCoroutine(EscribirYEsperar(hablante, lineasTekeTeke[i], segundosPorLinea));
        }

        DetenerAudioTexto();
        panelDialogo.SetActive(false);
        IniciarSalida();
    }

    void IniciarSalida()
    {
        anim1.enabled = true;
        anim1.SetFloat("moveX", 1f);
        anim1.SetFloat("moveY", 0f);
        anim1.speed = 0.6f;

        anim2.enabled = true;
        anim2.SetFloat("moveX", 1f);
        anim2.SetFloat("moveY", 0f);
        anim2.speed = 0.6f;

        posicionInicialX = chica1.transform.position.x;
        saliendo = true;

        StartCoroutine(PensamientoMiku());
    }

    IEnumerator PensamientoMiku()
    {
        panelDialogo.SetActive(true);

        // Ahora "Miku" aparece en textoNombre y solo la frase en textoDialogo
        yield return StartCoroutine(EscribirYEsperar("Miku", "Qué curioso...", 3f));
        yield return StartCoroutine(EscribirYEsperar("Miku", "Ya es hora de clases...", 3f));

        DetenerAudioTexto();
        panelDialogo.SetActive(false);
    }

    IEnumerator EscribirYEsperar(string nombreHablante, string linea, float tiempoTotalLinea)
    {
        if (textoNombre != null)
        {
            textoNombre.text = nombreHablante;
        }

        textoDialogo.text = "";
        IniciarAudioTexto();

        float tiempoEscribiendo = 0f;

        foreach (char letter in linea.ToCharArray())
        {
            textoDialogo.text += letter;
            yield return new WaitForSeconds(typingSpeed);
            tiempoEscribiendo += typingSpeed;
        }

        DetenerAudioTexto();

        float tiempoRestante = Mathf.Max(0f, tiempoTotalLinea - tiempoEscribiendo);
        if (tiempoRestante > 0f)
        {
            yield return new WaitForSeconds(tiempoRestante);
        }
    }

    void IniciarAudioTexto()
    {
        if (audioSourceTexto != null && sonidoTecleo != null)
        {
            audioSourceTexto.clip = sonidoTecleo;
            audioSourceTexto.loop = true;
            if (!audioSourceTexto.isPlaying)
            {
                audioSourceTexto.Play();
            }
        }
    }

    void DetenerAudioTexto()
    {
        if (audioSourceTexto != null && audioSourceTexto.isPlaying)
        {
            audioSourceTexto.Stop();
        }
    }
}