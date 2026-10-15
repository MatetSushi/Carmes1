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
    private Vector2 moveInput;
    private bool isRunning;
    private bool isExhausted; // Controla si el personaje está exhausto

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStamina = maxStamina;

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
        moveInput = new Vector2(moveX, moveY).normalized;

        bool wantsToRun = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool isMoving = moveInput.magnitude > 0.1f;

        // 2. Control del estado de agotamiento
        if (currentStamina <= 0)
        {
            isExhausted = true; // Se agotó la estamina por completo
        }
        else if (isExhausted && currentStamina >= minStaminaToRun)
        {
            isExhausted = false; // Recuperó suficiente estamina para volver a correr
        }

        // 3. Lógica de carrera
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

        // 4. Actualizar la barra de UI
        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        rb.MovePosition(rb.position + moveInput * currentSpeed * Time.fixedDeltaTime);
    }
}