using UnityEngine;

public class TekeWaypoints : MonoBehaviour
{
    public enum TipoPatrullaje
    {
        Loop,
        PingPong
    }

    [Header("Configuracion del recorrido")]
    [SerializeField] private Transform puntosPatrullaje;

    [SerializeField] private TipoPatrullaje tipoPatrullaje =
        TipoPatrullaje.PingPong;

    [Header("Estado del recorrido")]
    [SerializeField] private int puntoActual;
    [SerializeField] private int sentidoPatrulla = 1;

    private Vector2 posicionInicial;

    private int CantidadPuntos =>
        puntosPatrullaje == null
        ? 0
        : puntosPatrullaje.childCount;

    private void Awake()
    {
        posicionInicial = transform.position;

        puntoActual = 0;
        sentidoPatrulla = 1;

        // Buscar automaticamente los Waypoints.
        if (puntosPatrullaje == null &&
            transform.parent != null)
        {
            puntosPatrullaje =
                transform.parent.Find("PuntosPatrullaje");
        }
    }

    // Obtener el destino pendiente.
    public Vector2 ObtenerDestino()
    {
        if (CantidadPuntos == 0)
            return posicionInicial;

        puntoActual = Mathf.Clamp(
            puntoActual,
            0,
            CantidadPuntos - 1
        );

        return puntosPatrullaje
            .GetChild(puntoActual).position;
    }

    // Comprobar si Teke llego al destino.
    public bool LlegoAlDestino(Vector2 posicion)
    {
        return Vector2.Distance(
            posicion,
            ObtenerDestino()
        ) <= 0.1f;
    }

    // Avanzar al siguiente punto.
    public void AvanzarPunto()
    {
        int cantidad = CantidadPuntos;

        if (cantidad <= 1)
        {
            puntoActual = 0;
            return;
        }

        puntoActual = Mathf.Clamp(
            puntoActual, 0, cantidad - 1
        );

        if (tipoPatrullaje == TipoPatrullaje.Loop)
        {
            puntoActual =
                (puntoActual + 1) % cantidad;
        }
        else
        {
            // Cambiar el sentido al llegar
            // al principio o al final.
            if (puntoActual == cantidad - 1)
                sentidoPatrulla = -1;
            else if (puntoActual == 0)
                sentidoPatrulla = 1;

            puntoActual += sentidoPatrulla;
        }
    }

    // Dibujar la ruta en la ventana Scene.
    private void OnDrawGizmosSelected()
    {
        Transform ruta = puntosPatrullaje;

        if (ruta == null && transform.parent != null)
        {
            ruta = transform.parent.Find(
                "PuntosPatrullaje"
            );
        }

        if (ruta == null || ruta.childCount == 0)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < ruta.childCount; i++)
        {
            Vector3 punto = ruta.GetChild(i).position;

            Gizmos.DrawSphere(punto, 0.12f);

            if (i < ruta.childCount - 1)
            {
                Gizmos.DrawLine(
                    punto,
                    ruta.GetChild(i + 1).position
                );
            }
            else if (tipoPatrullaje ==
                     TipoPatrullaje.Loop)
            {
                Gizmos.DrawLine(
                    punto,
                    ruta.GetChild(0).position
                );
            }
        }

        // Resaltar el destino actual.
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;

            int indice = Mathf.Clamp(
                puntoActual,
                0,
                ruta.childCount - 1
            );

            Gizmos.DrawWireSphere(
                ruta.GetChild(indice).position,
                0.25f
            );
        }
    }
}