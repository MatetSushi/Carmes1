using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidad de Movimiento")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;

    [Header("Sistema de Estamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrain = 25f; // Estamina consumida por segundo al correr
    [SerializeField] private float staminaRegen = 15f; // Estamina recuperada por segundo

    private float currentStamina;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isRunning;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStamina = maxStamina;
    }

    private void Update()
    {
        // 1. Entrada de movimiento
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;

        // 2. Lógica de carrera con Shift
        bool wantsToRun = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool isMoving = moveInput.magnitude > 0.1f;

        if (wantsToRun && isMoving && currentStamina > 0)
        {
            isRunning = true;
            currentStamina -= staminaDrain * Time.deltaTime;
            if (currentStamina < 0) currentStamina = 0;
        }
        else
        {
            isRunning = false;
            if (currentStamina < maxStamina)
            {
                currentStamina += staminaRegen * Time.deltaTime;
                if (currentStamina > maxStamina) currentStamina = maxStamina;
            }
        }
    }

    private void FixedUpdate()
    {
        // Aplicar velocidad dependiendo de si corre o camina
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        rb.MovePosition(rb.position + moveInput * currentSpeed * Time.fixedDeltaTime);
    }
}