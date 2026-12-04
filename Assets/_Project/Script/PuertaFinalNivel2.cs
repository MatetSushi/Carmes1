using UnityEngine;
using UnityEngine.SceneManagement;

public class PuertaFinalNivel2 : MonoBehaviour
{
    [Header("Referencias de Final")]
    public GameObject panelFinal;
    public TekePersecucion tekeTeke;

    [Header("Mensaje si falta la llave")]
    public string mensajeSinLlave = "Está cerrada con llave. Necesito encontrar la llave para salir.";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (LlavePickup.tieneLlave)
        {
            // Detiene al fantasma y muestra el final del juego
            if (tekeTeke != null) tekeTeke.DetenerPersecucion();

            if (panelFinal != null)
            {
                panelFinal.SetActive(true);
            }
        }
        else
        {
            if (DialogoNivel2.Instancia != null)
            {
                DialogoNivel2.Instancia.MostrarDialogo(mensajeSinLlave, 3f);
            }
        }
    }

    // Conecta estos métodos a los botones de PanelFinal y PanelDerrota
    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ReintentarNivel()
    {
        SceneManager.LoadScene("Level2");
    }
}