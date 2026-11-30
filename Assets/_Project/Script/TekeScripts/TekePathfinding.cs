using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CapsuleCollider2D))]
public class TekePathfinding : MonoBehaviour
{
    [Header("Cuadricula de navegacion")]
    [SerializeField, Min(0.1f)]
    private float tamCelda = 0.5f;

    [SerializeField, Min(1f)]
    private float margenBusqueda = 24f;

    [SerializeField, Min(100)]
    private int maxNodos = 12000;

    [Header("Diagnostico")]
    [SerializeField]
    private string resultadoBusqueda = "Sin buscar";

    private CapsuleCollider2D cuerpo;
    private ContactFilter2D filtro;
    private float margen;

    private readonly RaycastHit2D[] impactos =
        new RaycastHit2D[1];

    private readonly Collider2D[] ocupados =
        new Collider2D[1];

    private static readonly Vector2Int[] direcciones =
    {
        Vector2Int.right,
        Vector2Int.left,
        Vector2Int.up,
        Vector2Int.down
    };

    // CONFIGURACION INICIAL

    public void Configurar(
        LayerMask capas,
        float margenPared)
    {
        cuerpo = GetComponent<CapsuleCollider2D>();

        margen = Mathf.Max(0f, margenPared);

        filtro = new ContactFilter2D();
        filtro.SetLayerMask(capas);
        filtro.useTriggers = false;
    }

    // OBTENER EL TAMANO REAL DEL COLLIDER

    private Vector2 Tamano
    {
        get
        {
            Vector3 escala =
                cuerpo.transform.lossyScale;

            return new Vector2(
                cuerpo.size.x * Mathf.Abs(escala.x),
                cuerpo.size.y * Mathf.Abs(escala.y)
            ) + Vector2.one * margen * 2f;
        }
    }

    private Vector2 Offset =>
        (Vector2)cuerpo.transform.TransformVector(
            cuerpo.offset
        );

    private float Angulo =>
        cuerpo.transform.eulerAngles.z;

    // COMPROBAR POSICIONES LIBRES

    private bool PosicionLibre(Vector2 posicion)
    {
        return Physics2D.OverlapCapsule(
            posicion + Offset,
            Tamano,
            cuerpo.direction,
            Angulo,
            filtro,
            ocupados
        ) == 0;
    }

    // COMPROBAR CAMINOS LIBRES

    public bool CaminoLibre(
        Vector2 origen,
        Vector2 destino)
    {
        if (cuerpo == null || !cuerpo.enabled)
            return false;

        if (!PosicionLibre(destino))
            return false;

        Vector2 delta = destino - origen;

        if (delta.sqrMagnitude < 0.00000001f)
            return true;

        return Physics2D.CapsuleCast(
            origen + Offset,
            Tamano,
            cuerpo.direction,
            Angulo,
            delta.normalized,
            filtro,
            impactos,
            delta.magnitude
        ) == 0;
    }

    // ALGORITMO DE NAVEGACION A*

    public bool BuscarRuta(
        Vector2 inicio,
        Vector2 destino,
        List<Vector2> ruta)
    {
        ruta.Clear();

        if (cuerpo == null || !cuerpo.enabled)
        {
            resultadoBusqueda =
                "Collider no disponible";

            return false;
        }

        if (!PosicionLibre(inicio) ||
            !PosicionLibre(destino))
        {
            resultadoBusqueda =
                "Inicio o destino bloqueado";

            return false;
        }

        // Utilizar el camino directo si esta libre.

        if (CaminoLibre(inicio, destino))
        {
            ruta.Add(destino);

            resultadoBusqueda = "Camino directo";

            return true;
        }

        // Crear una cuadricula virtual.

        float celda = Mathf.Max(0.1f, tamCelda);

        int extra = Mathf.CeilToInt(
            Mathf.Max(1f, margenBusqueda) / celda
        );

        Vector2 meta = (destino - inicio) / celda;

        int minX =
            Mathf.FloorToInt(Mathf.Min(0f, meta.x))
            - extra;

        int maxX =
            Mathf.CeilToInt(Mathf.Max(0f, meta.x))
            + extra;

        int minY =
            Mathf.FloorToInt(Mathf.Min(0f, meta.y))
            - extra;

        int maxY =
            Mathf.CeilToInt(Mathf.Max(0f, meta.y))
            + extra;

        Vector2Int origen = Vector2Int.zero;

        var abiertos = new List<Vector2Int>
        {
            origen
        };

        var cerrados = new HashSet<Vector2Int>();

        var costos = new Dictionary<Vector2Int, int>
        {
            { origen, 0 }
        };

        var padres =
            new Dictionary<Vector2Int, Vector2Int>();

        int visitados = 0;

        while (abiertos.Count > 0 &&
               visitados < maxNodos)
        {
            int mejor = 0;

            float mejorF = float.PositiveInfinity;
            float mejorH = float.PositiveInfinity;

            // Seleccionar el nodo con menor costo.

            for (int i = 0; i < abiertos.Count; i++)
            {
                Vector2Int n = abiertos[i];

                float h = Vector2.Distance(
                    (Vector2)n,
                    meta
                );

                float f = costos[n] + h;

                if (f < mejorF ||
                    (Mathf.Approximately(f, mejorF)
                     && h < mejorH))
                {
                    mejor = i;
                    mejorF = f;
                    mejorH = h;
                }
            }

            Vector2Int actual = abiertos[mejor];

            abiertos.RemoveAt(mejor);
            cerrados.Add(actual);

            visitados++;

            Vector2 posicion =
                inicio + (Vector2)actual * celda;

            // Comprobar si llegamos al destino.

            if (Vector2.Distance(posicion, destino)
                <= celda * 1.5f &&
                CaminoLibre(posicion, destino))
            {
                while (actual != origen)
                {
                    ruta.Add(
                        inicio + (Vector2)actual * celda
                    );

                    actual = padres[actual];
                }

                ruta.Reverse();
                ruta.Add(destino);

                resultadoBusqueda =
                    "Ruta encontrada (" +
                    visitados + " nodos)";

                return true;
            }

            // Explorar las cuatro direcciones.

            foreach (Vector2Int dir in direcciones)
            {
                Vector2Int vecino = actual + dir;

                if (vecino.x < minX ||
                    vecino.x > maxX ||
                    vecino.y < minY ||
                    vecino.y > maxY ||
                    cerrados.Contains(vecino))
                {
                    continue;
                }

                int nuevoCosto = costos[actual] + 1;

                if (costos.TryGetValue(
                    vecino, out int anterior) &&
                    nuevoCosto >= anterior)
                {
                    continue;
                }

                Vector2 siguiente =
                    inicio + (Vector2)vecino * celda;

                if (!CaminoLibre(posicion, siguiente))
                    continue;

                costos[vecino] = nuevoCosto;
                padres[vecino] = actual;

                if (!abiertos.Contains(vecino))
                    abiertos.Add(vecino);
            }
        }

        resultadoBusqueda = visitados >= maxNodos
            ? "Limite de nodos alcanzado"
            : "Sin ruta dentro del area de busqueda";

        return false;
    }
}