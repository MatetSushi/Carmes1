using UnityEngine;
using TMPro; // Necesario para componentes TextMeshPro

public class Interactable : MonoBehaviour
{
    [Header("Interfaz de Usuario (UI)")]
    [SerializeField] private GameObject interactPrompt; // Texto "[E] Interactuar"
    [SerializeField] private GameObject dialoguePanel;  // El panel del cuadro de diálogo
    [SerializeField] private TMP_Text dialogueText;     // El componente de texto

    [Header("Mensaje de Historia / Rumor")]
    [TextArea(2, 5)]
    [SerializeField] private string dialogueMessage = "Escuché un rumor entre los estudiantes sobre la leyenda del Teke Teke...";

    private bool isPlayerNearby = false;

    private void Start()
    {
        // Asegurar que la UI inicie oculta
        if (interactPrompt != null) interactPrompt.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (interactPrompt != null) interactPrompt.SetActive(true); // Muestra "[E] Interactuar"
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
            // Oculta la interfaz al alejarse
            if (interactPrompt != null) interactPrompt.SetActive(false);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (dialoguePanel != null)
            {
                // Alterna la visibilidad del cuadro de diálogo
                bool show = !dialoguePanel.activeSelf;
                dialoguePanel.SetActive(show);

                if (show && dialogueText != null)
                {
                    dialogueText.text = dialogueMessage;
                }
            }
        }
    }
}