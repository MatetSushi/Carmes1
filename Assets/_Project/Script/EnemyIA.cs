
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GhostEnemyAI : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform miku;

    [Header("Configuracion de IA")]
    public float velocidad = 2f;
    public float rangoDeteccion = 5f;
    public float distanciaParada = 0.8f;
    public bool regresarAlInicio = true;

    [Header("Animaciones")]
    public Animator animator;

    private Rigidbody2D rb;
    private Vector2 posicionInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        posicionInicial = rb.position;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // Comienza quieto, mirando hacia abajo.
        if (animator != null)
        {
            animator.SetInteger("Direccion", 0);
            animator.speed = 0f;
        }

        // Buscar a Miku automaticamente
        if (miku == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                miku = player.transform;
        }
    }

    void FixedUpdate()
    {
        if (miku == null)
            return;

        float distancia = Vector2.Distance(
            rb.position, miku.position
        );

        Vector2 destino = rb.position;

        if (distancia <= rangoDeteccion)
        {
            if (distancia > distanciaParada)
                destino = miku.position;
        }
        else if (regresarAlInicio)
        {
            destino = posicionInicial;
        }

        Vector2 nuevaPosicion = Vector2.MoveTowards(
            rb.position,
            destino,
            velocidad * Time.fixedDeltaTime
        );

        Vector2 direccion = nuevaPosicion - rb.position;

        rb.MovePosition(nuevaPosicion);

        ActualizarAnimacion(direccion);
    }

    void ActualizarAnimacion(Vector2 direccion)
    {
        if (animator == null)
            return;

        // Si esta quieto, congelar la animacion
        if (direccion.sqrMagnitude < 0.000001f)
        {
            animator.speed = 0f;
            return;
        }

        // Si se mueve, reproducir la animacion
        animator.speed = 1f;

        int nuevaDireccion;

        // Determinar la direccion predominante
        if (Mathf.Abs(direccion.x) >
            Mathf.Abs(direccion.y))
        {
            if (direccion.x > 0)
                nuevaDireccion = 3; // Derecha
            else
                nuevaDireccion = 2; // Izquierda
        }
        else
        {
            if (direccion.y > 0)
                nuevaDireccion = 1; // Arriba
            else
                nuevaDireccion = 0; // Abajo
        }

        animator.SetInteger(
            "Direccion",
            nuevaDireccion
        );
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoDeteccion
        );
    }
}
