using UnityEngine;

public class LlavePickup : MonoBehaviour
{
    public static bool tieneLlave = false;

    [Header("Opciones de recogida")]
    public bool recogerAlTocar = true;
    public KeyCode teclaInteraccion = KeyCode.E;

    private bool jugadorCerca = false;

    private void Awake()
    {
        // Reinicia el estado cada vez que comienza el nivel
        tieneLlave = false;
    }

    private void Update()
    {
        if (!recogerAlTocar && jugadorCerca && Input.GetKeyDown(teclaInteraccion))
        {
            RecogerLlave();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jugadorCerca = true;
        if (recogerAlTocar)
        {
            RecogerLlave();
        }
        else if (DialogoNivel2.Instancia != null)
        {
            DialogoNivel2.Instancia.MostrarDialogo("Presiona E para tomar la llave.", 2f);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) jugadorCerca = false;
    }

    private void RecogerLlave()
    {
        tieneLlave = true;

        if (DialogoNivel2.Instancia != null)
        {
            DialogoNivel2.Instancia.MostrarDialogo("¡Tengo la llave! Debo llegar a la puerta.", 3f);
        }

        gameObject.SetActive(false);
    }
}