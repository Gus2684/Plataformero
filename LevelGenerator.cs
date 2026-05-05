using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Configuración de Inicio y Fin")]
    public Collider groundCollider;
    public Collider targetCollider;

    [Header("Huecos de Salto (Gaps)")]
    public float verticalGap = 2f;
    [Tooltip("Aumentá esto a 3.5 o 4 para aprovechar el nuevo salto de tu personaje")]
    public float horizontalGap = 3.5f;

    [Header("Prefabs de Plataformas")]
    public GameObject[] normalPlatforms;

    [Header("Generación de Entorno")]
    public int cantidadCaminosIncorrectos = 1;
    public int plataformasDeRellenoPorPiso = 2;
    public float radioDeExpansion = 10f;
    [Tooltip("Distancia mínima extra para asegurar que NINGUNA plataforma se toque")]
    public float margenDeSeparacion = 1.5f;

    private int lastPrefabIndex = -1;

    void Start()
    {
        if (groundCollider != null && targetCollider != null) GenerateLevel();
        else Debug.LogError("Faltan asignar los Colliders de Inicio o Fin.");
    }

    void GenerateLevel()
    {
        Bounds groundBounds = groundCollider.bounds;
        Bounds targetBounds = targetCollider.bounds;
        float stopHeight = targetBounds.min.y;

        Vector3 lastCenterPos = new Vector3(groundBounds.center.x, groundBounds.max.y, groundBounds.center.z);
        float lastExtentsY = 0f;
        float lastExtentsXZ = 0f;
        bool esPrimeraPlataforma = true;

        while (lastCenterPos.y < stopHeight - verticalGap - 1f)
        {
            // Creamos una lista temporal para guardar las posiciones ocupadas SOLO en este piso
            List<Vector3> posicionesOcupadasEnEstePiso = new List<Vector3>();

            // --- 1. CAMINO PRINCIPAL ---
            GameObject golden = SpawnPrefab(normalPlatforms);
            Collider gCol = golden.GetComponentInChildren<Collider>();
            float gExtY = gCol.bounds.extents.y;
            float gExtXZ = Mathf.Max(gCol.bounds.extents.x, gCol.bounds.extents.z);

            Vector3 goldenPos;
            Vector2 dirMain = Random.insideUnitCircle.normalized;

            bool esElUltimoSalto = (lastCenterPos.y + verticalGap + (gExtY * 2) >= stopHeight - verticalGap - 2f);

            if (esPrimeraPlataforma)
            {
                goldenPos = lastCenterPos + new Vector3(Random.Range(-1f, 1f), gExtY, Random.Range(-1f, 1f));
                esPrimeraPlataforma = false;
            }
            else if (esElUltimoSalto)
            {
                Vector3 edgePoint = targetBounds.ClosestPoint(lastCenterPos);
                Vector3 directionToTarget = (edgePoint - lastCenterPos).normalized;
                float distXZ = lastExtentsXZ + horizontalGap + gExtXZ;
                goldenPos = lastCenterPos + directionToTarget * distXZ;
                goldenPos.y = lastCenterPos.y + lastExtentsY + verticalGap + gExtY;
            }
            else
            {
                float dY = lastExtentsY + verticalGap + gExtY;
                float dXZ = lastExtentsXZ + horizontalGap + gExtXZ;
                goldenPos = lastCenterPos + new Vector3(dirMain.x * dXZ, dY, dirMain.y * dXZ);
            }

            goldenPos.x = Mathf.Clamp(goldenPos.x, groundBounds.min.x + gExtXZ, groundBounds.max.x - gExtXZ);
            goldenPos.z = Mathf.Clamp(goldenPos.z, groundBounds.min.z + gExtXZ, groundBounds.max.z - gExtXZ);

            golden.transform.position = goldenPos;
            golden.transform.SetParent(this.transform);

            // Guardamos la posición del camino principal para no poner nada encima
            posicionesOcupadasEnEstePiso.Add(goldenPos);

            // --- 2. CAMINOS INCORRECTOS ---
            for (int i = 0; i < cantidadCaminosIncorrectos; i++)
            {
                GameObject fake = SpawnPrefab(normalPlatforms);
                Collider fCol = fake.GetComponentInChildren<Collider>();
                float fExtY = fCol.bounds.extents.y;
                float fExtXZ = Mathf.Max(fCol.bounds.extents.x, fCol.bounds.extents.z);

                float anguloFalso = Random.Range(60f, 300f);
                Vector2 dirFake = Quaternion.Euler(0, 0, anguloFalso) * dirMain;

                Vector3 fakePos = lastCenterPos + new Vector3(dirFake.x * (lastExtentsXZ + horizontalGap + fExtXZ), lastExtentsY + verticalGap + fExtY, dirFake.y * (lastExtentsXZ + horizontalGap + fExtXZ));
                fakePos.x = Mathf.Clamp(fakePos.x, groundBounds.min.x + fExtXZ, groundBounds.max.x - fExtXZ);
                fakePos.z = Mathf.Clamp(fakePos.z, groundBounds.min.z + fExtXZ, groundBounds.max.z - fExtXZ);

                // CHEQUEO DE SUPERPOSICIÓN
                if (LugarLibre(fakePos, fExtXZ, posicionesOcupadasEnEstePiso))
                {
                    fake.transform.position = fakePos;
                    fake.transform.SetParent(this.transform);
                    posicionesOcupadasEnEstePiso.Add(fakePos);
                }
                else { Destroy(fake); }
            }

            // --- 3. RELLENO ---
            for (int i = 0; i < plataformasDeRellenoPorPiso; i++)
            {
                GameObject extra = SpawnPrefab(normalPlatforms);
                Collider eCol = extra.GetComponentInChildren<Collider>();
                float eExtXZ = Mathf.Max(eCol.bounds.extents.x, eCol.bounds.extents.z);

                Vector2 extraDir = Random.insideUnitCircle * radioDeExpansion;
                Vector3 extraPos = new Vector3(lastCenterPos.x + extraDir.x, goldenPos.y + Random.Range(-1f, 1f), lastCenterPos.z + extraDir.y);
                extraPos.x = Mathf.Clamp(extraPos.x, groundBounds.min.x + eExtXZ, groundBounds.max.x - eExtXZ);
                extraPos.z = Mathf.Clamp(extraPos.z, groundBounds.min.z + eExtXZ, groundBounds.max.z - eExtXZ);

                // CHEQUEO DE SUPERPOSICIÓN
                if (LugarLibre(extraPos, eExtXZ, posicionesOcupadasEnEstePiso))
                {
                    extra.transform.position = extraPos;
                    extra.transform.SetParent(this.transform);
                    posicionesOcupadasEnEstePiso.Add(extraPos);
                }
                else { Destroy(extra); }
            }

            lastCenterPos = goldenPos;
            lastExtentsY = gExtY;
            lastExtentsXZ = gExtXZ;
        }
    }

    // --- NUEVA FUNCIÓN ANTI-SUPERPOSICIÓN ---
    bool LugarLibre(Vector3 nuevaPosicion, float radioNuevoObjeto, List<Vector3> ocupados)
    {
        foreach (Vector3 posOcupada in ocupados)
        {
            // Si la distancia entre objetos es menor a su tamaño más nuestro margen de seguridad, chocan
            if (Vector3.Distance(nuevaPosicion, posOcupada) < (radioNuevoObjeto + margenDeSeparacion))
            {
                return false; // El lugar está ocupado
            }
        }
        return true;
    }

    GameObject SpawnPrefab(GameObject[] pool)
    {
        if (pool == null || pool.Length == 0) return null;
        int idx = Random.Range(0, pool.Length);
        if (pool.Length > 1) { while (idx == lastPrefabIndex) idx = Random.Range(0, pool.Length); }
        lastPrefabIndex = idx;
        return Instantiate(pool[idx], Vector3.zero, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
    }
}