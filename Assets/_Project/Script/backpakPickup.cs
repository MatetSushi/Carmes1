using UnityEngine;
using TMPro;

public class BackpackPickup : MonoBehaviour
{
    [Header("Configuración de recogida")]
    public bool recogerAlTocar = false;
    public KeyCode teclaInteraccion = KeyCode.E;

    [Header("Indicador Visual (Globo / Presiona E)")]
    public GameObject indicadorInteraccion;
    public TextMeshProUGUI textoIndicador;
    public string mensajeInteraccion = "E (Interactuar)";

    [Header("Visual en el jugador")]
    [Tooltip("Arrastra aquí el objeto MochilaVisual que está dentro de Miku")]
    public GameObject mochilaEnJugador;

    [Header("Diálogo al recoger")]
    public IntroDialogueController controlDialogo;
    public string mensajeAlRecoger = "Ya es hora de irme";

    public static bool tieneMochila = false;
    private bool jugadorCerca = false;

    private void Awake()
    {
        tieneMochila = false;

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
        bool dialogoAbierto = controlDialogo != null && controlDialogo.Start_panel.activeSelf;

        if (indicadorInteraccion != null)
        {
            bool debeMostrar = jugadorCerca && !recogerAlTocar && !dialogoAbierto && !tieneMochila;
            if (indicadorInteraccion.activeSelf != debeMostrar)
            {
                indicadorInteraccion.SetActive(debeMostrar);
            }
        }

        if (!dialogoAbierto && !recogerAlTocar && jugadorCerca && Input.GetKeyDown(teclaInteraccion))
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
            if (indicadorInteraccion != null)
            {
                indicadorInteraccion.SetActive(false);
            }
        }
    }

    private void TomarMochila()
    {
        tieneMochila = true;

        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(false);
        }

        if (mochilaEnJugador != null)
        {
            mochilaEnJugador.SetActive(true);
        }

        if (controlDialogo != null)
        {
            controlDialogo.MostrarMensajeUnico(mensajeAlRecoger);
        }

        gameObject.SetActive(false);
    }
}