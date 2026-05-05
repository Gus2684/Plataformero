using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform player;

    [Header("Posición Fija de la Cámara")]
    [Tooltip("Modificá la Z para alejarla/acercarla, la Y para la altura, y la X para moverla de costado")]
    public Vector3 cameraOffset = new Vector3(0f, 3f, -10f);

    void LateUpdate()
    {
        if (player != null)
        {
            // La cámara mantiene siempre la X y Z del offset, pero suma la Y del jugador.
            // Así solo lo persigue hacia arriba y hacia abajo.
            transform.position = new Vector3(cameraOffset.x, player.position.y + cameraOffset.y, cameraOffset.z);

            // Opcional: Esto hace que la cámara mire siempre al jugador. 
            // Si preferís que mire derecho, podés borrar esta línea.
            Vector3 lookTarget = new Vector3(0f, player.position.y, 0f);
            transform.LookAt(lookTarget);
        }
    }
}
