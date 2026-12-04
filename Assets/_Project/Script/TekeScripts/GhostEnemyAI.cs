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
        RetomandoPatrulla,
        Investigando,
        Buscando
    }

    [Header("Referencias")]
    [SerializeField] private Transform miku;
    [SerializeField] private Animator animator;
    [SerializeField] private TekeAudio sonidos;

    [Header("Velocidades")]
    [SerializeField] private float velocidadPatrulla = 1.5f;
    [SerializeField] private float velocidadPersecucion = 4f;
    [SerializeField] private float velocidadRetirada = 2f;
    [SerializeField] private float velocidadBusqueda = 2f;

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

    [Header("Memoria y Busqueda")]
    [SerializeField] private float tiempoInvestigacion = 8f;
    [SerializeField] private float tiempoBusqueda = 4f;
    [SerializeField] private float radioBusqueda = 1.5f;

    [Header("Obstaculos")]
    [SerializeField] private LayerMask capasObstaculos;
    [SerializeField] private float margenPared = 0.03f;

    [Header("Navegacion")]
    [SerializeField] private float intervaloRuta = 1f;
    [SerializeField] private float cambioDestino = 0.75f;

    [Header("Estado Actual")]
    [SerializeField] private Estado estadoActual;
    [SerializeField] private Vector2 ultimaPosicionVista;
    [SerializeField] private float temporizador;

    private TekeWaypoints waypoints;
    private TekeNavigation navegacion;
    private PlayerHealth saludMiku;

    private Vector2 destinoRetirada;

    private float siguienteBusqueda;
    private int puntoBusqueda;
    private bool tieneMemoria;

    private readonly Vector2[] direccionesBusqueda =
    {
        Vector2.up,
        Vector2.right,
        Vector2.down,
        Vector2.left
    };

    private void Awake()
    {
        waypoints = GetComponent<TekeWaypoints>();
        navegacion = GetComponent<TekeNavigation>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (sonidos == null)
            sonidos = GetComponent<TekeAudio>();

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

        // Comunicar la referencia al sistema de audio.

        if (sonidos != null)
            sonidos.ConfigurarObjetivo(miku);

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

        if (miku == null)
        {
            tieneMemoria = false;

            CambiarEstado(Estado.Patrullando);
            Patrullar(false);

            return;
        }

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
                    IniciarPersecucion();
                else
                    Patrullar(false);

                break;

            case Estado.Persiguiendo:

                if (!visible ||
                    distancia > rangoPerdida)
                {
                    IniciarInvestigacion();
                }
                else
                {
                    GuardarUltimaPosicion();

                    if (distancia <= rangoAtaque)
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
                }

                break;

            case Estado.Investigando:

                if (detectada)
                    IniciarPersecucion();
                else
                    Investigar();

                break;

            case Estado.Buscando:

                if (detectada)
                    IniciarPersecucion();
                else
                    BuscarAlrededores();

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
                    if (detectada)
                        IniciarPersecucion();
                    else
                        IniciarInvestigacion();
                }

                break;

            case Estado.RetomandoPatrulla:

                if (detectada)
                    IniciarPersecucion();
                else
                    Patrullar(true);

                break;
        }
    }

    // SISTEMA DE PATRULLAJE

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

    // SISTEMA DE PERSECUCION

    private void IniciarPersecucion()
    {
        GuardarUltimaPosicion();

        CambiarEstado(
            Estado.Persiguiendo
        );
    }

    private void GuardarUltimaPosicion()
    {
        if (miku == null)
            return;

        ultimaPosicionVista = miku.position;
        tieneMemoria = true;
    }

    // SISTEMA DE INVESTIGACION

    private void IniciarInvestigacion()
    {
        if (!tieneMemoria)
        {
            VolverAPatrullar();
            return;
        }

        temporizador =
            Mathf.Max(0f, tiempoInvestigacion);

        CambiarEstado(
            Estado.Investigando
        );
    }

    private void Investigar()
    {
        temporizador -= Time.fixedDeltaTime;

        float distancia = Vector2.Distance(
            navegacion.Posicion,
            ultimaPosicionVista
        );

        if (distancia <= 0.15f &&
            navegacion.CaminoLibre(
                ultimaPosicionVista
            ))
        {
            IniciarBusqueda();
            return;
        }

        if (temporizador <= 0f)
        {
            VolverAPatrullar();
            return;
        }

        navegacion.MoverConRuta(
            ultimaPosicionVista,
            velocidadBusqueda
        );
    }

    // BUSQUEDA EN LOS ALREDEDORES

    private void IniciarBusqueda()
    {
        puntoBusqueda = 0;

        temporizador =
            Mathf.Max(0f, tiempoBusqueda);

        CambiarEstado(
            Estado.Buscando
        );
    }

    private void BuscarAlrededores()
    {
        temporizador -= Time.fixedDeltaTime;

        if (temporizador <= 0f)
        {
            VolverAPatrullar();
            return;
        }

        for (int i = 0;
             i < direccionesBusqueda.Length;
             i++)
        {
            Vector2 destino =
                ultimaPosicionVista +
                direccionesBusqueda[puntoBusqueda] *
                Mathf.Max(0f, radioBusqueda);

            bool llego = Vector2.Distance(
                navegacion.Posicion,
                destino
            ) <= 0.1f;

            if (llego ||
                !navegacion.CaminoLibre(destino))
            {
                puntoBusqueda =
                    (puntoBusqueda + 1) %
                    direccionesBusqueda.Length;

                continue;
            }

            navegacion.MoverDirecto(
                destino,
                velocidadBusqueda
            );

            return;
        }

        navegacion.Detener();
    }

    // REGRESAR AL PATRULLAJE

    private void VolverAPatrullar()
    {
        tieneMemoria = false;

        CambiarEstado(
            Estado.RetomandoPatrulla
        );
    }

    // SISTEMA DE ATAQUE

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

    // SISTEMA DE DESCANSO

    private void IniciarDescanso()
    {
        temporizador = tiempoDescanso;

        CambiarEstado(
            Estado.Descansando
        );
    }

    // ADMINISTRACION DE ESTADOS Y AUDIO

    private void CambiarEstado(Estado nuevo)
    {
        if (estadoActual == nuevo)
            return;

        Estado anterior = estadoActual;

        estadoActual = nuevo;

        navegacion.ReiniciarRuta();
        navegacion.Detener();

        // Reproducir la alerta al descubrir a Miku.
        // No repetirla inmediatamente despues
        // de cada ataque y descanso.

        if (nuevo == Estado.Persiguiendo &&
            anterior != Estado.Descansando &&
            sonidos != null)
        {
            sonidos.ReproducirPersecucion();
        }
    }

    // VISUALIZACION EN UNITY

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoDeteccion
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoAtaque
        );

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoPerdida
        );

        if (Application.isPlaying &&
            tieneMemoria)
        {
            Gizmos.color = Color.magenta;

            Vector3 posicionMemoria =
                new Vector3(
                    ultimaPosicionVista.x,
                    ultimaPosicionVista.y,
                    transform.position.z
                );

            Gizmos.DrawSphere(
                posicionMemoria,
                0.15f
            );

            Gizmos.DrawWireSphere(
                posicionMemoria,
                radioBusqueda
            );
        }
    }
}