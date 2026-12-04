using System.Collections;
using UnityEngine;
using TMPro;

public class DialogoNivel2 : MonoBehaviour
{
    public static DialogoNivel2 Instancia;

    [Header("Referencias UI")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoDialogo;

    [Header("Diálogo al iniciar Level 2")]
    public string mensajeInicial = "¿Dónde estoy? Necesito salir...";
    public float duracionInicial = 4f;

    private Coroutine rutinaActual;

    private void Awake()
    {
        Instancia = this;
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(mensajeInicial))
        {
            MostrarDialogo(mensajeInicial, duracionInicial);
        }
    }

    public void MostrarDialogo(string mensaje, float duracion = 3.5f)
    {
        if (panelDialogo == null || textoDialogo == null) return;

        if (rutinaActual != null) StopCoroutine(rutinaActual);
        rutinaActual = StartCoroutine(RutinaMostrar(mensaje, duracion));
    }

    private IEnumerator RutinaMostrar(string mensaje, float duracion)
    {
        textoDialogo.text = mensaje;
        panelDialogo.SetActive(true);
        yield return new WaitForSeconds(duracion);
        panelDialogo.SetActive(false);
    }
}