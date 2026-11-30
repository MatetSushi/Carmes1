
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostEnemyAI : MonoBehaviour
{
    private enum Estado
    {
        Patrullando,
        Persiguiendo,
        Retirandose,
        Descansando
    }

    [Header("Referencias")]
    [SerializeField] private Transform miku;
    [SerializeField] private Animator animator;

    [Header("Sistema de Patrullaje")]
    [SerializeField] private Transform puntosPatrullaje;
    [SerializeField] private float velocidadPatrulla = 1.5f;

    [Header("Deteccion")]
    [SerializeField] private float rangoDeteccion = 6f;
    [SerializeField] private float rangoPerdida = 10f;

    [Header("Velocidades")]
    [SerializeField] private float velocidadPersecucion = 4f;
    [SerializeField] private float velocidadRetirada = 2f;

    [Header("Ataque")]
    [SerializeField] private float rangoAtaque = 0.9f;
    [SerializeField] private float danio = 20f;

    [Header("Retirada y Descanso")]
    [SerializeField] private float distanciaRetirada = 2f;
    [SerializeField] private float duracionRetirada = 1.2f;
    [SerializeField] private float tiempoDescanso = 3f;

    [Header("Estado Actual")]
    [SerializeField] private Estado estadoActual;

    private Rigidbody2D rb;
    private PlayerHealth saludMiku;

    private Vector2 posicionInicial;
    private Vector2 destinoRetirada;

    private int puntoActual;
    private float temporizador;
    private float siguienteBusqueda;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        posicionInicial = rb.position;

        estadoActual = Estado.Patrullando;

        // Encontrar automáticamente los puntos.
        if (puntosPatrullaje == null && transform.parent != null)
        {
            puntosPatrullaje =
                transform.parent.Find("PuntosPatrullaje");
        }

        BuscarMiku();
    }

    private void BuscarMiku()
    {
        siguienteBusqueda = Time.time + 0.5f;

        if (miku == null)
        {
            GameObject jugador =
                GameObject.FindGameObjectWithTag("Player");

            if (jugador != null)
                miku = jugador.transform;
        }

        if (miku != null)
        {
            saludMiku =
                miku.GetComponentInParent<PlayerHealth>();

            if (saludMiku == null)
                saludMiku =
                    miku.GetComponentInChildren<PlayerHealth>();

            if (saludMiku == null)
                Debug.LogWarning("Miku no tiene PlayerHealth.");
        }
    }

    private void FixedUpdate()
    {
        // Buscar a Miku si todavía no está disponible.
        if (miku == null && Time.time >= siguienteBusqueda)
            BuscarMiku();

        // Patrullar aunque no exista un jugador.
        if (miku == null)
        {
            estadoActual = Estado.Patrullando;
            Patrullar();
            return;
        }

        // Detenerse si Miku ha sido derrotada.
        if (saludMiku != null && saludMiku.EstaDerrotada)
        {
            DetenerAnimacion();
            return;
        }

        float distancia =
            Vector2.Distance(rb.position, miku.position);

        switch (estadoActual)
        {
            case Estado.Patrullando:

                if (distancia <= rangoDeteccion)
                    estadoActual = Estado.Persiguiendo;
                else
                    Patrullar();

                break;

            case Estado.Persiguiendo:

                if (distancia > rangoPerdida)
                {
                    estadoActual = Estado.Patrullando;
                }
                else if (distancia <= rangoAtaque)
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
                    if (distancia <= rangoDeteccion)
                        estadoActual = Estado.Persiguiendo;
                    else
                        estadoActual = Estado.Patrullando;
                }

                break;
        }
    }

    private void Patrullar()
    {
        // Si no existen puntos, regresar al inicio.
        if (puntosPatrullaje == null ||
            puntosPatrullaje.childCount == 0)
        {
            MoverHacia(posicionInicial, velocidadPatrulla);
            return;
        }

        int cantidadPuntos = puntosPatrullaje.childCount;

        puntoActual %= cantidadPuntos;

        Transform destino =
            puntosPatrullaje.GetChild(puntoActual);

        MoverHacia(destino.position, velocidadPatrulla);

        // Pasar al siguiente punto cuando llegue.
        if (Vector2.Distance(
            rb.position, destino.position
        ) <= 0.1f)
        {
            puntoActual++;

            // Volver al primer punto.
            if (puntoActual >= cantidadPuntos)
                puntoActual = 0;
        }
    }

    private void Atacar()
    {
        DetenerAnimacion();

        if (saludMiku != null)
            saludMiku.RecibirDanio(danio);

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
        // Rango de detección.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, rangoDeteccion
        );

        // Rango de ataque.
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, rangoAtaque
        );

        // Rango de pérdida.
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position, rangoPerdida
        );

        Transform ruta = puntosPatrullaje;

        if (ruta == null && transform.parent != null)
            ruta = transform.parent.Find("PuntosPatrullaje");

        if (ruta == null || ruta.childCount == 0)
            return;

        // Dibujar la ruta de patrullaje.
        Gizmos.color = Color.green;

        for (int i = 0; i < ruta.childCount; i++)
        {
            Transform punto = ruta.GetChild(i);

            Transform siguiente = ruta.GetChild(
                (i + 1) % ruta.childCount
            );

            Gizmos.DrawSphere(punto.position, 0.12f);

            Gizmos.DrawLine(
                punto.position,
                siguiente.position
            );
        }
    }
}
