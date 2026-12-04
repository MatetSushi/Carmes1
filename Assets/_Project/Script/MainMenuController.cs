using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Escena a Cargar")]
    public string nombreEscenaNivel1 = "Level1";

    [Header("Interfaz de Carga")]
    public GameObject panelCarga;
    public CanvasGroup canvasGroupCarga;
    public TextMeshProUGUI textoCargando;

    [Header("Audio del Menú")]
    public AudioSource audioSourceMusica;
    public AudioClip musicaFondoMenu;
    [Range(0f, 1f)]
    public float volumenMusica = 0.35f;
    [Tooltip("Duración máxima en segundos (120 = 2 minutos)")]
    public float duracionMaximaMusica = 120f;

    [Space(5)]
    public AudioSource audioSourceEfectos;
    public AudioClip sonidoBotonJugar;

    [Header("Control de Sonido en Menú")]
    public UnityEngine.UI.Image iconoBocina;
    public Color colorSonidoActivo = Color.white;
    public Color colorSonidoApagado = new Color(0.5f, 0.5f, 0.5f, 0.6f);

    [Header("Tiempos")]
    public float duracionFundido = 0.4f;
    public float tiempoMinimoCarga = 2f;

    private bool cargando = false;
    private bool sonidoActivo = true;
    private Coroutine corrutinaTemporizadorMusica;

    void Start()
    {
        if (panelCarga != null)
        {
            panelCarga.SetActive(false);
        }

        // Recupera el estado del botón SONIDO
        sonidoActivo = PlayerPrefs.GetInt("SonidoActivo", 1) == 1;
        AudioListener.volume = sonidoActivo ? 1f : 0f;
        if (iconoBocina != null)
            iconoBocina.color = sonidoActivo ? colorSonidoActivo : colorSonidoApagado;

        // Inicia la música de fondo y programa su detención a los 2 minutos
        if (audioSourceMusica != null && musicaFondoMenu != null)
        {
            audioSourceMusica.clip = musicaFondoMenu;
            audioSourceMusica.loop = true; // Sigue en bucle si el clip dura menos de 2 min
            audioSourceMusica.volume = volumenMusica;
            audioSourceMusica.Play();

            corrutinaTemporizadorMusica = StartCoroutine(TemporizadorMusica2Minutos());
        }
    }

    IEnumerator TemporizadorMusica2Minutos()
    {
        // Espera los 120 segundos (2 minutos) menos el tiempo del fade-out final
        float tiempoEspera = Mathf.Max(0f, duracionMaximaMusica - 1.5f);
        yield return new WaitForSeconds(tiempoEspera);

        // Desvanecimiento suave de 1.5 segundos antes de detenerse por completo
        if (audioSourceMusica != null && audioSourceMusica.isPlaying)
        {
            float volInicial = audioSourceMusica.volume;
            float t = 0f;
            while (t < 1.5f)
            {
                t += Time.deltaTime;
                audioSourceMusica.volume = Mathf.Lerp(volInicial, 0f, t / 1.5f);
                yield return null;
            }
            audioSourceMusica.Stop();
        }
    }

    public void ToggleSonido()
    {
        sonidoActivo = !sonidoActivo;
        AudioListener.volume = sonidoActivo ? 1f : 0f;
        PlayerPrefs.SetInt("SonidoActivo", sonidoActivo ? 1 : 0);
        PlayerPrefs.Save();

        if (iconoBocina != null)
            iconoBocina.color = sonidoActivo ? colorSonidoActivo : colorSonidoApagado;
    }

    public void PlayGame()
    {
        if (!cargando)
        {
            if (corrutinaTemporizadorMusica != null)
                StopCoroutine(corrutinaTemporizadorMusica);

            if (audioSourceEfectos != null && sonidoBotonJugar != null)
                audioSourceEfectos.PlayOneShot(sonidoBotonJugar);

            StartCoroutine(CargarNivelConTexto());
        }
    }

    IEnumerator CargarNivelConTexto()
    {
        cargando = true;

        if (panelCarga != null) panelCarga.SetActive(true);
        if (canvasGroupCarga != null) canvasGroupCarga.alpha = 0f;
        if (textoCargando != null) textoCargando.text = "Iniciando juego.";

        float volumenInicial = (audioSourceMusica != null) ? audioSourceMusica.volume : 0f;

        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.deltaTime;
            float factor = t / duracionFundido;

            if (canvasGroupCarga != null)
                canvasGroupCarga.alpha = Mathf.Lerp(0f, 1f, factor);

            if (audioSourceMusica != null && audioSourceMusica.isPlaying)
                audioSourceMusica.volume = Mathf.Lerp(volumenInicial, 0f, factor);

            yield return null;
        }

        if (canvasGroupCarga != null) canvasGroupCarga.alpha = 1f;
        if (audioSourceMusica != null) audioSourceMusica.Stop();

        AsyncOperation operacionCarga = SceneManager.LoadSceneAsync(nombreEscenaNivel1);
        operacionCarga.allowSceneActivation = false;

        float tiempoTranscurrido = 0f;

        while (!operacionCarga.isDone)
        {
            tiempoTranscurrido += Time.deltaTime;

            if (textoCargando != null)
            {
                int puntos = Mathf.FloorToInt(tiempoTranscurrido * 3f) % 3 + 1;
                textoCargando.text = "Iniciando juego" + new string('.', puntos);
            }

            if (operacionCarga.progress >= 0.9f && tiempoTranscurrido >= tiempoMinimoCarga)
            {
                operacionCarga.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}