using UnityEngine;
using System.Collections;
using TMPro;

public class Event : MonoBehaviour
{
    [Header("Las Dos Chicas")]
    public GameObject chica1;
    public GameObject chica2;
    public float velocidadSalida = 2.5f;
    public float distanciaSalida = 30f; // Subido para que caminen más lejos antes de desaparecer

    [Header("Interfaz de Diálogo (Canvas)")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoDialogo;
    [TextArea(2, 4)]
    public string[] lineasTekeTeke;
    public float segundosPorLinea = 5f;

    [Header("Audio Campana del Tren")]
    public AudioSource audioSource;
    public AudioClip sonidoCampana;
    public int indiceLineaCampana = 6;

    private Animator anim1;
    private Animator anim2;
    private bool eventoIniciado = false;
    private bool saliendo = false;
    private float posicionInicialX;

    void Start()
    {
        anim1 = chica1.GetComponent<Animator>();
        anim2 = chica2.GetComponent<Animator>();

        // 1. Apagamos el Animator al inicio para que NO se muevan antes de tiempo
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

            // Desaparecen hasta que hayan avanzado toda la distanciaSalida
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

            textoDialogo.text = lineasTekeTeke[i];
            yield return new WaitForSeconds(segundosPorLinea);
        }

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

        // Primera frase al irse las chicas
        textoDialogo.text = "Miku: Qué curioso...";
        yield return new WaitForSeconds(3f);

        // Segunda frase justo después
        textoDialogo.text = "Miku: Ya es hora de clases...";
        yield return new WaitForSeconds(3f);

        panelDialogo.SetActive(false);
    }
}