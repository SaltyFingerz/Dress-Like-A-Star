using UnityEngine;

public class GazeRaycast : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float maxDistance = 10f;
    public LayerMask raycastMask; // Set in Inspector: all layers except Player

    [Header("Glow Settings")]
    public Color glowColor = Color.cyan;
    public float glowIntensity = 2f;
    public float glowSmooth = 5f; // speed of fade in/out

    private GameObject currentTarget;
    private Material currentMat;
    private Color originalEmission;
    private bool isGlowing = false;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, raycastMask))
        {
            GameObject hitObject = hit.collider.gameObject;

            if (currentTarget != hitObject)
            {
                ClearGlow();
                ApplyGlow(hitObject);
            }
        }
        else
        {
            ClearGlow();
        }

        // Smoothly fade emission
        if (currentMat != null)
        {
            Color targetColor = isGlowing ? glowColor * glowIntensity : originalEmission;
            Color currentColor = currentMat.GetColor("_EmissionColor");
            currentMat.SetColor("_EmissionColor", Color.Lerp(currentColor, targetColor, Time.deltaTime * glowSmooth));
        }
    }

    void ApplyGlow(GameObject obj)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
        {
            currentMat = rend.material; // Use instance to avoid changing shared material
            originalEmission = currentMat.GetColor("_EmissionColor");
            currentTarget = obj;
            isGlowing = true;
        }
    }

    void ClearGlow()
    {
        if (currentTarget != null)
        {
            isGlowing = false;
            currentTarget = null;
            currentMat = null;
        }
    }
}