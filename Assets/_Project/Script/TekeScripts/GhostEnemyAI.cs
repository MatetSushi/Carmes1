
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostEnemyAI : MonoBehaviour
{
    private enum Estado
    {
        Esperando,
        Persiguiendo,
        Retirandose,
        Descansando,
        Regresando
    }

    [Header("Referencias")]
    [SerializeField] private Transform miku;
    [SerializeField] private Animator animator;

    [Header("Deteccion")]
    [SerializeField] private float rangoDeteccion = 6f;
    [SerializeField] private float rangoPerdida = 10f;

    [Header("Velocidades")]
    [SerializeField] private float velocidadPersecucion = 4f;
    [SerializeField] private float velocidadRetirada = 2f;
    [SerializeField] private float velocidadRegreso = 1.5f;

    [Header("Ataque")]
    [SerializeField] private float rangoAtaque = 0.9f;
    [SerializeField] private float danio = 20f;

    [Header("Retirada y descanso")]
    [SerializeField] private float distanciaRetirada = 2f;
    [SerializeField] private float duracionRetirada = 1.2f;
    [SerializeField] private float tiempoDescanso = 3f;

    private Rigidbody2D rb;
    private PlayerHealth saludMiku;

    private Vector2 posicionInicial;
    private Vector2 destinoRetirada;

    private float temporizador;

    private Estado estadoActual = Estado.Esperando;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        posicionInicial = rb.position;

        // Buscar a Miku si no fue asignada.
        if (miku == null)
        {
            GameObject jugador =
                GameObject.FindGameObjectWithTag("Player");

            if (jugador != null)
                miku = jugador.transform;
        }

        if (miku != null)
        {
            saludMiku = miku.GetComponentInParent<PlayerHealth>();

            if (saludMiku == null)
                saludMiku = miku.GetComponentInChildren<PlayerHealth>();

            if (saludMiku == null)
                Debug.LogWarning("Miku no tiene PlayerHealth.");
        }
        else
        {
            Debug.LogWarning("Teke no encontro a Miku.");
        }

        DetenerAnimacion();
    }

    private void FixedUpdate()
    {
        if (miku == null)
            return;

        if (saludMiku != null && saludMiku.EstaDerrotada)
        {
            DetenerAnimacion();
            return;
        }

        float distanciaMiku =
            Vector2.Distance(rb.position, miku.position);

        switch (estadoActual)
        {
            case Estado.Esperando:

                DetenerAnimacion();

                if (distanciaMiku <= rangoDeteccion)
                    estadoActual = Estado.Persiguiendo;

                break;

            case Estado.Persiguiendo:

                if (distanciaMiku > rangoPerdida)
                {
                    estadoActual = Estado.Regresando;
                    DetenerAnimacion();
                }
                else if (distanciaMiku <= rangoAtaque)
                {
                    Atacar();
                }
                else
                {
                    MoverHacia(
                        miku.position,
                        velocidadPersecucion
                    );
                }

                break;

            case Estado.Retirandose:

                temporizador -= Time.fixedDeltaTime;

                MoverHacia(
                    destinoRetirada,
                    velocidadRetirada
                );

                if (temporizador <= 0f ||
                    Vector2.Distance(
                        rb.position, destinoRetirada
                    ) <= 0.1f)
                {
                    estadoActual = Estado.Descansando;
                    temporizador = tiempoDescanso;
                    DetenerAnimacion();
                }

                break;

            case Estado.Descansando:

                DetenerAnimacion();

                temporizador -= Time.fixedDeltaTime;

                if (temporizador <= 0f)
                {
                    if (distanciaMiku <= rangoDeteccion)
                        estadoActual = Estado.Persiguiendo;
                    else
                        estadoActual = Estado.Regresando;
                }

                break;

            case Estado.Regresando:

                if (distanciaMiku <= rangoDeteccion)
                {
                    estadoActual = Estado.Persiguiendo;
                }
                else if (Vector2.Distance(
                    rb.position, posicionInicial
                ) <= 0.1f)
                {
                    estadoActual = Estado.Esperando;
                    DetenerAnimacion();
                }
                else
                {
                    MoverHacia(
                        posicionInicial,
                        velocidadRegreso
                    );
                }

                break;
        }
    }

    private void Atacar()
    {
        DetenerAnimacion();

        if (saludMiku != null)
        {
            saludMiku.RecibirDanio(danio);
        }

        Vector2 direccionRetirada =
            (rb.position - (Vector2)miku.position).normalized;

        if (direccionRetirada.sqrMagnitude < 0.001f)
            direccionRetirada = Vector2.up;

        destinoRetirada =
            rb.position +
            direccionRetirada * distanciaRetirada;

        temporizador = duracionRetirada;
        estadoActual = Estado.Retirandose;
    }

    private void MoverHacia(Vector2 destino, float velocidad)
    {
        Vector2 nuevaPosicion = Vector2.MoveTowards(
            rb.position,
            destino,
            velocidad * Time.fixedDeltaTime
        );

        Vector2 direccion = nuevaPosicion - rb.position;

        rb.MovePosition(nuevaPosicion);

        ActualizarAnimacion(direccion);
    }

    private void ActualizarAnimacion(Vector2 direccion)
    {
        if (animator == null)
            return;

        if (direccion.sqrMagnitude < 0.000001f)
        {
            DetenerAnimacion();
            return;
        }

        animator.speed = 1f;

        if (Mathf.Abs(direccion.x) > Mathf.Abs(direccion.y))
        {
            animator.SetInteger(
                "Direccion",
                direccion.x > 0f ? 3 : 2
            );
        }
        else
        {
            animator.SetInteger(
                "Direccion",
                direccion.y > 0f ? 1 : 0
            );
        }
    }

    private void DetenerAnimacion()
    {
        if (animator != null)
            animator.speed = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, rangoDeteccion
        );

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, rangoAtaque
        );

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position, rangoPerdida
        );
    }
}
