using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidad de Movimiento")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;

    [Header("Sistema de Estamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrain = 25f; // Estamina consumida por segundo
    [SerializeField] private float staminaRegen = 15f; // Estamina recuperada por segundo
    [SerializeField] private float minStaminaToRun = 20f; // Estamina mínima para volver a correr tras agotarse

    [Header("Interfaz de Usuario (UI)")]
    [SerializeField] private Slider staminaBar;

    private float currentStamina;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private bool isRunning;
    private bool isExhausted;

    private void Start()
    {
        // Obtención de componentes
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        currentStamina = maxStamina;

        // Configuración inicial de la UI si existe
        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }
    }

    private void Update()
    {
        // 1. Lectura de controles
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 rawInput = new Vector2(moveX, moveY);
        moveInput = rawInput.normalized;

        bool wantsToRun = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool isMoving = rawInput.sqrMagnitude > 0.01f;

        // 2. Control del Animator (Nombres exactos en minúsculas)
        if (animator != null)
        {
            if (isMoving)
            {
                // Envía la dirección donde camina
                animator.SetFloat("movex", moveX);
                animator.SetFloat("movey", moveY);
                animator.SetFloat("speed", 1f);
            }
            else
            {
                // Al detenerse, solo apaga la velocidad (mantiene movex y movey en su última posición)
                animator.SetFloat("speed", 0f);
            }
        }

        // 3. Control del estado de agotamiento (Estamina)
        if (currentStamina <= 0)
        {
            isExhausted = true;
        }
        else if (isExhausted && currentStamina >= minStaminaToRun)
        {
            isExhausted = false;
        }

        // 4. Lógica de carrera y consumo de estamina
        if (wantsToRun && isMoving && !isExhausted && currentStamina > 0)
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

        // 5. Actualizar la barra de UI si está asignada
        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
        }
    }

    private void FixedUpdate()
    {
        // Movimiento físico mediante Rigidbody2D
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        if (rb != null)
        {
            rb.MovePosition(rb.position + moveInput * currentSpeed * Time.fixedDeltaTime);
        }
    }
}