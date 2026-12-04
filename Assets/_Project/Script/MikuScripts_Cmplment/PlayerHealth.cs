using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Sistema de Vida")]
    [SerializeField] private float vidaMaxima = 100f;
    [SerializeField] private Slider barraVida;

    [Header("Contador de Corazones")]
    [SerializeField] private MikuHealthUI contadorVida;

    [Header("Proteccion")]
    [SerializeField] private float tiempoInvulnerabilidad = 1f;

    [Header("Sonido de Danio")]
    [SerializeField] private AudioSource audioDanio;

    [Header("Pantalla de Derrota")]
    [SerializeField] private GameObject panelDerrota;

    [Header("Estado Actual")]
    [SerializeField] private float vidaActual;

    private float siguienteGolpePermitido;
    private bool derrotada;

    private PlayerMovement movimiento;
    private Rigidbody2D rb;
    private Animator animator;

    public bool EstaDerrotada => derrotada;

    private void Awake()
    {
        movimiento = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();

        // Buscar automaticamente el contador.
        if (contadorVida == null)
        {
            contadorVida =
                GetComponentInChildren<MikuHealthUI>(true);
        }

        vidaActual = vidaMaxima;

        ActualizarBarraVida();
    }

    // RECIBIR DANIO

    public void RecibirDanio(float cantidad)
    {
        if (derrotada || cantidad <= 0f)
            return;

        // Evitar recibir danio durante
        // el periodo de invulnerabilidad.
        if (Time.time < siguienteGolpePermitido)
            return;

        vidaActual = Mathf.Max(
            0f,
            vidaActual - cantidad
        );

        siguienteGolpePermitido =
            Time.time + tiempoInvulnerabilidad;

        ActualizarBarraVida();

        ReproducirSonidoDanio();

        Debug.Log("Vida de Miku: " + vidaActual);

        if (vidaActual <= 0f)
        {
            Morir();
        }
    }

    // SONIDO DE DANIO

    private void ReproducirSonidoDanio()
    {
        if (audioDanio != null &&
            audioDanio.clip != null)
        {
            audioDanio.PlayOneShot(
                audioDanio.clip
            );
        }
    }

    // ACTUALIZAR LA INTERFAZ

    private void ActualizarBarraVida()
    {
        // Barra de vida tradicional.
        if (barraVida != null)
        {
            barraVida.minValue = 0f;
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaActual;
        }

        // Actualizar los corazones.
        if (contadorVida != null)
        {
            contadorVida.ActualizarCorazones(
                vidaActual,
                vidaMaxima
            );
        }
    }

    // DERROTA DE MIKU

    private void Morir()
    {
        derrotada = true;

        if (movimiento != null)
            movimiento.enabled = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetFloat("speed", 0f);

        if (panelDerrota != null)
            panelDerrota.SetActive(true);

        Debug.Log("Miku ha sido derrotada");
    }
}