using UnityEngine;

public class TekePersecucion : MonoBehaviour
{
    [Header("Configuración de persecución")]
    public Transform objetivoMiku;
    public float velocidadPersecucion = 6.2f;
    public bool persiguiendo = false;

    [Header("UI de Derrota (Game Over)")]
    public GameObject panelDerrota;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (objetivoMiku == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) objetivoMiku = player.transform;
        }
    }

    public void IniciarPersecucion()
    {
        persiguiendo = true;
    }

    public void DetenerPersecucion()
    {
        persiguiendo = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (!persiguiendo || objetivoMiku == null || rb == null)
        {
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direccion = ((Vector2)objetivoMiku.position - rb.position).normalized;
        rb.linearVelocity = direccion * velocidadPersecucion;

        if (spriteRenderer != null && Mathf.Abs(direccion.x) > 0.05f)
        {
            spriteRenderer.flipX = direccion.x < 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (persiguiendo && collision.gameObject.CompareTag("Player"))
        {
            DetenerPersecucion();
            if (panelDerrota != null)
            {
                panelDerrota.SetActive(true);
            }
        }
    }
}