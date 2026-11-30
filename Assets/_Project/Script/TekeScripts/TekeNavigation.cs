using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(TekePathfinding))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class TekeNavigation : MonoBehaviour
{
    [Header("Diagnostico de navegacion")]
    [SerializeField]
    private int puntosRutaRestantes;

    private Rigidbody2D rb;
    private Animator animator;
    private TekePathfinding pathfinding;

    private ContactFilter2D filtroObstaculos;

    private readonly RaycastHit2D[] impactos =
        new RaycastHit2D[1];

    private readonly List<Vector2> ruta =
        new List<Vector2>();

    private Vector2 destinoRuta;

    private int indiceRuta;

    private float siguienteRuta;
    private float intervaloRuta;
    private float cambioDestino;

    private bool tieneDestino;

    public Vector2 Posicion => rb.position;

    // CONFIGURACION PRINCIPAL

    public bool Configurar(
        Animator animador,
        LayerMask capas,
        float margen,
        float intervalo,
        float distanciaCambio)
    {
        rb = GetComponent<Rigidbody2D>();

        pathfinding =
            GetComponent<TekePathfinding>();

        CapsuleCollider2D colliderTeke =
            GetComponent<CapsuleCollider2D>();

        if (pathfinding == null ||
            colliderTeke == null ||
            !colliderTeke.enabled)
        {
            Debug.LogError(
                "Teke necesita Pathfinding y " +
                "CapsuleCollider2D activo.",
                this
            );

            return false;
        }

        animator = animador;

        intervaloRuta =
            Mathf.Max(0.2f, intervalo);

        cambioDestino =
            Mathf.Max(0.1f, distanciaCambio);

        filtroObstaculos =
            new ContactFilter2D();

        filtroObstaculos.SetLayerMask(capas);
        filtroObstaculos.useTriggers = false;

        pathfinding.Configurar(
            capas,
            margen
        );

        return true;
    }

    // LINEA DE VISION

    public bool TieneLineaDeVision(
        Vector2 destino)
    {
        return Physics2D.Linecast(
            rb.position,
            destino,
            filtroObstaculos,
            impactos
        ) == 0;
    }

    // COMPROBAR OBSTACULOS

    public bool CaminoLibre(Vector2 destino)
    {
        return pathfinding.CaminoLibre(
            rb.position,
            destino
        );
    }

    // NAVEGACION CON RUTAS ALTERNATIVAS

    public void MoverConRuta(
        Vector2 destino,
        float velocidad)
    {
        // Si el camino directo esta libre,
        // no es necesario utilizar A*.

        if (CaminoLibre(destino))
        {
            LimpiarRuta();

            MoverDirecto(
                destino,
                velocidad
            );

            return;
        }

        // Comprobar si cambio el destino.

        bool cambio =
            !tieneDestino ||
            Vector2.Distance(
                destinoRuta,
                destino
            ) > cambioDestino;

        // Calcular una ruta alternativa.

        if ((cambio || indiceRuta >= ruta.Count) &&
            Time.time >= siguienteRuta)
        {
            siguienteRuta =
                Time.time + intervaloRuta;

            destinoRuta = destino;
            tieneDestino = true;
            indiceRuta = 0;

            pathfinding.BuscarRuta(
                rb.position,
                destino,
                ruta
            );
        }

        // Avanzar entre los nodos encontrados.

        while (indiceRuta < ruta.Count &&
               Vector2.Distance(
                   rb.position,
                   ruta[indiceRuta]
               ) <= 0.001f)
        {
            indiceRuta++;
        }

        puntosRutaRestantes =
            ruta.Count - indiceRuta;

        // Si no existe ruta,
        // detenerse y volver a intentar.

        if (indiceRuta >= ruta.Count)
        {
            Detener();
            return;
        }

        // Seguir la ruta calculada.

        if (!MoverDirecto(
            ruta[indiceRuta],
            velocidad))
        {
            LimpiarRuta();
        }
    }

    // MOVIMIENTO FISICO

    public bool MoverDirecto(
        Vector2 destino,
        float velocidad)
    {
        Vector2 siguiente = Vector2.MoveTowards(
            rb.position,
            destino,
            Mathf.Max(0f, velocidad) *
            Time.fixedDeltaTime
        );

        Vector2 direccion =
            siguiente - rb.position;

        // Detenerse al llegar al destino.

        if (direccion.sqrMagnitude < 0.00000001f)
        {
            Detener();
            return true;
        }

        // Evitar atravesar paredes.

        if (!CaminoLibre(siguiente))
        {
            Detener();
            return false;
        }

        rb.MovePosition(siguiente);

        ActualizarAnimacion(direccion);

        return true;
    }

    // ADMINISTRACION DE RUTAS

    private void LimpiarRuta()
    {
        ruta.Clear();

        indiceRuta = 0;
        puntosRutaRestantes = 0;

        tieneDestino = false;
    }

    public void ReiniciarRuta()
    {
        LimpiarRuta();

        siguienteRuta = 0f;
    }

    // DETENER AL ENEMIGO

    public void Detener()
    {
        rb.MovePosition(rb.position);

        if (animator != null)
            animator.speed = 0f;
    }

    // ANIMACIONES DIRECCIONALES

    private void ActualizarAnimacion(
        Vector2 direccion)
    {
        if (animator == null)
            return;

        animator.speed = 1f;

        // Movimiento horizontal.

        if (Mathf.Abs(direccion.x) >
            Mathf.Abs(direccion.y))
        {
            animator.SetInteger(
                "Direccion",
                direccion.x > 0f ? 3 : 2
            );
        }
        else
        {
            // Movimiento vertical.

            animator.SetInteger(
                "Direccion",
                direccion.y > 0f ? 1 : 0
            );
        }
    }

    // VISUALIZACION DE RUTAS A*

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        Gizmos.color =
            new Color(1f, 0.45f, 0f);

        Vector3 anterior =
            transform.position;

        for (int i = indiceRuta;
             i < ruta.Count;
             i++)
        {
            Vector3 siguiente =
                new Vector3(
                    ruta[i].x,
                    ruta[i].y,
                    transform.position.z
                );

            Gizmos.DrawLine(
                anterior,
                siguiente
            );

            Gizmos.DrawSphere(
                siguiente,
                0.06f
            );

            anterior = siguiente;
        }
    }
}