using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Teletransportador : MonoBehaviour
{
    [Header("Puntos de Destino")]
    public Transform puntoTren;
    public Transform puntoEscuela;
    public bool moverCamara = true;

    [Header("Tiempos y Fundido")]
    public Image pantallaNegra;
    public float esperaPuerta = 3f;
    public float esperaEnTren = 3f;
    public float duracionFundido = 0.5f;

    [Header("Diálogo al Llegar")]
    public GameObject cajaDialogo;
    public TMP_Text textoNombre;       // <-- Nueva línea: arrastra aquí 'TextoNombre'
    public TMP_Text textoDialogo;
    public string nombrePersonaje = "Miku";
    public string mensajeLlegada = "Uff, he llegado";

    private bool enTransicion = false;
    private bool esperandoCerrarDialogo = false;
    private PlayerMovement scriptMovimientoActual;
    private Animator animJugador;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !enTransicion)
        {
            StartCoroutine(SecuenciaViajeCompleto(other.gameObject));
        }
    }

    private void Update()
    {
        if (esperandoCerrarDialogo && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
        {
            cajaDialogo.SetActive(false);
            esperandoCerrarDialogo = false;

            if (scriptMovimientoActual != null)
            {
                scriptMovimientoActual.enabled = true;
            }
            enTransicion = false;
        }
    }

    IEnumerator SecuenciaViajeCompleto(GameObject jugador)
    {
        enTransicion = true;

        // 1. Apagamos tu PlayerMovement para que no lea teclas ni sobrescriba movex/movey
        scriptMovimientoActual = jugador.GetComponent<PlayerMovement>();
        if (scriptMovimientoActual != null) scriptMovimientoActual.enabled = false;

        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        animJugador = jugador.GetComponent<Animator>();

        // 2. QUIETA EN LA PUERTA mirando hacia arriba (0, 1)
        FijarIdleEnDireccion(0f, 1f);
        yield return new WaitForSeconds(esperaPuerta);

        // 3. PRIMER FUNDIDO -> TREN (Quieta de espalda: 0, 1)
        yield return StartCoroutine(Fundido(0f, 1f));
        MoverJugadorYCamara(jugador, puntoTren);
        FijarIdleEnDireccion(0f, 1f);
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fundido(1f, 0f));

        // 4. ESPERAR 3 SEGUNDOS QUIETA EN EL TREN
        yield return new WaitForSeconds(esperaEnTren);

        // 5. SEGUNDO FUNDIDO -> ESCUELA (Quieta mirando a la derecha: 1, 0)
        yield return StartCoroutine(Fundido(0f, 1f));
        MoverJugadorYCamara(jugador, puntoEscuela);
        FijarIdleEnDireccion(1f, 0f);
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fundido(1f, 0f));

        // 6. MOSTRAR DIÁLOGO "YA LLEGUÉ"
        if (cajaDialogo != null && textoDialogo != null)
        {
            if (textoNombre != null) textoNombre.text = nombrePersonaje;
            textoDialogo.text = mensajeLlegada;
            cajaDialogo.SetActive(true);
            esperandoCerrarDialogo = true;
        }
        else
        {
            if (scriptMovimientoActual != null) scriptMovimientoActual.enabled = true;
            enTransicion = false;
        }
    }

    void FijarIdleEnDireccion(float dirX, float dirY)
    {
        if (animJugador == null) return;

        // Dejamos animJugador.speed en 1 para que sí ejecute la transición hacia tu estado Idle
        animJugador.speed = 1f;
        
        // Usamos exactamente la misma lógica de tu PlayerMovement cuando está quieta:
        animJugador.SetFloat("movex", dirX);
        animJugador.SetFloat("movey", dirY);
        animJugador.SetFloat("speed", 0f); // Activa la transición de vuelta a Idle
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