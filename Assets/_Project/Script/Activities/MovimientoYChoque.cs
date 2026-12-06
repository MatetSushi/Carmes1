using UnityEngine;

public class MovimientoYChoque : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb;
    private float directioY;
    private float directioX;
    private Vector2 direction;

    void Start()
    {
    }

    void Update()
    {
        directioY = Input.GetAxisRaw("Vertical");

        directioX = Input.GetAxisRaw("Horizontal");

        direction = new Vector2(directioX, directioY).normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Destruye el objeto con el tag Otherball
        if (collision.gameObject.CompareTag("Otherball"))
        {
            Destroy(collision.gameObject);
        }
    }
}