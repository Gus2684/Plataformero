using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform player;

    [Header("Ajustes de Posición (Tercera Persona)")]
    [Tooltip("Distancia horizontal hacia atrás del jugador")]
    public float distance = 10f;
    [Tooltip("Altura de la cámara respecto al jugador")]
    public float height = 5f;
    [Tooltip("Hacia dónde mira el centro de la cámara (ej: un poco más arriba de los pies)")]
    public Vector3 targetOffset = Vector3.up * 1.5f;

    [Header("Ajustes de Suavizado")]
    [Tooltip("Qué tan rápido la cámara alcanza la posición del jugador")]
    public float positionSmoothSpeed = 5f;
    [Tooltip("Qué tan rápido la cámara gira para mirar al jugador")]
    public float rotationSmoothSpeed = 10f;

    [Header("Rotación Q/E por Pasos (Opcional)")]
    public bool habilitarRotacionQE = true;
    public float velocidadDeGiroSteps = 180f;
    private float currentYRotation = 0f;
    private float targetYRotation = 0f;

    void Start()
    {
        if (player != null)
        {
            // Inicializar la rotación actual para que empiece desde donde está puesta la cámara
            currentYRotation = transform.eulerAngles.y;
            targetYRotation = currentYRotation;
        }
    }

    // Usamos LateUpdate para cámaras, asegurando que el personaje ya se movió este frame
    void LateUpdate()
    {
        if (player == null) return;

        // 1. Manejar Input de Rotación Q/E (Opcional, pero recomendada)
        if (habilitarRotacionQE)
        {
            if (Input.GetKeyDown(KeyCode.Q)) targetYRotation += 90f;
            if (Input.GetKeyDown(KeyCode.E)) targetYRotation -= 90f;

            // Suavizar el ángulo actual hacia el ángulo objetivo
            currentYRotation = Mathf.MoveTowards(currentYRotation, targetYRotation, velocidadDeGiroSteps * Time.deltaTime);
        }

        // 2. Calcular la Rotación Objetivo basada en Q/E
        Quaternion rotation = Quaternion.Euler(0, currentYRotation, 0);

        // 3. Calcular la Posición Objetivo (Orbitando al jugador)
        // Partimos de la posición del jugador, aplicamos la rotación Q/E y restamos distancia en Z
        // y sumamos altura en Y.
        Vector3 finalPosition = player.position + (rotation * new Vector3(0, height, -distance));

        // 4. Suavizar la Posición Final (Lerp)
        transform.position = Vector3.Lerp(transform.position, finalPosition, positionSmoothSpeed * Time.deltaTime);

        // 5. Suavizar la Rotación para Mirar al Jugador (Slerp)
        // Definimos el punto exacto al que queremos mirar (ej: la cabeza del personaje)
        Vector3 targetLookAtPos = player.position + targetOffset;

        // Calculamos la dirección y la rotación necesaria
        Vector3 direction = targetLookAtPos - transform.position;
        if (direction != Vector3.zero) // Evitar bugs si la cámara está en el mismo punto
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            // Slerp hace que el giro de cámara sea suave y orgánico
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSmoothSpeed * Time.deltaTime);
        }
    }
}
