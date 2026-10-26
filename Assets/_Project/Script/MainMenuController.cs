using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cargar escenas

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Carga la escena del juego. El nombre debe ser idéntico al de tu escena.
        SceneManager.LoadScene("SampleScene"); 
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); // Cierra el juego al exportarlo
    }
}