using UnityEngine.InputSystem;
using UnityEngine;
using UnityEditor.Callbacks;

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
        rb.MovePosition (
            rb.position + direction * speed * Time.fixedDeltaTime
        ); 

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Si choca con un objeto que tenga el tag "Player", se destruye a sí mismo
        if (collision.gameObject.CompareTag("Otherball"))
        {
            Destroy(collision.gameObject);
        }
    }
}