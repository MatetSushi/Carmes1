using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Sistema de Vida")]
    [SerializeField] private float vidaMaxima = 100f;
    [SerializeField] private Slider barraVida;

    [Header("Proteccion")]
    [SerializeField] private float tiempoInvulnerabilidad = 1f;

    [Header("Sonido de Danio")]
    [SerializeField] private AudioSource audioDanio;

    private float vidaActual;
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

        vidaActual = vidaMaxima;

        ActualizarBarraVida();
    }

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

        // Reproducir el sonido unicamente
        // cuando Miku pierde vida.

        ReproducirSonidoDanio();

        Debug.Log("Vida de Miku: " + vidaActual);

        if (vidaActual <= 0f)
        {
            Morir();
        }
    }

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

    private void ActualizarBarraVida()
    {
        if (barraVida != null)
        {
            barraVida.minValue = 0f;
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaActual;
        }
    }

    private void Morir()
    {
        derrotada = true;

        if (movimiento != null)
            movimiento.enabled = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetFloat("speed", 0f);

        Debug.Log("Miku ha sido derrotada");
    }
}