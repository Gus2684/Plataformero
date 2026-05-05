using UnityEngine;

public class LavaRising : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [Tooltip("Velocidad constante de ascenso")]
    public float risingSpeed = 0.5f;
    [Tooltip("Altura límite (Eje Y) donde la lava dejará de subir")]
    public float maxHeight = 50f;

    [Header("Referencias de UI")]
    [Tooltip("Arrastrá aquí el panel rojo (Vignette) de derrota")]
    public GameObject panelDerrota;

    void Update()
    {
        // Movimiento ascendente limitado
        if (transform.position.y < maxHeight)
        {
            // La lava sube solo en el eje Y
            transform.Translate(Vector3.up * risingSpeed * Time.deltaTime);
        }
    }

    // Usamos OnTriggerEnter porque la lava debe ser un 'Trigger' 
    // para no empujar al personaje físicamente, sino atravesarlo y matarlo.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EjecutarDerrota();
        }
    }

    void EjecutarDerrota()
    {
        if (panelDerrota != null)
        {
            // Activamos el efecto visual rojo
            panelDerrota.SetActive(true);

            // Pausamos el motor de físicas y el tiempo
            Time.timeScale = 0f;

            // Liberamos el mouse para que el jugador pueda hacer clic en reiniciar
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Debug.LogError("¡Cuidado! No asignaste el Panel de Derrota en el objeto de la Lava.");
        }
    }
}