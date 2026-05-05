using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    private Camera cam;

    [Header("Posición Base (Aérea y Alejada)")]
    [Tooltip("Ajustá esto para mover la cámara: Y para altura, Z para distancia")]
    public Vector3 baseOffset = new Vector3(0f, 15f, -20f);

    [Header("Rotación de Cámara")]
    [Tooltip("Inclinación hacia abajo (X) para vista aérea")]
    public Vector3 baseRotation = new Vector3(35f, 0f, 0f);

    [Header("Zoom Dinámico")]
    public float normalFOV = 60f;
    public float zoomFOV = 25f;
    public float zoomSpeed = 10f;
    public float zoomShiftIntensity = 3f;

    [Header("Sway (Movimiento Sutil)")]
    public float swayIntensity = 0.5f;
    public float swaySmoothness = 4f;

    private float targetFOV;
    private Vector3 currentZoomOffset;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetFOV = normalFOV;

        // Aplicamos la rotación inicial aérea
        transform.localEulerAngles = baseRotation;
    }

    void Update()
    {
        // 1. Mouse normalizado
        float mouseX = (Input.mousePosition.x / Screen.width) - 0.5f;
        float mouseY = (Input.mousePosition.y / Screen.height) - 0.5f;

        // 2. Zoom
        bool isZooming = Input.GetMouseButton(0);
        targetFOV = isZooming ? zoomFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);

        // 3. Desplazamiento del Zoom
        float zoomFactor = 1f - ((cam.fieldOfView - zoomFOV) / (normalFOV - zoomFOV));
        Vector3 targetZoomShift = new Vector3(mouseX * zoomShiftIntensity, mouseY * zoomShiftIntensity, 0);
        currentZoomOffset = Vector3.Lerp(currentZoomOffset, isZooming ? targetZoomShift : Vector3.zero, Time.deltaTime * zoomSpeed);

        // 4. Sway
        Vector3 swayPos = new Vector3(mouseX * swayIntensity, mouseY * swayIntensity, 0);

        // 5. POSICIÓN FINAL
        // Ahora usamos 'baseOffset' en lugar de una variable oculta, permitiéndote cambiarla en vivo
        transform.localPosition = Vector3.Lerp(transform.localPosition, baseOffset + swayPos + currentZoomOffset, Time.deltaTime * swaySmoothness);

        // Mantenemos la rotación aérea fija para que no "mire" al personaje si no querés
        transform.localEulerAngles = baseRotation;
    }
}
