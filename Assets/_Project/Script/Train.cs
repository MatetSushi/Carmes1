using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Teletransportador : MonoBehaviour
{
    [Header("Control de Diálogo (IntroDialogueController)")]
    public IntroDialogueController controlDialogoIntro;
    public string mensajeSinMochila = "No puedo irme sin mi mochila.";
    public string mensajeLlegada = "Uff, he llegado";

    [Header("Puntos de Destino")]
    public Transform puntoTren;
    public Transform puntoEscuela;
    public bool moverCamara = true;

    [Header("Tiempos y Fundido")]
    public Image pantallaNegra;
    public float esperaPuerta = 3f;
    public float esperaEnTren = 3f;
    public float duracionFundido = 0.5f;

    [Header("Sonidos de Transición")]
    public AudioSource audioSourceViaje;
    public AudioClip sonidoPuerta;
    public AudioClip sonidoTren;

    private bool enTransicion = false;
    private bool avisoSinMochilaMostrado = false;
    private PlayerMovement scriptMovimientoActual;
    private Animator animJugador;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || enTransicion) return;

        // Si no tiene la mochila, bloquea el paso y muestra aviso con efecto de escritura + audio
        if (!BackpackPickup.tieneMochila)
        {
            if (!avisoSinMochilaMostrado && controlDialogoIntro != null)
            {
                avisoSinMochilaMostrado = true;

                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;

                animJugador = other.GetComponent<Animator>();
                FijarIdleEnDireccion(0f, 1f);

                controlDialogoIntro.MostrarMensajeUnico(mensajeSinMochila);
            }
            return;
        }

        StartCoroutine(SecuenciaViajeCompleto(other.gameObject));
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            avisoSinMochilaMostrado = false;
        }
    }

    private void Update()
    {
        // Permite cerrar también con Espacio o Enter además del botón Next_button
        if (controlDialogoIntro != null && controlDialogoIntro.Start_panel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                controlDialogoIntro.NextLine();
            }
        }
    }

    IEnumerator SecuenciaViajeCompleto(GameObject jugador)
    {
        enTransicion = true;

        scriptMovimientoActual = jugador.GetComponent<PlayerMovement>();
        if (scriptMovimientoActual != null) scriptMovimientoActual.enabled = false;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        animJugador = jugador.GetComponent<Animator>();

        // 1. QUIETA EN LA PUERTA mirando hacia arriba (0, 1) + sonido de puerta
        FijarIdleEnDireccion(0f, 1f);
        if (audioSourceViaje != null && sonidoPuerta != null)
        {
            audioSourceViaje.PlayOneShot(sonidoPuerta);
        }
        yield return new WaitForSeconds(esperaPuerta);

        // 2. PRIMER FUNDIDO -> TREN (Quieta de espalda: 0, 1)
        yield return StartCoroutine(Fundido(0f, 1f));
        MoverJugadorYCamara(jugador, puntoTren);
        FijarIdleEnDireccion(0f, 1f);
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fundido(1f, 0f));

        // 3. ESPERAR 3 SEGUNDOS QUIETA EN EL TREN + sonido de tren
        if (audioSourceViaje != null && sonidoTren != null)
        {
            audioSourceViaje.clip = sonidoTren;
            audioSourceViaje.loop = true;
            audioSourceViaje.Play();
        }
        yield return new WaitForSeconds(esperaEnTren);

        // 4. SEGUNDO FUNDIDO -> ESCUELA (Quieta mirando a la derecha: 1, 0)
        yield return StartCoroutine(Fundido(0f, 1f));

        // Detiene el sonido del tren mientras la pantalla está en negro
        if (audioSourceViaje != null && audioSourceViaje.isPlaying)
        {
            audioSourceViaje.Stop();
            audioSourceViaje.loop = false;
        }

        MoverJugadorYCamara(jugador, puntoEscuela);
        FijarIdleEnDireccion(1f, 0f);
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fundido(1f, 0f));

        // 5. MOSTRAR DIÁLOGO "UFF, HE LLEGADO" CON MISMO PANEL, LETRA POR LETRA Y AUDIO DE TEXTO
        if (controlDialogoIntro != null)
        {
            controlDialogoIntro.MostrarMensajeUnico(mensajeLlegada);
        }
        else if (scriptMovimientoActual != null)
        {
            scriptMovimientoActual.enabled = true;
        }

        enTransicion = false;
    }

    void FijarIdleEnDireccion(float dirX, float dirY)
    {
        if (animJugador == null) return;

        animJugador.speed = 1f;
        animJugador.SetFloat("movex", dirX);
        animJugador.SetFloat("movey", dirY);
        animJugador.SetFloat("speed", 0f);
    }

    void MoverJugadorYCamara(GameObject jugador, Transform destino)
    {
        if (destino == null) return;
        jugador.transform.position = destino.position;

        if (moverCamara && Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(
                destino.position.x,
                destino.position.y,
                Camera.main.transform.position.z
            );
        }
    }

    IEnumerator Fundido(float alfaInicial, float alfaFinal)
    {
        if (pantallaNegra == null) yield break;

        pantallaNegra.gameObject.SetActive(true);
        Color colorTemp = pantallaNegra.color;
        float tiempo = 0f;

        while (tiempo < duracionFundido)
        {
            tiempo += Time.deltaTime;
            colorTemp.a = Mathf.Lerp(alfaInicial, alfaFinal, tiempo / duracionFundido);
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