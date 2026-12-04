using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PuertaFinalNivel2 : MonoBehaviour
{
    [Header("Referencias de Final")]
    public GameObject panelFinal;
    public TextMeshProUGUI textoPanelFinal;
    public TekePersecucion tekeTeke;

    [Header("Transición Pantalla Negra (Image)")]
    [Tooltip("Arrastra aquí tu objeto Image negro del Canvas")]
    public Image pantallaNegra;
    public float duracionDifuminado = 0.6f;
    public float pausaEnNegro = 0.2f;

    [Header("Sonido de Puerta")]
    public AudioSource audioSource;
    public AudioClip sonidoPuerta;

    [Header("Música de Fondo al Salir (2 minutos)")]
    [Tooltip("AudioSource dedicado para la música de fondo final")]
    public AudioSource audioSourceMusicaFinal;
    public AudioClip musicaFondoFinal;
    public float duracionMusicaFinal = 120f;
    [Tooltip("Opcional: arrastra aquí la música de tensión/persecución del nivel para apagarla al salir")]
    public AudioSource musicaNivelAnterior;

    [Header("Teletransporte")]
    [Tooltip("Arrastra el Empty Object Destiny_Final ubicado en la ciudad")]
    public Transform puntoDestino;

    [Header("Textos")]
    [TextArea(2, 4)]
    public string mensajeVictoria = "¡GANASTE!\nAl fin he salido";
    public string mensajeSinLlave = "Está cerrada con llave. Necesito encontrar la llave para salir.";

    private bool yaSalio = false;
    private Coroutine rutinaMusica;

    private void Awake()
    {
        if (panelFinal != null)
            panelFinal.SetActive(false);

        if (pantallaNegra != null)
        {
            pantallaNegra.raycastTarget = false;
            Color c = pantallaNegra.color;
            c.a = 0f;
            pantallaNegra.color = c;
            pantallaNegra.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaSalio) return;
        if (!other.CompareTag("Player")) return;

        if (LlavePickup.tieneLlave)
        {
            yaSalio = true;

            // Detiene al fantasma
            if (tekeTeke != null)
                tekeTeke.DetenerPersecucion();

            StartCoroutine(SecuenciaSalidaConTransicion(other.transform));
        }
        else
        {
            if (DialogoNivel2.Instancia != null)
            {
                DialogoNivel2.Instancia.MostrarDialogo(mensajeSinLlave, 3f);
            }
        }
    }

    private IEnumerator SecuenciaSalidaConTransicion(Transform jugador)
    {
        // 1. Reproduce el sonido de la puerta
        if (audioSource != null && sonidoPuerta != null)
        {
            audioSource.spatialBlend = 0f;
            audioSource.PlayOneShot(sonidoPuerta);
        }

        // 2. Difuminado a negro usando Image
        yield return StartCoroutine(Fundido(0f, 1f, duracionDifuminado));

        // Breve pausa en negro
        yield return new WaitForSeconds(pausaEnNegro);

        // 3. Teletransporta a Miku a Destiny_Final (la cámara viaja con ella y conserva movimiento y animaciones)
        if (puntoDestino != null)
        {
            jugador.position = new Vector3(
                puntoDestino.position.x,
                puntoDestino.position.y,
                jugador.position.z
            );
        }

        // 4. Quita el difuminado negro para mostrar la ciudad
        yield return StartCoroutine(Fundido(1f, 0f, duracionDifuminado));

        // 5. Activa PanelFinal y comienza la música de fondo de 2 minutos
        if (textoPanelFinal != null && !string.IsNullOrEmpty(mensajeVictoria))
        {
            textoPanelFinal.text = mensajeVictoria;
        }

        if (panelFinal != null)
        {
            panelFinal.SetActive(true);
        }

        if (musicaNivelAnterior != null && musicaNivelAnterior.isPlaying)
        {
            musicaNivelAnterior.Stop();
        }

        if (audioSourceMusicaFinal != null && musicaFondoFinal != null)
        {
            rutinaMusica = StartCoroutine(ReproducirMusicaPorTiempo(duracionMusicaFinal));
        }
    }

    private IEnumerator ReproducirMusicaPorTiempo(float segundos)
    {
        audioSourceMusicaFinal.spatialBlend = 0f;
        audioSourceMusicaFinal.clip = musicaFondoFinal;
        audioSourceMusicaFinal.loop = true;
        audioSourceMusicaFinal.Play();

        yield return new WaitForSeconds(segundos);

        if (audioSourceMusicaFinal.isPlaying)
        {
            audioSourceMusicaFinal.Stop();
        }
    }

    private IEnumerator Fundido(float alfaInicial, float alfaFinal, float duracion)
    {
        if (pantallaNegra == null) yield break;

        pantallaNegra.gameObject.SetActive(true);
        Color colorTemp = pantallaNegra.color;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            colorTemp.a = Mathf.Lerp(alfaInicial, alfaFinal, tiempo / duracion);
            pantallaNegra.color = colorTemp;
            yield return null;
        }

        colorTemp.a = alfaFinal;
        pantallaNegra.color = colorTemp;

        if (alfaFinal == 0f)
        {
            pantallaNegra.gameObject.SetActive(false);
        }
    }

    public void VolverAlMenu()
    {
        if (rutinaMusica != null) StopCoroutine(rutinaMusica);
        if (audioSourceMusicaFinal != null && audioSourceMusicaFinal.isPlaying)
            audioSourceMusicaFinal.Stop();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ReintentarNivel()
    {
        if (rutinaMusica != null) StopCoroutine(rutinaMusica);
        if (audioSourceMusicaFinal != null && audioSourceMusicaFinal.isPlaying)
            audioSourceMusicaFinal.Stop();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }
}