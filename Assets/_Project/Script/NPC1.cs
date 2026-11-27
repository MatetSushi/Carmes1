using UnityEngine;

public class NPC1 : MonoBehaviour
{
    [Header("Ruta (Se detiene al llegar al último)")]
    public Transform[] puntosDestino;
    public float velocidad = 1.5f;

    private int indiceActual = 0;
    private bool terminoRuta = false;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (terminoRuta || puntosDestino.Length == 0) return;

        Transform objetivo = puntosDestino[indiceActual];
        Vector2 direccion = ((Vector2)objetivo.position - rb.position).normalized;

        // Mover hacia el punto actual
        rb.MovePosition(rb.position + direccion * velocidad * Time.fixedDeltaTime);

        // Enviar dirección cardinal limpia al Animator (evita diagonales confusas)
        if (Mathf.Abs(direccion.x) > Mathf.Abs(direccion.y))
        {
            // Se mueve principalmente horizontal (Derecha o Izquierda)
            animator.SetFloat("moveX", Mathf.Sign(direccion.x));
            animator.SetFloat("moveY", 0f);
        }
        else
        {
            // Se mueve principalmente vertical (Arriba o Abajo)
            animator.SetFloat("moveX", 0f);
            animator.SetFloat("moveY", Mathf.Sign(direccion.y));
        }

        animator.speed = 0.5f;

        // Verificar si llegó al punto actual
        if (Vector2.Distance(rb.position, objetivo.position) < 0.1f)
        {
            indiceActual++;

            if (indiceActual >= puntosDestino.Length)
            {
                terminoRuta = true;
                animator.speed = 0f;
            }
        }
    }   
}
