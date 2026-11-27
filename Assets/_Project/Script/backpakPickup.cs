using UnityEngine;

public class BackpackPickup : MonoBehaviour
{
    [Header("Configuración de recogida")]
    public bool recogerAlTocar = false;
    public KeyCode teclaInteraccion = KeyCode.E;

    [Header("Visual en el jugador")]
    [Tooltip("Arrastra aquí el objeto MochilaVisual que está dentro de Miku")]
    public GameObject mochilaEnJugador;

    public static bool tieneMochila = false;
    private bool jugadorCerca = false;

    private void Update()
    {
        if (!recogerAlTocar && jugadorCerca && Input.GetKeyDown(teclaInteraccion))
        {
            TomarMochila();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (recogerAlTocar)
            {
                TomarMochila();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
        }
    }

    private void TomarMochila()
    {
        tieneMochila = true;

        // Enciende la mochila en la espalda de Miku
        if (mochilaEnJugador != null)
        {
            mochilaEnJugador.SetActive(true);
        }

        if (mochilaEnJugador != null)
        {
            mochilaEnJugador.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}

