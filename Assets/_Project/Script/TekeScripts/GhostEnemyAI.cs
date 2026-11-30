using UnityEngine;

[RequireComponent(typeof(TekeWaypoints))]
[RequireComponent(typeof(TekeNavigation))]
public class GhostEnemyAI : MonoBehaviour
{
    private enum Estado
    {
        Patrullando,
        Persiguiendo,
        Retirandose,
        Descansando,
        RetomandoPatrulla
    }

    [Header("Referencias")]
    [SerializeField] private Transform miku;
    [SerializeField] private Animator animator;

    [Header("Velocidades")]
    [SerializeField] private float velocidadPatrulla = 1.5f;
    [SerializeField] private float velocidadPersecucion = 4f;
    [SerializeField] private float velocidadRetirada = 2f;

    [Header("Deteccion")]
    [SerializeField] private float rangoDeteccion = 6f;
    [SerializeField] private float rangoPerdida = 10f;

    [Header("Ataque")]
    [SerializeField] private float rangoAtaque = 0.9f;
    [SerializeField] private float danio = 20f;

    [Header("Retirada y Descanso")]
    [SerializeField] private float distanciaRetirada = 2f;
    [SerializeField] private float duracionRetirada = 1.2f;
    [SerializeField] private float tiempoDescanso = 3f;

    [Header("Obstaculos")]
    [SerializeField] private LayerMask capasObstaculos;
    [SerializeField] private float margenPared = 0.03f;

    [Header("Navegacion")]
    [SerializeField] private float intervaloRuta = 1f;
    [SerializeField] private float cambioDestino = 0.75f;

    [Header("Estado Actual")]
    [SerializeField] private Estado estadoActual;

    private TekeWaypoints waypoints;
    private TekeNavigation navegacion;
    private PlayerHealth saludMiku;

    private Vector2 destinoRetirada;

    private float temporizador;
    private float siguienteBusqueda;

    private void Awake()
    {
        waypoints = GetComponent<TekeWaypoints>();
        navegacion = GetComponent<TekeNavigation>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (waypoints == null || navegacion == null)
        {
            Debug.LogError(
                "Faltan componentes de Teke.",
                this
            );

            enabled = false;
            return;
        }

        bool configurado = navegacion.Configurar(
            animator,
            capasObstaculos,
            margenPared,
            intervaloRuta,
            cambioDestino
        );

        if (!configurado)
        {
            enabled = false;
            return;
        }

        if (capasObstaculos.value == 0)
        {
            Debug.LogWarning(
                "Teke no tiene capas de obstaculos asignadas.",
                this
            );
        }
    }

    private void Start()
    {
        estadoActual = Estado.Patrullando;

        BuscarMiku();
    }

    // BUSQUEDA AUTOMATICA DE MIKU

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

        if (miku == null)
            return;

        saludMiku =
            miku.GetComponentInParent<PlayerHealth>();

        if (saludMiku == null)
        {
            saludMiku =
                miku.GetComponentInChildren<PlayerHealth>();
        }

        if (saludMiku == null)
        {
            Debug.LogWarning(
                "Miku no tiene PlayerHealth.",
                this
            );
        }
    }

    // CONTROL PRINCIPAL DE LA IA

    private void FixedUpdate()
    {
        if (miku == null &&
            Time.time >= siguienteBusqueda)
        {
            BuscarMiku();
        }

        // Patrullar si no existe un jugador.
        if (miku == null)
        {
            CambiarEstado(Estado.Patrullando);

            Patrullar(false);

            return;
        }

        // Detenerse si Miku fue derrotada.
        if (saludMiku != null &&
            saludMiku.EstaDerrotada)
        {
            navegacion.Detener();
            return;
        }

        float distancia = Vector2.Distance(
            navegacion.Posicion,
            miku.position
        );

        bool visible =
            distancia <= Mathf.Max(
                rangoDeteccion,
                rangoPerdida
            ) &&
            navegacion.TieneLineaDeVision(
                miku.position
            );

        bool detectada =
            visible &&
            distancia <= rangoDeteccion;

        switch (estadoActual)
        {
            case Estado.Patrullando:

                if (detectada)
                {
                    CambiarEstado(
                        Estado.Persiguiendo
                    );
                }
                else
                {
                    Patrullar(false);
                }

                break;

            case Estado.Persiguiendo:

                if (!visible ||
                    distancia > rangoPerdida)
                {
                    CambiarEstado(
                        Estado.RetomandoPatrulla
                    );
                }
                else if (distancia <= rangoAtaque)
                {
                    Atacar();
                }
                else
                {
                    navegacion.MoverConRuta(
                        miku.position,
                        velocidadPersecucion
                    );
                }

                break;

            case Estado.Retirandose:

                temporizador -= Time.fixedDeltaTime;

                if (temporizador <= 0f ||
                    Vector2.Distance(
                        navegacion.Posicion,
                        destinoRetirada
                    ) <= 0.1f ||
                    !navegacion.MoverDirecto(
                        destinoRetirada,
                        velocidadRetirada
                    ))
                {
                    IniciarDescanso();
                }

                break;

            case Estado.Descansando:

                navegacion.Detener();

                temporizador -= Time.fixedDeltaTime;

                if (temporizador <= 0f)
                {
                    CambiarEstado(
                        detectada
                        ? Estado.Persiguiendo
                        : Estado.RetomandoPatrulla
                    );
                }

                break;

            case Estado.RetomandoPatrulla:

                if (detectada)
                {
                    CambiarEstado(
                        Estado.Persiguiendo
                    );
                }
                else
                {
                    Patrullar(true);
                }

                break;
        }
    }

    // SOLICITAR EL DESTINO DE PATRULLAJE

    private void Patrullar(bool retomando)
    {
        Vector2 destino =
            waypoints.ObtenerDestino();

        if (waypoints.LlegoAlDestino(
            navegacion.Posicion
        ) && navegacion.CaminoLibre(destino))
        {
            if (retomando)
            {
                CambiarEstado(
                    Estado.Patrullando
                );
            }

            waypoints.AvanzarPunto();

            Vector2 nuevoDestino =
                waypoints.ObtenerDestino();

            if (Vector2.Distance(
                destino, nuevoDestino
            ) > 0.001f)
            {
                navegacion.ReiniciarRuta();
            }

            destino = nuevoDestino;
        }

        navegacion.MoverConRuta(
            destino,
            velocidadPatrulla
        );
    }

    // SISTEMA DE ATAQUE Y DAÑO

    private void Atacar()
    {
        if (saludMiku != null)
        {
            saludMiku.RecibirDanio(danio);
        }

        Vector2 direccion =
            navegacion.Posicion -
            (Vector2)miku.position;

        direccion = direccion.normalized;

        if (direccion.sqrMagnitude < 0.001f)
            direccion = Vector2.up;

        destinoRetirada =
            navegacion.Posicion +
            direccion * distanciaRetirada;

        temporizador = duracionRetirada;

        CambiarEstado(
            Estado.Retirandose
        );
    }

    private void IniciarDescanso()
    {
        temporizador = tiempoDescanso;

        CambiarEstado(
            Estado.Descansando
        );
    }

    // ADMINISTRACION DE ESTADOS

    private void CambiarEstado(Estado nuevo)
    {
        if (estadoActual == nuevo)
            return;

        estadoActual = nuevo;

        navegacion.ReiniciarRuta();
        navegacion.Detener();
    }

    // VISUALIZACION DE LOS RANGOS

    private void OnDrawGizmosSelected()
    {
        // Deteccion.
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoDeteccion
        );

        // Ataque.
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoAtaque
        );

        // Perdida del jugador.
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoPerdida
        );
    }
}