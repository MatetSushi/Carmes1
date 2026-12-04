using System.Collections;
using UnityEngine;
using TMPro;

public class IntroDialogueController : MonoBehaviour
{
    [Header("Referencia IU")]
    public GameObject Start_panel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    [Header("Control Player")]
    [Tooltip("ScripMovement")]
    public MonoBehaviour mikuMovement;

    [Header("Text Animation")]
    [Tooltip("segundos de espera")]
    public float typingSpeed = 0.04f;

    [Header("Audio de Texto (Bucle continuo)")]
    public AudioSource audioSource;
    public AudioClip sonidoTecleo;

    [Header("Intro")]
    public string characterName = "Miku";

    [TextArea(2, 4)]
    public string[] lines = new string[]
    {
        "Uaaaah... todavía tengo mucho sueño.",
        "Bueno, ya que estoy despierta, será mejor que me prepare.",
        "Creo que todavía tengo un poco de tiempo antes de salir...",
        "Veamos... ¿qué tengo que hacer hoy?",
        "¡Ah, mi mochila!"
    };

    private int currentLine = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (mikuMovement != null)
            mikuMovement.enabled = false;

        Start_panel.SetActive(true);
        if (nameText != null)
            nameText.text = characterName;

        currentLine = 0;
        StartTyping(lines[currentLine]);
    }

    public void NextLine()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            DetenerAudio();
            dialogueText.text = lines[currentLine];
            isTyping = false;
            return;
        }

        currentLine++;

        if (currentLine < lines.Length)
        {
            StartTyping(lines[currentLine]);
        }
        else
        {
            DetenerAudio();
            Start_panel.SetActive(false);

            if (mikuMovement != null)
                mikuMovement.enabled = true;
        }
    }

    // Llamado por BackpackPickup y Teletransportador
    public void MostrarMensajeUnico(string mensaje)
    {
        lines = new string[] { mensaje };
        currentLine = 0;

        if (mikuMovement != null)
            mikuMovement.enabled = false;

        if (nameText != null)
            nameText.text = characterName;

        Start_panel.SetActive(true);
        StartTyping(lines[0]);
    }

    private void StartTyping(string line)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine(line));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        IniciarAudio();

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        DetenerAudio();
        isTyping = false;
    }

    private void IniciarAudio()
    {
        if (audioSource != null && sonidoTecleo != null)
        {
            audioSource.clip = sonidoTecleo;
            audioSource.loop = true;
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    private void DetenerAudio()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}