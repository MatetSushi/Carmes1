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

    [Header("Tiempos")]
    public float duracionFundido = 0.4f;
    public float tiempoMinimoCarga = 2f;

    private bool cargando = false;

    void Start()
    {
        if (panelCarga != null)
        {
            panelCarga.SetActive(false);
        }
    }

    public void PlayGame()
    {
        if (!cargando)
        {
            StartCoroutine(CargarNivelConTexto());
        }
    }

    IEnumerator CargarNivelConTexto()
    {
        cargando = true;

        if (panelCarga != null) panelCarga.SetActive(true);
        if (canvasGroupCarga != null) canvasGroupCarga.alpha = 0f;
        if (textoCargando != null) textoCargando.text = "Iniciando juego.";

        // Fundido rápido a negro
        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.deltaTime;
            if (canvasGroupCarga != null)
            {
                canvasGroupCarga.alpha = Mathf.Lerp(0f, 1f, t / duracionFundido);
            }
            yield return null;
        }
        if (canvasGroupCarga != null) canvasGroupCarga.alpha = 1f;

        // Carga la escena en segundo plano
        AsyncOperation operacionCarga = SceneManager.LoadSceneAsync(nombreEscenaNivel1);
        operacionCarga.allowSceneActivation = false;

        float tiempoTranscurrido = 0f;

        while (!operacionCarga.isDone)
        {
            tiempoTranscurrido += Time.deltaTime;

            // Anima los puntos: "Iniciando juego." -> "Iniciando juego.." -> "Iniciando juego..."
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