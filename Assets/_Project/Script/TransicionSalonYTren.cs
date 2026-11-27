using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TransicionSalonYTren : MonoBehaviour
{
    [Header("Interfaz de Pantalla Negra y Texto")]
    public Image pantallaNegra; // Ahora pide directamente un Image normal
    public GameObject panelDialogo;
    public TextMeshProUGUI textoDialogo;

    [Header("Zonas (Triggers)")]
    public Collider2D triggerSalon;
    public Collider2D triggerPuntoTren;

    [Header("Destino Final (En la misma escena)")]
    public bool cambiarDeEscena = false;
    public string nombreEscenaTren = "EscenaTren";
    public Transform puntoSpawnTren;

    [Header("Jugador")]
    public MonoBehaviour scriptMovimientoMiku;

    private bool pasoPorSalon = false;
    private bool yendoAlTren = false;

    void Start()
    {
        if (pantallaNegra != null)
        {
            pantallaNegra.gameObject.SetActive(true);
            pantallaNegra.raycastTarget = false; // No bloquea clics
            pantallaNegra.color = new Color(0f, 0f, 0f, 0f); // Negro totalmente transparente
        }

        if (triggerPuntoTren != null) triggerPuntoTren.enabled = false;
    }

    public void ActivarZona(string nombreZona, GameObject jugador)
    {
        if (nombreZona == "Salon" && !pasoPorSalon)
        {
            pasoPorSalon = true;
            StartCoroutine(SecuenciaSalon(jugador));
        }
        else if (nombreZona == "Tren" && pasoPorSalon && !yendoAlTren)
        {
            yendoAlTren = true;
            StartCoroutine(SecuenciaFinalTren(jugador));
        }
    }

    IEnumerator SecuenciaSalon(GameObject jugador)
    {
        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = false;

        // 1. La pantalla se pone negra rápido (0.25 segundos)
        yield return StartCoroutine(Fundido(0f, 1f, 0.25f));

        // 2. Mientras está en negro, volteamos a Miku para que mire de frente
        Animator animMiku = jugador.GetComponent<Animator>();
        if (animMiku != null)
        {
            animMiku.SetFloat("movex", 0f);
            animMiku.SetFloat("movey", -1f);
            animMiku.SetFloat("speed", 0f);
        }

        // 3. Dice "Ya es hora de irse, es tarde..." con la pantalla en negro
        panelDialogo.SetActive(true);
        textoDialogo.text = "Miku: Ya es hora de irse, es tarde...";
        yield return new WaitForSeconds(3f);
        panelDialogo.SetActive(false);

        // 4. La pantalla vuelve a aclararse rápido (0.25 segundos)
        yield return StartCoroutine(Fundido(1f, 0f, 0.25f));

        // 5. Ya en el salón aclarado, dice su frase sobre la leyenda
        panelDialogo.SetActive(true);
        textoDialogo.text = "Miku: Es hora de regresar a casa, pero qué leyenda tan...";
        yield return new WaitForSeconds(3.5f);
        panelDialogo.SetActive(false);

        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = true;
        if (triggerPuntoTren != null) triggerPuntoTren.enabled = true;
    }

    IEnumerator SecuenciaFinalTren(GameObject jugador)
    {
        if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = false;

        yield return StartCoroutine(Fundido(0f, 1f, 0.8f));
        yield return new WaitForSeconds(0.5f);

        if (cambiarDeEscena)
        {
            SceneManager.LoadScene(nombreEscenaTren);
        }
        else if (puntoSpawnTren != null)
        {
            jugador.transform.position = puntoSpawnTren.position;

            Animator animMiku = jugador.GetComponent<Animator>();
            if (animMiku != null)
            {
                animMiku.SetFloat("movex", 0f);
                animMiku.SetFloat("movey", -1f);
                animMiku.SetFloat("speed", 0f);
            }

            yield return StartCoroutine(Fundido(1f, 0f, 0.8f));
            if (scriptMovimientoMiku != null) scriptMovimientoMiku.enabled = true;
        }
    }

    IEnumerator Fundido(float inicio, float fin, float duracion)
    {
        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(inicio, fin, tiempo / duracion);
            pantallaNegra.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        pantallaNegra.color = new Color(0f, 0f, 0f, fin);
    }
}