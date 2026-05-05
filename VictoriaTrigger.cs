using UnityEngine;

public class VictoriaTrigger : MonoBehaviour
{
    [Header("Referencias de UI")]
    [Tooltip("Arrastrá aquí tu panel amarillo de victoria")]
    public GameObject panelVictoria;

    [Header("Efecto de Flote")]
    [Tooltip("Qué tan arriba y abajo se mueve (Metros)")]
    public float amplitud = 0.5f;
    [Tooltip("Qué tan rápido flta (Ciclos por segundo)")]
    public float frecuencia = 1f;
    [Tooltip("Qué tan rápido gira sobre su eje")]
    public float velocidadDeGiro = 30f;

    private Vector3 posicionInicial;

    void Start()
    {
        // Guardamos la posición original donde la colocaste
        posicionInicial = transform.position;
    }

    void Update()
    {
        // --- 1. EFECTO DE MOVIMIENTO (Flote) ---
        // Usamos la función Matemática Sinusoidal (Sin) para un movimiento suave
        // Sin(tiempo * frecuencia) nos da un valor que oscila entre -1 y 1.
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * Mathf.PI * frecuencia) * amplitud;

        // Aplicamos solo el cambio en el eje Y, manteniendo X y Z originales
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);

        // --- 2. EFECTO DE GIRO (Rotación) ---
        // Gira suavemente en el eje Y (vertical)
        transform.Rotate(Vector3.up * velocidadDeGiro * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EjecutarVictoria();
        }
    }

    void EjecutarVictoria()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            Time.timeScale = 0f; // Congela el juego
            Cursor.lockState = CursorLockMode.None; // Libera el mouse
            Cursor.visible = true;
        }
        else
        {
            Debug.LogError("¡Te olvidaste de asignar el Panel de Victoria en el Inspector de la pelota!");
        }
    }
}
