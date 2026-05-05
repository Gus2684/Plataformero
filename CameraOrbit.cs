using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    [Header("Seguimiento")]
    public Transform player;
    public float followSmoothness = 5f;

    [Header("Rotación por Pasos")]
    public float rotationSpeed = 200f;
    private float targetRotationY = 0f;

    void LateUpdate()
    {
        if (player == null) return;

        // 1. El pivot siempre se queda en X=0 y Z=0 (el centro del suelo/escenario)
        // Pero sigue la altura (Y) del jugador
        float targetY = player.position.y;
        Vector3 newPos = new Vector3(0f, Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * followSmoothness), 0f);
        transform.position = newPos;

        // 2. Rotación de 90 grados
        if (Input.GetKeyDown(KeyCode.Q)) targetRotationY += 90f;
        if (Input.GetKeyDown(KeyCode.E)) targetRotationY -= 90f;

        Quaternion targetRot = Quaternion.Euler(0, targetRotationY, 0);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }
}
