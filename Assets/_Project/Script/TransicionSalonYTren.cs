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
    public Transform puntoVagonTren; // Punto dentro del tren donde Miku sube antes de fallar (opcional)
    public float duracionViajeNormal = 1.5f;
    public float duracionFalloTren = 3.0f;
    public float intensidadSacudida = 0.12f;

    [Header("Audio de Diálogo y Fallo de Tren")]
    public AudioSource audioSourceTexto;
    public AudioClip sonidoTecleo;
    [Space(5)]
    public AudioSource audioSourceTren;
    public AudioClip sonidoTrenNormal;
    public AudioClip sonidoFalloChispas; // Chirrido de frenos / chispas / apagón

    [Header("Jugador")]
    public MonoBehaviour scriptMovimientoMiku;

    private bool pasoPorSalon = false;
    private bool yendoAlTren = false;

    void Start()
    {
        if (pantallaNegra != null)
        {
            pantallaNegra.gameObject.SetActive(true);
            pantallaNegra.raycastTarget = false;
            pantallaNegra.color = new Color(0f, 0f, 0f, 0f);
        }

        if (triggerPuntoTren != null) triggerPuntoTren.enabled = false;
    }

    public void ActivarZona(string nombreZona, GameObject jugador)
    {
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

        // 1. La pantalla se pone negra rápido (0.25 segundos)
        yield return StartCoroutine(Fundido(0f, 1f, 0.25f));

        // 2. Mientras está en negro, volteamos a Miku para que mire de frente
        Animator animMiku = jugador.GetComponent<Animator>();
        if (animMiku != null)
        {
            animMiku.SetFloat("movex", 0f);
            animMiku.SetFloat("movey", -1f);
            animMiku.SetFloat("speed", 0f);
        }

        // 3. Dice "Ya es hora de irse, es tarde..." con la pantalla en negro
        yield return StartCoroutine(MostrarDialogoConAudio("Miku", "Ya es hora de irse, es tarde...", 3f));

        // 4. La pantalla vuelve a aclararse rápido (0.25 segundos)
        yield return StartCoroutine(Fundido(1f, 0f, 0.25f));

        // 5. Ya en el salón aclarado, dice su frase sobre la leyenda
        yield return StartCoroutine(MostrarDialogoConAudio("Miku", "Es hora de regresar a casa, pero qué leyenda tan...", 3.5f));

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

        // Si tienes un punto dentro del vagón en esta escena, coloca ahí a Miku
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
            animMiku.SetFloat("movey", 1f); // De espalda mirando el vagón
            animMiku.SetFloat("speed", 0f);
        }

        // Arranca sonido normal del tren
        if (audioSourceTren != null && sonidoTrenNormal != null)
        {
            audioSourceTren.clip = sonidoTrenNormal;
            audioSourceTren.loop = true;
            audioSourceTren.Play();
        }

        // Si pusiste puntoVagonTren, aclara para que se vea el fallo; si no, lo hace sobre pantalla oscura
        if (puntoVagonTren != null)
        {
            yield return StartCoroutine(Fundido(1f, 0f, 0.5f));
            yield return new WaitForSeconds(duracionViajeNormal);
        }

        // 2. INICIA EL FALLO DEL TREN (parpadeos de luz + sacudida + sonido de fallo)
        if (audioSourceTren != null && sonidoFalloChispas != null)
        {
            audioSourceTren.Stop();
            audioSourceTren.PlayOneShot(sonidoFalloChispas);
        }

        // Empieza a cargar el Nivel 2 en segundo plano mientras ocurre el fallo
        AsyncOperation cargaNivel2 = SceneManager.LoadSceneAsync(nombreEscenaNivel2);
        cargaNivel2.allowSceneActivation = false;

        Transform camTransform = Camera.main != null ? Camera.main.transform : null;
        Vector3 posOriginalCamara = camTransform != null ? camTransform.position : Vector3.zero;

        float tiempoFallo = 0f;
        float siguienteParpadeo = 0f;

        while (tiempoFallo < duracionFalloTren)
        {
            tiempoFallo += Time.deltaTime;

            // Sacudida brusca de cámara (aumenta conforme avanza el fallo)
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

            // Parpadeo eléctrico (cambia la opacidad negra de golpe como luces fallando)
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
        pantallaNegra.color = new Color(0f, 0f, 0f, 1f);

        // Frase rápida de Miku en la oscuridad antes de cambiar de escena
        yield return StartCoroutine(MostrarDialogoConAudio("Miku", "¿Q-qué está pasando...?", 1.8f));

        // Espera a que termine la carga del Nivel 2 y activa la escena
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

    IEnumerator Fundido(float inicio, float fin, float duracion)
    {
        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(inicio, fin, tiempo / duracion);
            pantallaNegra.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        pantallaNegra.color = new Color(0f, 0f, 0f, fin);
    }
}