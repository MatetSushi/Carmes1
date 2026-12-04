using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TransicionSalonYTren : MonoBehaviour
{
    [Header("Interfaz de Pantalla Negra y Texto")]
    public Image pantallaNegra;
    public GameObject panelDialogo;
    public TextMeshProUGUI textoNombre; // Arrastra aquí Name_Text
    public TextMeshProUGUI textoDialogo;
    public float typingSpeed = 0.04f;

    [Header("Zonas (Triggers)")]
    public Collider2D triggerSalon;
    public Collider2D triggerPuntoTren;

    [Header("Transición al Nivel 2 (Tren Fallando)")]
    public string nombreEscenaNivel2 = "Level2";
    public Transform puntoVagonTren;
    public float duracionViajeNormal = 2.0f;
    public float duracionFalloTren = 3.0f;
    public float intensidadSacudida = 0.12f;

    [Header("Audio de Diálogo, Campana y Fallo de Tren")]
    public AudioSource audioSourceTexto;
    public AudioClip sonidoTecleo;
    [Space(5)]
    public AudioSource audioSourceTren;
    public AudioClip sonidoCampana;
    public AudioClip sonidoTrenNormal;
    public AudioClip sonidoFalloChispas;

    [Header("Jugador")]
    public MonoBehaviour scriptMovimientoMiku;

    private bool pasoPorSalon = false;
    private bool yendoAlTren = false;

    void Start()
    {
        if (pantallaNegra != null)
        {
            pantallaNegra.raycastTarget = false;
            Color c = pantallaNegra.color;
            c.a = 0f;
            pantallaNegra.color = c;
            pantallaNegra.gameObject.SetActive(false);
        }

        if (triggerPuntoTren != null) triggerPuntoTren.enabled = false;
    }

    public void ActivarZona(string nombreZona, GameObject jugador)
    {
        Debug.Log("Zona activada: " + nombreZona);

        if (nombreZona == "Salon" && !pasoPorSalon)
        {
            pasoPorSalon = true;
            StartCoroutine(SecuenciaSalon(jugador));
        }
        else if (nombreZona == "Tren" && pasoPorSalon && !yendoAlTren)
        {
            yendoAlTren = true;
            StartCoroutine(SecuenciaFinalTren(jugador));
        }
    }

    IEnumerator SecuenciaSalon(GameObject jugador)
    {
        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = false;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 1. Pantalla negra de transición (igual que en Teletransportador)
        yield return StartCoroutine(Fundido(0f, 1f, 0.6f));

        // Suena la campana mientras está en negro y volteamos a Miku de frente
        if (audioSourceTren != null && sonidoCampana != null)
        {
            audioSourceTren.spatialBlend = 0f;
            audioSourceTren.PlayOneShot(sonidoCampana);
        }

        Animator animMiku = jugador.GetComponent<Animator>();
        if (animMiku != null)
        {
            animMiku.SetFloat("movex", 0f);
            animMiku.SetFloat("movey", -1f);
            animMiku.SetFloat("speed", 0f);
        }

        // Pausa en negro
        yield return new WaitForSeconds(2.0f);

        // 2. Se aclara la pantalla
        yield return StartCoroutine(Fundido(1f, 0f, 0.6f));

        // 3. Después de la transición, Miku dice su línea
        yield return StartCoroutine(MostrarDialogoConAudio("Miku", "Ya acabo la clase es hora de irse", 3.2f));

        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = true;
        if (triggerPuntoTren != null) triggerPuntoTren.enabled = true;
    }

    IEnumerator SecuenciaFinalTren(GameObject jugador)
    {
        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = false;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 1. Fundido a negro para subir al tren
        yield return StartCoroutine(Fundido(0f, 1f, 0.6f));
        yield return new WaitForSeconds(0.3f);

        if (puntoVagonTren != null)
        {
            jugador.transform.position = puntoVagonTren.position;
            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(
                    puntoVagonTren.position.x,
                    puntoVagonTren.position.y,
                    Camera.main.transform.position.z
                );
            }
        }

        Animator animMiku = jugador.GetComponent<Animator>();
        if (animMiku != null)
        {
            animMiku.SetFloat("movex", 0f);
            animMiku.SetFloat("movey", 1f);
            animMiku.SetFloat("speed", 0f);
        }

        if (audioSourceTren != null && sonidoTrenNormal != null)
        {
            audioSourceTren.spatialBlend = 0f;
            audioSourceTren.clip = sonidoTrenNormal;
            audioSourceTren.loop = true;
            audioSourceTren.Play();
        }

        if (puntoVagonTren != null)
        {
            yield return StartCoroutine(Fundido(1f, 0f, 0.5f));
        }

        yield return new WaitForSeconds(duracionViajeNormal);

        // 2. INICIA EL FALLO DEL TREN
        if (audioSourceTren != null && sonidoFalloChispas != null)
        {
            audioSourceTren.PlayOneShot(sonidoFalloChispas);
        }

        AsyncOperation cargaNivel2 = SceneManager.LoadSceneAsync(nombreEscenaNivel2);
        cargaNivel2.allowSceneActivation = false;

        Transform camTransform = Camera.main != null ? Camera.main.transform : null;
        Vector3 posOriginalCamara = camTransform != null ? camTransform.position : Vector3.zero;

        float tiempoFallo = 0f;
        float siguienteParpadeo = 0f;

        if (pantallaNegra != null) pantallaNegra.gameObject.SetActive(true);

        while (tiempoFallo < duracionFalloTren)
        {
            tiempoFallo += Time.deltaTime;

            if (camTransform != null)
            {
                float fuerzaActual = Mathf.Lerp(intensidadSacudida * 0.5f, intensidadSacudida * 1.8f, tiempoFallo / duracionFalloTren);
                Vector2 offset = Random.insideUnitCircle * fuerzaActual;
                camTransform.position = new Vector3(
                    posOriginalCamara.x + offset.x,
                    posOriginalCamara.y + offset.y,
                    posOriginalCamara.z
                );
            }

            if (tiempoFallo >= siguienteParpadeo && pantallaNegra != null)
            {
                float alfaParpadeo = Random.value > 0.45f ? Random.Range(0.75f, 1f) : Random.Range(0.15f, 0.4f);
                pantallaNegra.color = new Color(0f, 0f, 0f, alfaParpadeo);
                siguienteParpadeo = tiempoFallo + Random.Range(0.06f, 0.18f);
            }

            yield return null;
        }

        // 3. APAGÓN TOTAL Y ENTRADA AL NIVEL 2
        if (camTransform != null) camTransform.position = posOriginalCamara;
        if (pantallaNegra != null)
        {
            pantallaNegra.gameObject.SetActive(true);
            pantallaNegra.color = new Color(0f, 0f, 0f, 1f);
        }

        if (audioSourceTren != null && audioSourceTren.isPlaying)
        {
            audioSourceTren.Stop();
        }

        yield return StartCoroutine(MostrarDialogoConAudio("Miku", "¿Q-qué está pasando...?", 1.8f));

        while (cargaNivel2.progress < 0.9f)
        {
            yield return null;
        }
        cargaNivel2.allowSceneActivation = true;
    }

    IEnumerator MostrarDialogoConAudio(string nombre, string linea, float duracionTotal)
    {
        if (panelDialogo != null) panelDialogo.SetActive(true);
        if (textoNombre != null) textoNombre.text = nombre;

        textoDialogo.text = "";
        if (audioSourceTexto != null && sonidoTecleo != null)
        {
            audioSourceTexto.spatialBlend = 0f;
            audioSourceTexto.clip = sonidoTecleo;
            audioSourceTexto.loop = true;
            audioSourceTexto.Play();
        }

        float tiempoEscribiendo = 0f;
        foreach (char letra in linea.ToCharArray())
        {
            textoDialogo.text += letra;
            yield return new WaitForSeconds(typingSpeed);
            tiempoEscribiendo += typingSpeed;
        }

        if (audioSourceTexto != null && audioSourceTexto.isPlaying)
        {
            audioSourceTexto.Stop();
        }

        float restante = Mathf.Max(0f, duracionTotal - tiempoEscribiendo);
        if (restante > 0f)
        {
            yield return new WaitForSeconds(restante);
        }

        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    IEnumerator Fundido(float alfaInicial, float alfaFinal, float duracion)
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
}