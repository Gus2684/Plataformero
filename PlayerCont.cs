using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 6f;
    public float jumpForce = 8f;

    [Header("Referencias")]
    public Animator animator;
    public Transform modelTransform;
    public Transform cameraTransform;

    [Header("Detección de Suelo")]
    public float groundCheckDistance = 0.7f;

    [Header("Salto Mejorado (Responsividad)")]
    [Tooltip("Tiempo extra para saltar después de salir del borde")]
    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    [Tooltip("Tiempo que el juego recuerda que apretaste salto antes de aterrizar")]
    public float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;

    [Header("Límites del Nivel")]
    [Tooltip("Arrastrá aquí tu plano inicial para que el jugador no pueda salirse")]
    public Collider groundCollider;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // Si no asignaste la cámara a mano, busca la Main Camera automáticamente
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // 1. Detección de Suelo (Origen levantado a 0.1f para mayor precisión)
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, groundCheckDistance);

        // --- SISTEMA DE COYOTE TIME ---
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // --- SISTEMA DE JUMP BUFFER ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // 2. Ejecutar Salto 
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            // Reseteamos la velocidad Y para un salto consistente
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            if (animator != null) animator.SetTrigger("Jump");

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        // 3. Movimiento (Relativo a la cámara)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = Vector3.zero;

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            moveDirection = (forward * moveZ + right * moveX).normalized;
        }
        else
        {
            moveDirection = new Vector3(moveX, 0f, moveZ).normalized;
        }

        // 4. Aplicar Velocidad
        rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, rb.linearVelocity.y, moveDirection.z * moveSpeed);

        // 5. Animaciones y Rotación del Modelo
        bool isMoving = moveDirection.magnitude > 0.1f;

        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
            animator.SetBool("isGrounded", isGrounded);
        }

        if (isMoving && modelTransform != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            modelTransform.rotation = Quaternion.Slerp(modelTransform.rotation, targetRotation, Time.deltaTime * 15f);
        }
    }

    void LateUpdate()
    {
        // --- LIMITAR POSICIÓN AL SUELO (Pared Invisible) ---
        if (groundCollider != null)
        {
            float minX = groundCollider.bounds.min.x;
            float maxX = groundCollider.bounds.max.x;
            float minZ = groundCollider.bounds.min.z;
            float maxZ = groundCollider.bounds.max.z;

            Vector3 clampedPos = transform.position;
            clampedPos.x = Mathf.Clamp(clampedPos.x, minX, maxX);
            clampedPos.z = Mathf.Clamp(clampedPos.z, minZ, maxZ);

            transform.position = clampedPos;
        }
    }

    private void OnDrawGizmos()
    {
        // Dibuja una línea roja en la escena para visualizar el rayo del salto
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position + Vector3.up * 0.1f, transform.position + Vector3.up * 0.1f + Vector3.down * groundCheckDistance);
    }
}
