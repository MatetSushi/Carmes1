using UnityEngine;
using TMPro;

public class LlavePickup : MonoBehaviour
{
    public static bool tieneLlave = false;

    [Header("Configuración de recogida")]
    public bool recogerAlTocar = false;
    public KeyCode teclaInteraccion = KeyCode.E;

    [Header("Indicador Visual (Globo / Presiona E)")]
    public GameObject indicadorInteraccion;
    public TextMeshProUGUI textoIndicador;
    public string mensajeInteraccion = "E (Recoger)";

    [Header("Diálogo al recoger")]
    public string mensajeAlRecoger = "¡Tengo la llave! Debo llegar a la puerta.";
    public float duracionDialogo = 3f;

    private bool jugadorCerca = false;

    private void Awake()
    {
        tieneLlave = false;

        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(false);
        }

        if (textoIndicador != null)
        {
            textoIndicador.text = mensajeInteraccion;
        }
    }

    private void Update()
    {
        bool dialogoAbierto = DialogoNivel2.Instancia != null 
                              && DialogoNivel2.Instancia.panelDialogo != null 
                              && DialogoNivel2.Instancia.panelDialogo.activeSelf;

        if (indicadorInteraccion != null)
        {
            bool debeMostrar = jugadorCerca && !recogerAlTocar && !dialogoAbierto && !tieneLlave;
            if (indicadorInteraccion.activeSelf != debeMostrar)
            {
                indicadorInteraccion.SetActive(debeMostrar);
            }
        }

        if (!dialogoAbierto && !recogerAlTocar && jugadorCerca && Input.GetKeyDown(teclaInteraccion))
        {
            RecogerLlave();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (recogerAlTocar)
            {
                RecogerLlave();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (indicadorInteraccion != null)
            {
                indicadorInteraccion.SetActive(false);
            }
        }
    }

    private void RecogerLlave()
    {
        tieneLlave = true;

        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(false);
        }

        if (DialogoNivel2.Instancia != null)
        {
            DialogoNivel2.Instancia.MostrarDialogo(mensajeAlRecoger, duracionDialogo);
        }

        gameObject.SetActive(false);
    }
}