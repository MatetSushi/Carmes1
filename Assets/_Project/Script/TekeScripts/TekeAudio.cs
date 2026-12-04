using UnityEngine;

public class TekeAudio : MonoBehaviour
{
    [Header("Fuentes de Audio")]
    [SerializeField] private AudioSource audioAmbiente;
    [SerializeField] private AudioSource audioPersecucion;

    [Header("Sonido Ambiental")]
    [SerializeField, Range(0f, 1f)]
    private float volumenAmbiente = 0.4f;

    [SerializeField, Min(0f)]
    private float distanciaMinima = 2f;

    [SerializeField, Min(0.1f)]
    private float distanciaMaxima = 12f;

    [SerializeField, Min(0.1f)]
    private float suavizadoVolumen = 3f;

    [Header("Sonido de Persecucion")]
    [SerializeField, Min(0f)]
    private float intervaloAlerta = 2f;

    private Transform miku;
    private float siguienteAlerta;

    private void OnEnable()
    {
        if (audioAmbiente != null)
        {
            audioAmbiente.loop = true;
            audioAmbiente.spatialBlend = 0f;
            audioAmbiente.volume = 0f;

            if (audioAmbiente.clip != null)
                audioAmbiente.Play();
        }

        if (audioPersecucion != null)
        {
            audioPersecucion.loop = false;
            audioPersecucion.spatialBlend = 0f;
        }
    }

    public void ConfigurarObjetivo(Transform jugador)
    {
        miku = jugador;
    }

    private void Update()
    {
        ActualizarAmbiente();
    }

    private void ActualizarAmbiente()
    {
        if (audioAmbiente == null)
            return;

        float volumenObjetivo = 0f;

        if (miku != null)
        {
            float distancia = Vector2.Distance(
                transform.position,
                miku.position
            );

            float maxima = Mathf.Max(
                distanciaMinima + 0.1f,
                distanciaMaxima
            );

            float intensidad = 1f - Mathf.InverseLerp(
                distanciaMinima,
                maxima,
                distancia
            );

            volumenObjetivo =
                intensidad * volumenAmbiente;
        }

        audioAmbiente.volume = Mathf.MoveTowards(
            audioAmbiente.volume,
            volumenObjetivo,
            suavizadoVolumen * Time.deltaTime
        );
    }

    // Al iniciar una persecucion.

    public void ReproducirPersecucion()
    {
        if (!isActiveAndEnabled ||
            audioPersecucion == null ||
            audioPersecucion.clip == null)
        {
            return;
        }

        if (Time.time < siguienteAlerta ||
            audioPersecucion.isPlaying)
        {
            return;
        }

        siguienteAlerta =
            Time.time + intervaloAlerta;

        audioPersecucion.PlayOneShot(
            audioPersecucion.clip
        );
    }

    private void OnDisable()
    {
        if (audioAmbiente != null)
            audioAmbiente.Stop();

        if (audioPersecucion != null)
            audioPersecucion.Stop();
    }
}